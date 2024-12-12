using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharpSvn;
using System.Collections.ObjectModel;
using System.IO;

namespace Odl.Tools.VisualStudio.IO
{
    class SvnClientDevice : IIoDevice
    {
        ILogDevice _logDevice;

        public event EventHandler<System.Net.NetworkCredential> RequestCredentials;

        public void Test()
        {
            var syntax = new SvnPathSyntax(_logDevice);

            var str1 = @"svn://swe-rndcode-001.edge.local/Dev";
            var str2 = @"MyDir1/SubDir/file.txt";
            var resX = syntax.Combine(str1, str2);

            str1 = @"svn://swe-rndcode-001.edge.local/Dev/";
            str2 = @"MyDir1/SubDir/file.txt";
            var resY = syntax.Combine(str1, str2);

            str1 = @"svn://swe-rndcode-001.edge.local/Dev";
            str2 = @"/MyDir1/SubDir/file.txt";
            var resZ = syntax.Combine(str1, str2);

            str1 = @"svn://swe-rndcode-001.edge.local/Dev/";
            str2 = @"/MyDir1/SubDir/file.txt";
            var resW = syntax.Combine(str1, str2);

            //System.Diagnostics.Debug.WriteLine("SvnClientDevice");

            //using (var cli = new SvnClient())
            //{
            //    var bld = new UriBuilder();
            //    bld.Host = "swe-rndcode-001.edge.local";
            //    bld.Path = "/Trio/EIN";
            //    bld.Scheme = "svn";


            //    var uri = bld.ToString();
            //    var target = SvnTarget.FromString(uri);

            //    Collection<SvnListEventArgs> result = null;
            //    cli.GetList(target, out result);

            //    int u = 9;
            //}
        }


        private bool _hasGotCredentials;
        private string _userName;
        private string _userPassword;


        private void LoadCredentials()
        {
            if (RequestCredentials != null)
            {
                var args = new System.Net.NetworkCredential();
                RequestCredentials(this, args);

                _userName = args.UserName;
                _userPassword = args.Password;

                _hasGotCredentials = true;
            }
        }


        private string UserName
        {
            get
            {
                if (!_hasGotCredentials)
                {
                    LoadCredentials();
                }

                return _userName;
            }
        }


        private string Password
        {
            get
            {
                if (!_hasGotCredentials)
                {
                    LoadCredentials();
                }

                return _userPassword;
            }
        }



        public SvnClientDevice(ILogDevice logDevice)
        {
            _logDevice = logDevice;
        }


        public void Search(IUri path, IoOptions opts, Action<IoArgument> onItemRetrieve)
        {
            using (var cli = CreateSvnClient())
            {
                var target = SvnTarget.FromString(path.ToString());
                InnerSearch(cli, target, opts, onItemRetrieve);
            }
        }


        private static string GetPattern(string input)
        {
            return input.Substring(1, input.Length - 1);
        }


        private void InnerSearch(SvnClient cli, SvnTarget target, IoOptions opts, Action<IoArgument> onItemRetrieve)
        {
            Collection<SvnListEventArgs> result = null;
            cli.GetList(target, out result);

            foreach (var item in result)
            {
                if (!string.IsNullOrEmpty(item.Path))
                {
                    var subTarget = SvnTarget.FromString(target.ToString() + "/" + item.Path);
                    if (item.Entry.NodeKind == SvnNodeKind.Directory)
                    {
                        Collection<SvnListEventArgs> subResult = null;
                        InnerSearch(cli, subTarget, opts, onItemRetrieve);
                        if (subResult != null)
                        {
                            foreach (var sub in subResult)
                            {
                                result.Add(sub);
                            }
                        }
                    }
                    else
                    {
                        foreach (var pattern in opts.Patterns)
                        {
                            var ext = System.IO.Path.GetExtension(item.Path);
                            var cmp = GetPattern(pattern);
                            if (cmp.Equals(ext, StringComparison.InvariantCultureIgnoreCase))
                            {
                                // Found what we search for
                                var pName = System.IO.Path.GetFileNameWithoutExtension(item.Path);
                                onItemRetrieve(new IoArgument { DirectoryName = item.BaseUri.ToString(), FullName = item.Uri.ToString(), ProjName = pName });
                            }
                        }
                    }
                }
            }
        }


        public bool IsWritable
        {
            get
            {
                return false;
            }
        }


        private SvnClient CreateSvnClient()
        {
            //var un = UserName;
            //var pw = Password;

            var cli = new SvnClient();

            // var creds = new System.Net.NetworkCr​edential(un, pw);
            cli.Authenticati​on.Clear();
            //cli.Authenticati​on.DefaultCredential​s = creds;
            //cli.Authentication.ForceCredentials(un, pw);
            cli.Authentication.UserNamePasswordHandlers += Authentication_UserNamePasswordHandlers;
            cli.Authentication.SslServerTrustHandlers += (s, args) =>
            {
                args.AcceptedFailures = args.Failures;
                args.Save = true;
            };
            return cli;
        }


        private void Authentication_UserNamePasswordHandlers(object sender, SharpSvn.Security.SvnUserNamePasswordEventArgs e)
        {
            e.UserName = UserName;
            e.Password = Password;
        }



        public Stream LoadReadStream(string path)
        {
            using (var cli = CreateSvnClient())
            {
                var mst = new MemoryStream();
                var target = SvnTarget.FromString(path);

                cli.Write(target, mst);
                mst.Position = 0;
                return mst;
            }
        }


        public string Title
        {
            get
            {
                return "SVN.NET Connector";
            }
        }


        public StreamWriter CreateStreamWriter(string path)
        {
            throw new NotSupportedException();
        }


        public void GetHistory(IUri path, Action<IoArgument> onItemRetrieve, TimeSpan diff, int? transactionId)
        {
            using (var cli = CreateSvnClient())
            {
                try
                {
                    var now = DateTime.Now;
                    var startDateTime = now - diff;
                    var endDateTime = now;
                    Collection<SvnLogEventArgs> logItems;
                    var uri = new Uri(path.ToString());
                    SvnRevisionRange range = new SvnRevisionRange(new SvnRevision(startDateTime), new SvnRevision(endDateTime));
                    if ((transactionId.HasValue) && (transactionId.Value != -1))
                    {
                        range = new SvnRevisionRange(transactionId.Value, transactionId.Value);
                    }
                    cli.GetLog(uri, new SvnLogArgs(range), out logItems);
                    var syntax = new SvnPathSyntax(_logDevice);

                    var sortedList = from itm in logItems orderby itm.Time descending select itm;
                    foreach (var item in sortedList)
                    {
                        var paths = new List<string>();
                        int extItems = 0;
                        foreach (var elt in item.ChangedPaths)
                        {
                            try
                            {
                                paths.Add(syntax.GetRelativePath(elt.Path.ToString(), path.ToString()));
                            }
                            catch (ArgumentOutOfRangeException)
                            {
                                // Not belonging to this root --> SKIP
                                extItems++;
                            }
                        }

                        //var paths = from elt in item.ChangedPaths select syntax.GetRelativePath(elt.Path.ToString(), path.ToString());
                        onItemRetrieve(new IoArgument { Revision = item.Revision, RevisionDate = item.Time, Author = item.Author, ChangedPaths = paths.ToList(), NumExternalItems = extItems });
                    }
                }
                catch //(Exception svnEx)
                {
                    //int u = 9;
                }
            }
        }
    }
}



//Uri uri = new Uri("https://patn.to.your.svn.com/svn/filename.html");
//SvnTarget target = SvnTarget.FromUri(uri);

//MemoryStream mst = new MemoryStream();
//SvnClient client = new SvnClient();
//client.Authentication.ForceCredentials("username", "password"); 
//client.Write(uri, mst);

//byte[] content = mst.ToArray();

//// to verify it is working, I have printed this to console; you will use above bytes to pass it to SQL or whatever
//Console.Out.Write(System.Text.Encoding.Default.GetString(content));
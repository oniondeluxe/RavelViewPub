using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.IO
{
    class FileSystemDevice : IIoDevice
    {
        public void Test()
        {
            System.Diagnostics.Debug.WriteLine("FileSystemDevice");
        }


        public void Search(IUri path, IoOptions opts, Action<IoArgument> onItemRetrieve)
        {
            if (onItemRetrieve == null)
            {
                throw new ArgumentNullException("onItemRetrieve");
            }

            var fi = new DirectoryInfo(path.ToString());
            if (fi.Exists)
            {
                var fiList = new List<FileInfo>();
                foreach (var pat in opts.Patterns)
                {
                    var fileList = fi.GetFiles(pat, SearchOption.AllDirectories);
                    fiList.AddRange(fileList);
                }

                foreach (var item in fiList)
                {
                    if (opts.ExcludeDirectories != null)
                    {
                        bool skip = false;
                        foreach (var dir in opts.ExcludeDirectories)
                        {
                            // TODO: Restore this

                            //if (IsSkipThisDirectory(dir, item.DirectoryName))
                            //{
                            //    skip = true;
                            //    break;
                            //}
                        }
                        if (skip)
                        {
                            continue;
                        }
                    }

                    var projName = System.IO.Path.GetFileNameWithoutExtension(item.Name);
                    if (opts.ExcludePatterns != null)
                    {
                        var skipThis = false;
                        foreach (var pattern in opts.ExcludePatterns)
                        {
                            var components = projName.Split(".".ToCharArray());
                            if (string.Equals(pattern, components[components.Length - 1], StringComparison.InvariantCultureIgnoreCase))
                            {
                                skipThis = true;
                                break;
                            }
                        }
                        if (skipThis)
                        {
                            continue;
                        }
                    }

                    onItemRetrieve(new IoArgument { DirectoryName = item.DirectoryName, FullName = item.FullName, ProjName = projName });
                }
            }
        }


        public bool IsWritable
        {
            get
            {
                return true;
            }
        }


        public string Title
        {
            get
            {
                return "NFTS File System Connector";
            }
        }


        public Stream LoadReadStream(string path)
        {
            //using (var sf = new System.IO.StreamReader(path))
            //{
            //    sf.Read(ms);
            //}

            var fi = new FileInfo(path);
            if (fi.IsReadOnly)
            {
                return new FileStream(path, FileMode.Open, FileAccess.Read);
            }
            else
            {
                return new FileStream(path, FileMode.Open);
            }
        }


        //public Stream LoadWriteStream(string path)
        //{
        //    var fs = new FileStream(path, FileMode.OpenOrCreate);
        //    return fs;
        //}


        public StreamWriter CreateStreamWriter(string path)
        {
            return new System.IO.StreamWriter(path, false);
        }


        public void GetHistory(IUri path, Action<IoArgument> onItemRetrieve, TimeSpan diff, int? transactionId)
        {
            // No action here
            var paths = new string[] { @"\Shared\AppServices\Logging.Windows\Log.cs" };
            onItemRetrieve(new IoArgument { Revision = 33619, RevisionDate = DateTime.Now, Author = "dzagar", ChangedPaths = paths.ToList(), NumExternalItems = 0 });
        }
    }
}

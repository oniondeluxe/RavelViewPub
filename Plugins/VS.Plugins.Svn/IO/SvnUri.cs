using SharpSvn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.IO
{
    class SvnUri : IUri
    {
        public string Path { get; private set; }


        // ####
        // TEMP
        public SvnUri(string path)
        {
            //var target = SvnTarget.FromString(path);

            //var ub = new UriBuilder();
            //ub.

            Path = path;
        }


        public override string ToString()
        {
            return Path;
        }

        // ####
    }



    class SvnPathSyntax : IPathSyntax
    {
        ILogDevice _log;

        public SvnPathSyntax(ILogDevice log)
        {
            _log = log;

            //GetRelativePath("/EIN/ProductSrc/Main/Code/Shared/Framework/CommonDataLayer/Trio.DataLayer.CatalogueInterfaces/IContactCenterPostProcessingRecord.cs",
            //    "svn://swe-rndcode-001.edge.local/EIN/ProductSrc/Main/Code/Shared/Framework");

            //GetRelativePath("/EIN/ProductSrc/Main/Code/Shared/Framework/CommonDataLayer/Trio.DataLayer.CatalogueInterfaces/IContactCenterPostProcessingRecord.cs",
            //   "svn://swe-rndcode-001.edge.local/Trio/EIN/ProductSrc/Main/Code/Shared/Framework");

            //GetRelativePath("/EIN/ProductSrc/Main/Code/Shared/Framework/CommonDataLayer/Trio.DataLayer.CatalogueInterfaces/IContactCenterPostProcessingRecord.cs",
            //   "svn://swe-rndcode-001.edge.local/Trio/Slask/EIN/ProductSrc/Main/Code/Shared/Framework");

            //GetRelativePath("/EIN/ProductSrc/Main/Code/Shared/Infrastructure/CoreSecurityClient.Windows/Authenticator.cs",
            //   "svn://swe-rndcode-001.edge.local/Trio/EIN/ProductSrc/Main/Code/Shared/Framework");

            // svn://swe-rndcode-001.edge.local/Trio/EIN/ProductSrc/Main/Code/Shared/Framework/CommonDataLayer/Testing/CCConnection.Test/CCConnectionTest.sln


            GetRelativePath("/EIN/ProductSrc/Main/Code/Shared/Framework/CommonDataLayer/Testing/CCConnection.Test/CCConnectionTest.sln",
               "svn://swe-rndcode-001.edge.local/Trio/EIN/ProductSrc/Main/Code");
        }


        private void WriteLog(string data)
        {
            if (_log != null)
            {
                _log.WriteLine(data);
            }
        }


        public string GetResolvedPath(string path, string root)
        {
            const string C_DRIVE = "C:";

            var header = path.Substring(0, root.Length + 1);
            var rem = path.Substring(root.Length);

            var condensed = System.IO.Path.GetFullPath(C_DRIVE + rem);
            var keep = condensed.Substring(C_DRIVE.Length + 1);
            keep = keep.Replace('\\', '/');

            var res = header + keep;


            return res;
        }


        internal string GetRelativePath(string elem, string root)
        {
            WriteLog("------");
            WriteLog(elem);
            WriteLog(root);
            WriteLog("");

            // First strip the root drive
            var rootElemsRaw = root.Split("/".ToCharArray());
            var rootElems = new string[rootElemsRaw.Length - 3];
            for (int i = 0; i < rootElemsRaw.Length - 3; i++)
            {
                rootElems[i] = rootElemsRaw[i + 3];
            }

            var pathElems = elem.Split("/".ToCharArray());

            // Find the real root from the physical root
            var realRoot = new List<string>();
            var parallelCount = 0;
            for (int i = 0; i < rootElems.Length; i++)
            {
                var lhs = rootElems[i];
                var rhs = pathElems[parallelCount + 1];
                if (rhs == lhs)
                {
                    parallelCount = i;
                    break;
                }
            }

            for (int i = parallelCount; i < rootElems.Length; i++)
            {
                realRoot.Add(rootElems[i]);
            }

            var diffPos = -1;
            for (int i = 0; i < realRoot.Count; i++)
            {
                var lhs = realRoot[i];
                var rhs = pathElems[i + 1];
                if (lhs != rhs)
                {
                    diffPos = i;
                }
            }
            if (diffPos != -1)
            {
                // The file is not contained in the spcified root
                WriteLog("ArgumentOutOfRangeException");
                throw new ArgumentOutOfRangeException();
            }

            var sb = new StringBuilder();
            foreach (var item in realRoot)
            {
                sb.Append("/");
                sb.Append(item);
            }
            var finalRoot = sb.ToString();
            var lastKnownPos = 0;
            for (int i = 0; i < finalRoot.Length; i++)
            {
                var lhs = finalRoot[i];
                var rhs = elem[i];
                if (rhs == lhs)
                {
                    lastKnownPos = i;
                }
                else
                {
                    break;
                }
            }

            var sub = elem.Substring(lastKnownPos + 1);
            WriteLog(sub);
            return sub;
            //return elem;
        }


        public string GetDirectoryName(string filePath)
        {
            var idx = filePath.LastIndexOf('/');

            var res = filePath.Substring(0, idx);

            return res;
        }



        public bool IsDirectory(string name)
        {
            var fileName = System.IO.Path.GetFileName(name);
            var fileNameExt = System.IO.Path.GetFileNameWithoutExtension(name);

            return fileName.Equals(fileNameExt, StringComparison.InvariantCultureIgnoreCase);
        }


        public string Combine(string p1, string p2)
        {
            var res = String.Empty;
            var tail = p2.Replace('\\', '/');

            var lastChar = p1.Substring(p1.Length - 1, 1);
            var firstChar = tail.Substring(0, 1);

            if (lastChar != "/")
            {
                if (firstChar != "/")
                {
                    res = p1 + "/" + tail;
                }
                else
                {
                    res = p1 + tail;
                }
            }
            else
            {
                if (firstChar != "/")
                {
                    res = p1 + tail;
                }
                else
                {
                    res = p1 + tail.Substring(1);
                }
            }


            //var res = System.IO.Path.Combine(p1, p2);

            return res;
        }


        public string GetLayerInPath(int position, string path, IUri rootUri)
        {
            var root = rootUri.ToString();

            // Strip the root
            //var header = path.Substring(0, root.Length + 1);
            var rem = path.Substring(root.Length + 1);
            if (!string.IsNullOrEmpty(rem))
            {
                var elems = rem.Split("/".ToCharArray());
                if ((elems != null) && (elems.Length > position))
                {
                    return elems[position];
                }
            }

            return string.Empty;
        }


        public string GetFileName(string filePath)
        {
            return System.IO.Path.GetFileName(filePath);
        }




        public bool HasSameBase(string probe, string root)
        {
            return true;
        }


        public string GetFileExtension(string filePath)
        {
            var comp = System.IO.Path.GetExtension(filePath);
            var res = comp.Split(".".ToCharArray());
            if ((res != null) && (res.Length > 1))
            {
                return res[1];
            }
            else
            {
                return filePath;
            }
        }

        public bool IsSingleItem(string data)
        {
            throw new NotImplementedException();
        }
    }
}



//public string GetResolvedPath(string path, string root)
//{
//    var header = path.Substring(0, root.Length);
//    var rem = path.Substring(root.Length - 1);

//    var condensed = System.IO.Path.GetFullPath("C:" + rem);
//    var keep = condensed.Substring("C:".Length + 1);

//    var result = header + keep;
//    return result;
//}


//public string GetAbsolutePath(string orig, string relative, string root)
//{
//    return GetResolvedPath(System.IO.Path.Combine(orig, relative), root);
//}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.IO
{
    class PathUri : IUri
    {
        public string Path { get; private set; }


        public PathUri(string path)
        {
            Path = path;
        }


        public override string ToString()
        {
            return Path;
        }
    }


    class FilePathSyntax : IPathSyntax
    {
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

        public string GetResolvedPath(string effectivePath, string root)
        {
            var retVal = string.Empty;

            //var effectivePath = System.IO.Path.Combine(originPath, relPath);
            var fi = new FileInfo(effectivePath);
            // if (fi.Exists)
            {
                retVal = System.IO.Path.Combine(fi.DirectoryName, fi.Name);
            }

            return retVal;
        }


        public string GetDirectoryName(string filePath)
        {
            return System.IO.Path.GetDirectoryName(filePath);
        }


        public string Combine(string p1, string p2)
        {
            var filePart = p2;
            if ((filePart.StartsWith("/")) || (filePart.StartsWith(@"\")))
            {
                filePart = filePart.TrimStart(@"/\".ToCharArray());
            }

            return System.IO.Path.Combine(p1, filePart);
        }


        public string GetLayerInPath(int position, string path, IUri rootUri)
        {
            var root = rootUri.ToString();

            // Strip the root
            //var header = path.Substring(0, root.Length + 1);
            var rem = path.Substring(root.Length + 1);
            if (!string.IsNullOrEmpty(rem))
            {
                var elems = rem.Split("\\".ToCharArray());
                if ((elems != null) && (elems.Length > position))
                {
                    return elems[position];
                }
            }

            return string.Empty;
        }


        public bool HasSameBase(string probe, string root)
        {
            //if (System.IO.Path.GetFileName(probe).Equals("teassemblyinfo.cs", StringComparison.InvariantCultureIgnoreCase))
            //{
            //    int u = 9;
            //}

            var eltsProbe = GetElements(System.IO.Path.GetDirectoryName(probe));
            var eltsRoot = GetElements(root);
            if ((eltsProbe == null) || (eltsRoot == null))
            {
                return false;
            }

            for (int i = 0; i < eltsRoot.Length; i++)
            {
                if (i >= eltsProbe.Length)
                {
                    return false;
                }
                var lhs = eltsRoot[i];
                var rhs = eltsProbe[i];
                if (!lhs.Equals(rhs, StringComparison.InvariantCultureIgnoreCase))
                {
                    return false;
                }
            }

            return true;
        }



        public string GetFileName(string filePath)
        {
            return System.IO.Path.GetFileName(filePath);
        }



        private string[] GetElements(string probe)
        {
            var lRes = new List<string>();
            var s1 = System.IO.Path.GetPathRoot(probe);
            lRes.Add(s1);

            var rems = probe.Substring(s1.Length, probe.Length - s1.Length).Split(System.IO.Path.DirectorySeparatorChar);
            lRes.AddRange(rems);

            return lRes.ToArray();
        }


        public bool IsDirectory(string name)
        {
            return false;
        }

        public bool IsSingleItem(string data)
        {
            var p = System.IO.Path.GetFileName(data);
            if(p.StartsWith("*"))
            {
                return false;
            }

            return true;
        }
    }
}





//public string GetAbsolutePath() //IIoDeviceFactory fact)
//{
//    var retVal = string.Empty;

//    // Where is this supposed to be located?
//    var originPath = System.IO.Path.GetDirectoryName(Owner.FileInfo.FileName);
//    var relPath = Data.IncludePath;

//    //var effectivePath = System.IO.Path.Combine(originPath, relPath);
//    //var fi = new FileInfo(effectivePath);
//    //if (fi.Exists)
//    //{
//    //    retVal = System.IO.Path.Combine(fi.DirectoryName, fi.Name);
//    //}

//    //return retVal;

//    retVal = fact.GetAbsolutePath(originPath, relPath, Owner.Root.RootLocation.ToString());

//    AbsolutePath = retVal;

//    return retVal;
//}

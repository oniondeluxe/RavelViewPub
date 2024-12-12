using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Odl.Tools.VisualStudio.IO
{
    public abstract class Searcher //<TDeviceType> where TDeviceType : IIoDevice
    {
      
        internal static string SeparateRelativePath(string fullPath, string root)
        {
            if (root.Length > fullPath.Length)
            {
                return fullPath;
            }

            var sub = fullPath.Substring(root.Length, fullPath.Length - root.Length);
            var array = sub.Split(System.IO.Path.DirectorySeparatorChar.ToString().ToCharArray());

            var res = new StringBuilder();
            for (int i = 1; i < array.Length - 1; i++)
            {
                if (i > 1)
                {
                    res.Append(System.IO.Path.DirectorySeparatorChar);
                }

                res.Append(array[i]);
            }

            return res.ToString();
        }


        public string[] DirectoryIgnorePatterns
        {
            get
            {
                return new string[] { "* - Kopia" };
            }
        }
    }



  
}

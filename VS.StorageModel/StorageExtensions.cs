using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio
{
    public static class StorageExtensions
    {

        public static string ToRepositoryRelativePath(this string input, string root)
        {
            var subPath = input.Substring(root.Length, input.Length - root.Length);
            return subPath;
        }

    }
}

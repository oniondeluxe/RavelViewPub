using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.IO
{
    public interface IPathSyntax
    {
        string GetFileExtension(string filePath);

        string GetFileName(string filePath);
        string GetDirectoryName(string filePath);
        string GetResolvedPath(string path, string root);

        string Combine(string p1, string p2);

        bool HasSameBase(string probe, string root);

        bool IsDirectory(string name);

        string GetLayerInPath(int position, string path, IUri root);

        bool IsSingleItem(string data);
    }
}

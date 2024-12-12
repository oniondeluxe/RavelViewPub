using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.IO
{
    public interface IIoDeviceFactory
    {
        event EventHandler<System.Net.NetworkCredential> RequestCredentials;

        IUri CreateUri(string path);
        IIoDevice CreateDevice();
        string Provider { get; }

       // string GetResolvedPath(string path, string root);
       // string GetAbsolutePath(string orig, string relative, string root);

        IPathSyntax CreateSyntax();
    }
}

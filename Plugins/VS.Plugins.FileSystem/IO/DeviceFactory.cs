using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.IO
{
    public class FileSystemDeviceFactory : IIoDeviceFactory
    {
        public event EventHandler<NetworkCredential> RequestCredentials;

        public IIoDevice CreateDevice()
        {
            return new FileSystemDevice();
        }


        public IUri CreateUri(string path)
        {
            return new PathUri(path);
        }


        public string Provider
        {
            get
            {
                return "file";
            }
        }


        public IPathSyntax CreateSyntax()
        {
            return new FilePathSyntax();
        }
    }
}

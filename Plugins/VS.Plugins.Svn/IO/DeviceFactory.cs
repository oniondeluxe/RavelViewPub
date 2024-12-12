using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.IO
{
    public class SvnDeviceFactory : IIoDeviceFactory
    {
        ILogDevice _logDevice;

        public event EventHandler<NetworkCredential> RequestCredentials;

        public SvnDeviceFactory(ILogDevice logDevice)
        {
            _logDevice = logDevice;
        }


        public IUri CreateUri(string path)
        {
            return new SvnUri(path);
        }


        public IIoDevice CreateDevice()
        {
            var dev = new SvnClientDevice(_logDevice);
            dev.RequestCredentials += (s, args) =>
            {
                if (RequestCredentials != null)
                {
                    RequestCredentials(s, args);
                }
            };

            return dev;
        }


        public string Provider
        {
            get
            {
                return "svn";
            }
        }



        public IPathSyntax CreateSyntax()
        {
            return new SvnPathSyntax(null);
        }
    }
}

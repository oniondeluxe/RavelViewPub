using Odl.Tools.VisualStudio.Formatting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.IO
{
    public class DevEnvFile : DevEnvItem
    {
        public VSFileInfo FileInfo { get; private set; }

        protected List<FileSegment> AllSegments { get; set; }


        public DevEnvFile(VSFileInfo fi, IPathSyntax syntax)
            : base(syntax)
        {
            FileInfo = fi;
            AllSegments = new List<FileSegment>();
        }


        public virtual void WriteToFile(TextWriter wrt)
        {
        }


        public override string TextData
        {
            get
            {
                return FileInfo?.FileName;
            }
        }


        protected void Populate(IIoDeviceFactory fact)
        {
            var device = fact.CreateDevice();

            // First: get formatter (xml or line wise)
            var formatter = this.GetFormatter(fact);
            if (formatter != null)
            {
                using (var stream = device.LoadReadStream(this.FileInfo.FileName))
                {
                    formatter.ProcessInput(stream);
                }
            }

        }



        protected virtual FileFormatter GetFormatter(IIoDeviceFactory factory)
        {
            return null;
        }
    }
}


using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.Formatting
{
    public abstract class FileSegment
    {
        public abstract void WriteData(TextWriter dest);        
    }
}

using Odl.Tools.VisualStudio.Formatting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.Formatting
{
    public class UnhandledProjectInclusion : UnkownFileSegment
    {
        public UnhandledProjectInclusion(string line)
            : base(new string[] { line })
        {

        }
        

        public override void WriteData(TextWriter dest)
        {
            base.WriteData(dest);
            dest.WriteLine("EndProject");
        }
    }
}

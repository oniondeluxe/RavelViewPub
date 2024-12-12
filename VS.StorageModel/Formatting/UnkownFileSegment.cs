using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.Formatting
{
    public class UnkownFileSegment : FileSegment
    {
        public List<string> Lines { get; private set; }


        public UnkownFileSegment(IList<string> lines)
        {
            Lines = new List<string>(lines);
        }


        public override void WriteData(TextWriter dest)
        {
            foreach (var line in Lines)
            {
                dest.WriteLine(line);
            }
        }
    }
}

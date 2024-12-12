using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    class CorruptProject : Project
    {
        public CorruptProject(VSFileInfo input, CodeRepository rep, IPathSyntax syntax, System.Xml.XmlException ex)
            : base(input, rep, syntax)
        {
        }


        public override bool IsCorrupt
        {
            get
            {
                return true;
            }
        }
    }
}

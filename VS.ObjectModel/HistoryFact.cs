using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    public class HistoryFact : DevEnvItem
    {
        public VSFileInfo FileInfo { get; private set; }

        public HistoryFact(VSFileInfo input, CodeRepository rep, IPathSyntax syntax)
            : base(syntax)
        {
            FileInfo = input;
        }
    }
}

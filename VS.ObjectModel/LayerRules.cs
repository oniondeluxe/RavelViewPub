using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    public class LayerRules : DevEnvItem
    {
        public string BasePath { get; private set; }


        public LayerRules(string rulesPath, IPathSyntax syntax)
            : base(syntax)
        {
            BasePath = rulesPath;
        }
    }
}

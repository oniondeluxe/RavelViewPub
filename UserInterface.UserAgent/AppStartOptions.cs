using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.Presentation
{
    public sealed class AppStartOptions
    {
        public bool UseSvn { get; set; }

        public bool Verbose { get; set; }

        public bool FullPaths { get; set; }

        public string UserName { get; set; }

        public string UserPassword { get; set; }
    }
}

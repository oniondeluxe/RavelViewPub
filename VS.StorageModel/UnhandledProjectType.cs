using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio
{
    public class UnhandledProjectType : ProjectType
    {
        public UnhandledProjectType(string extension, string[] extensions)
            : base(extension, extensions)
        {
        }



        protected override IEnumerable<string> HandledInternalPatterns
        {
            get
            {
                yield break;
            }
        }



        protected override bool IsHandled
        {
            get
            {
                return false;
            }
        }
    }
}

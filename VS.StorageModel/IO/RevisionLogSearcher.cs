using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.IO
{
    public class RevisionLogSearcher : Searcher<VSFileInfo>
    {
        public RevisionLogSearcher(IUri path, IIoDevice device)
            : base(path, device, null)
        {

        }

        protected override string[] Patterns
        {
            get
            {
                return new string[] { };
            }
        }
    }
}

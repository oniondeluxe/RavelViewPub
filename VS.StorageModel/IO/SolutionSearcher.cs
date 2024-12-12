using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.IO
{
    public class SolutionSearcher : Searcher<VSFileInfo>
    {
        public SolutionSearcher(IUri path, IIoDevice device, ProjectTypeRegistry projectTypes)
            : base(path, device, projectTypes)
        {

        }


        protected override string[] Patterns
        {
            get
            {
                var list = from elt in ProjectTypes.Patterns[ProjectTypeRegistry.ProjectTypes.Solution] select "*." + elt;
                return list.ToArray();
            }
        }

    }
}

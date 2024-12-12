using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.IO
{
    public class ProjectSearcher : Searcher<VSFileInfo>
    {
        public ProjectSearcher(IUri path, IIoDevice device, ProjectTypeRegistry projectTypes)
            : base(path, device, projectTypes)
        {
        }


        protected override string[] Patterns
        {
            get
            {
                var list = from elt in ProjectTypes.Patterns[ProjectTypeRegistry.ProjectTypes.Project] select "*." + elt;
                return list.ToArray();
            }
        }

    }
}

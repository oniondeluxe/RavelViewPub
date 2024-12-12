using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio
{
    public class DependencyHandledProjectType : ProjectType
    {
        public DependencyHandledProjectType(string extension, string[] extensions)
            : base(extension, extensions)
        {
        }


        public DependencyHandledProjectType(string extension)
          : this(extension, null)
        {
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    public class GuidReferences
    {
        public List<ReferenceUsageRecord> RegisteredProjects { get; private set; }

        public Guid Guid { get; private set; }

        public GuidReferences(Guid uuid)
        {
            Guid = uuid;
            RegisteredProjects = new List<ReferenceUsageRecord>();
        }

        public void AddProject(Project proj)
        {
            RegisteredProjects.Add(new ReferenceUsageRecord(proj, "G"));
        }


        public override string ToString()
        {
            return RegisteredProjects.Count.ToString();
        }
    }
}

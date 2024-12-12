using Odl.Tools.VisualStudio.DataExchange;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    public class IncompleteReferenceTargetWithMultiGuid : ReferenceTarget
    {
        public Guid Guid { get; private set; }

        public List<ReferenceUsageRecord> PossibleProjects { get; private set; }

        public IncompleteReferenceTargetWithMultiGuid(List<ReferenceUsageRecord> possibleProjects, Guid uuid)
        {
            PossibleProjects = possibleProjects;
            Guid = uuid;
        }

                             
        public override string Identity
        {
            get
            {
                return "*";
            }
        }


        public override IList<IProjectReferrer> GetFlattenedDependencies(object source)
        {
            return new List<IProjectReferrer>();
        }


        public override TargetResolutions Resolutions
        {
            get
            {
                return TargetResolutions.AmbiguousGuidsInStack;
            }
        }     
             
    }


}

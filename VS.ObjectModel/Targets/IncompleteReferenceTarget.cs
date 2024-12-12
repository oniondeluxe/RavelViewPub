using Odl.Tools.VisualStudio.DataExchange;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    public abstract class IncompleteReferenceTarget : ReferenceTarget
    {
        public ReferenceUsageRecord ResolvedPart { get; private set; }

        public IncompleteReferenceTarget(ReferenceUsageRecord projectFromLocation)
        {
            ResolvedPart = projectFromLocation;
        }


        public override string Identity
        {
            get
            {
                return ResolvedPart.Target.FileInfo.FileName;
            }
        }


        public override IList<IProjectReferrer> GetFlattenedDependencies(object source)
        {
            return ResolvedPart.Target.GetFlattenedReferences(source as CodeRepository);
        }


        //public override TargetResolutions Resolutions
        //{
        //    get
        //    {
        //        throw new NotImplementedException(); 
        //    }
        //}


    }


}

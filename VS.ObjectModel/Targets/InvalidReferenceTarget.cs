using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    public class InvalidReferenceTarget : ReferenceTarget
    {
        public Guid Guid { get; private set; }

        public string Path { get; private set; }


        public InvalidReferenceTarget(Guid uuid, string path)
        {
            Guid = uuid;
            Path = path;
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
                return TargetResolutions.CannotFindOnDisk | TargetResolutions.CannotMatchGuid;
            }
        }
        
     
    }



    class FaultedReferenceTarget : InvalidReferenceTarget
    {
        public FaultedReferenceTarget()
            : base(Guid.Empty, string.Empty)
        {

        }

    }
}

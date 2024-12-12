using Odl.Tools.VisualStudio.DataExchange;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    class IncompleteReferenceTargetWithGuid : IncompleteReferenceTarget
    {
        public Guid Guid { get; private set; }


        public IncompleteReferenceTargetWithGuid(ReferenceUsageRecord projectFromLocation, Guid uuid)
            : base(projectFromLocation)
        {
            Guid = uuid;
        }


        public string AssumedPath
        {
            get
            {
                return ResolvedPart.Target.FileInfo.FileName;
            }
        }
        

        public override TargetResolutions Resolutions
        {
            get
            {
                return TargetResolutions.CannotMatchGuid;
            }
        }


        public override void ExchangeData(IDataExchangeTarget target)
        {
            target.SetKnownHintPath(AssumedPath);
            //target.SetAssumedProjectGuid(Guid);
            //target.SetKnownProjectGuid(ResolvedPart.Target.FileInfo.Guid);

            target.SetKnownProjectGuid(Guid);
            target.SetAssumedProjectGuid(ResolvedPart.Target.ProjectGuid);
        }


        public override bool IsMatching(IProjectReferrer projectRef)
        {
            return projectRef.Target.ToString() == ResolvedPart.ToString();
        }
    }



}

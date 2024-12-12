using Odl.Tools.VisualStudio.DataExchange;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    class IncompleteReferenceTargetWithPath : IncompleteReferenceTarget
    {
        public string Path { get; private set; }


        public IncompleteReferenceTargetWithPath(ReferenceUsageRecord projectFromGuid, string path, bool wasAmbiguous)
            : base(projectFromGuid)
        {
            Path = path;
        }


        public Guid AssumedGuid
        {
            get
            {
                return ResolvedPart.Target.FileInfo.Guid;
            }
        }


        public override TargetResolutions Resolutions
        {
            get
            {
                return TargetResolutions.CannotFindOnDisk;
            }
        }
                   
        
        public override void ExchangeData(IDataExchangeTarget target)
        {
            target.SetKnownProjectGuid(this.AssumedGuid);
            //target.SetAssumedHintPath(this.Path);
            //target.SetKnownHintPath(ResolvedPart.Target.FileInfo.FileName);

            target.SetKnownHintPath(this.Path);
            target.SetAssumedHintPath(ResolvedPart.Target.FileInfo.FileName);
        }
    }



}

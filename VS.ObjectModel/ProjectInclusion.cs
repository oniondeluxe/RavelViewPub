using Odl.Tools.VisualStudio.Formatting;
using Odl.Tools.VisualStudio.IO;
using Odl.Tools.VisualStudio.DataExchange;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    public class ProjectInclusion : DevEnvItem, IProjectReferrer
    {
        ProjectInclusionSegment _data;

        public IReferenceTarget Target { get; set; }

        public Solution Owner { get; private set; }
        
        public CodeRepository Root { get; private set; }


        public void RepairWithProject(Project correctTarget)
        {
            Owner.RepairWithProject(this, correctTarget);
        }


        internal ProjectInclusion(ProjectInclusionSegment data, Solution owner, CodeRepository root, IPathSyntax syntax)
            :base(syntax)
        {
            _data = data;
            Owner = owner;
            Root = root;
        }

        public string TypeKey
        {
            get
            {
                return EntityTypes.CSharpProj;
            }
        }


        public string Name
        {
            get
            {
                return _data.DataInSolutionFile.ProjectName;
            }
        }

        public Guid Guid
        {
            get
            {
                return _data.DataInSolutionFile.Guid;
            }
        }


        public string AbsolutePath
        {
            get 
            {
                return _data.DataInSolutionFile.FileName;
            }
        }


        public override string ToString()
        {
            return Name;
        }


        ILinkedItem IProjectReferrer.Owner
        {
            get 
            {
                return Owner;
            }
        }


        public IProjectReferrer Descendant
        {
            get { throw new NotImplementedException(); }
        }


        public bool IsMatching(IProjectReferrer referrer)
        {
            return Target.IsMatching(referrer);

            //throw new NotImplementedException();
        }


        public void ExchangeData(IDataExchangeTarget target)
        {
            Target.ExchangeData(target);
        }


        public bool IsInconclusive
        {
            get
            {
                var neededBySolution = Owner.IncompleteInclusions;
                foreach (var item in neededBySolution)
                {
                    if(item.Name == this.Name)
                    {
                        return true;
                    }
                }

                return false;
            }
        }
    }
}

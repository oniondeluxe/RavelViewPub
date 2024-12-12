using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    public class CompleteReferenceTarget : ReferenceTarget
    {
        ReferenceUsageRecord _link;
        ILinkedItem _source;
        IProjectReferrer _referrer;

        public Project Project { get; private set; }

        //public List<DevEnvItem> Sources { get; private set; }

        public CompleteReferenceTarget(ReferenceUsageRecord linkToProject, IProjectReferrer referrer) //, List<DevEnvItem> sources)
        {
            Project = linkToProject.Target;
          
            _link = linkToProject;
            _source = referrer.Owner;
            _referrer = referrer;
        }


        public override string Identity
        {
            get
            {
                return Project.FileInfo.FileName;
            }
        }
        

        public override string ToString()
        {
            return Project.ToString();
        }
            

        public override TargetResolutions Resolutions
        {
            get 
            {
                return TargetResolutions.Normal;
            }
        }


        public override List<ILinkedItem> Sources
        {
            get
            {                
                var res = new List<ILinkedItem>();
                res.Add(_source);
                return res;
            }
        }


        public override List<IProjectReferrer> Origins
        {
            get
            {
                var res = new List<IProjectReferrer>();
                res.Add(_referrer);
                return res;
            }
        }


        public override IList<IProjectReferrer> GetFlattenedDependencies(object source)
        {
            return Project.GetFlattenedReferences(source as CodeRepository);
        }


        public override bool IsMatching(ILinkedItem project)
        {
            return (Project == project);
        }


        public override bool IsMatching(IProjectReferrer projectRef)
        {
            //if (projectRef.Target.ToString() != projectRef.ToString())
            //{
            //    int u = 9;
            //}

            //if (projectRef.ToString() == "Trio.Servers.FileReplicator.Wcf")
            //{
            //    int u = 9;
            //}
            //if (Project.ToString() == "Trio.Servers.FileReplicator.Wcf")
            //{
            //    int u = 9;
            //}

            return projectRef.Guid == Project.ProjectGuid;

            //return projectRef.ToString() == Project.ToString();
        }



        public override ILayer Layer
        {
            get
            {
                return Project.Layer;
            }
        }
    }
}

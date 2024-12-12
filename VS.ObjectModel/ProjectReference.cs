using Odl.Tools.VisualStudio.Formatting;
using Odl.Tools.VisualStudio.IO;
using Odl.Tools.VisualStudio.DataExchange;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    public class ProjectReference : DevEnvItem, IProjectReferrer
    {
        public ProjectReferenceSegment Data { get; private set; }

        public IReferenceTarget Target { get; set; }

        public Project Owner { get; private set; }


        public ProjectReference(ProjectReferenceSegment seg, Project owner, IPathSyntax syntax)
            : base(syntax)
        {
            Data = seg;
            Owner = owner;
        }


        public string TypeKey
        {
            get
            {
                return "projref";
            }
        }


        public string Name
        {
            get
            {
                //var res = ProjectName;
                //if(string.IsNullOrEmpty(res))
                //{
                //    int u = 9;
                //}
                //return res;

                return ProjectName;
            }
        }


        public string ProjectName
        {
            get
            {
                return Data.ProjectName;
            }
            set
            {
                Data.ProjectName = value;
            }
        }


        public Guid Guid
        {
            get
            {
                return Data.ProjectGuid;
            }
            set
            {
                Data.ProjectGuid = value;
            }
        }


        //public string GetAbsolutePath() //IIoDeviceFactory fact)
        //{
        //    var retVal = string.Empty;

        //    // Where is this supposed to be located?
        //    var originPath = System.IO.Path.GetDirectoryName(Owner.FileInfo.FileName);
        //    var relPath = Data.IncludePath;

        //    //var effectivePath = System.IO.Path.Combine(originPath, relPath);
        //    //var fi = new FileInfo(effectivePath);
        //    //if (fi.Exists)
        //    //{
        //    //    retVal = System.IO.Path.Combine(fi.DirectoryName, fi.Name);
        //    //}

        //    //return retVal;

        //    retVal = fact.GetAbsolutePath(originPath, relPath, Owner.Root.RootLocation.ToString());

        //    AbsolutePath = retVal;

        //    return retVal;
        //}


        public string AbsolutePath
        {
            get
            {
                var retVal = string.Empty;

                // Where is this supposed to be located?
                var originPath = PathSyntax.GetDirectoryName(Owner.FileInfo.FileName);
                var relPath = Data.IncludePath;

                var effectivePath = PathSyntax.Combine(originPath, relPath);

                retVal = PathSyntax.GetResolvedPath(effectivePath, this.Owner.Root.RootLocation.ToString());

                //var fi = new FileInfo(effectivePath);
                //if (fi.Exists)
                //{
                //    retVal = PathSyntax.Combine(fi.DirectoryName, fi.Name);
                //}

                return retVal;
            }
        }


        public override string ToString()
        {
            // Which should determine?
            if (Target != null)
            {
                return Target.ToString();
            }
            else
            {
                return ProjectName;
            }
        }



        internal Project Resolve(CodeRepository rep)
        {
            var p = AbsolutePath;
            var pByPath = rep.GetProjectByPath(p);
            if (pByPath != null)
            {
                return pByPath;
            }
            else
            {
                var pByUid = rep.GetProjectByGuid(Guid, p);
                return pByUid;
            }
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
        }


        public void ExchangeData(IDataExchangeTarget target)
        {
            Target.ExchangeData(target);
        }

    }
}

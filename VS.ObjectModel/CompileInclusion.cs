using Odl.Tools.VisualStudio.Formatting;
using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    public class CompileInclusion : IProjectReferrer
    {
        public CompileInclusionSegment Data { get; private set; }

        public Project Owner { get; private set; }

        public IPathSyntax PathSyntax { get; private set; }


        public CompileInclusion(CompileInclusionSegment segment, Project owner, IPathSyntax syntax)
        {
            Owner = owner;
            Data = segment;
            PathSyntax = syntax;
        }


        public string AbsolutePath
        {
            get
            {                               
                var seg = PathSyntax.Combine(PathSyntax.GetDirectoryName(Owner.AbsolutePath), Data.Include);
                //var test = PathSyntax.GetResolvedPath(seg, string.Empty);
                var test = PathSyntax.GetResolvedPath(seg, Owner.Root.RootLocation.ToString());
                return test;
            }
        }


        public string FileName
        {
            get
            {
                var seg = PathSyntax.GetFileName(Data.Include);
                return seg;
            }
        }


        public string TypeKey 
        {
            get
            {
                return "cs";
            }
        }


        public override string ToString()
        {
            return Data.ToString();
        }


        public bool IsMatching(IProjectReferrer i)
        {
            return false;
        }


        ILinkedItem IProjectReferrer.Owner
        {
            get
            {
                return this.Owner;
            }
        }


        public IProjectReferrer Descendant
        {
            get 
            {
                return null;
            }
        }


        public IReferenceTarget Target
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }


        public string Name
        {
            get { throw new NotImplementedException(); }
        }


        public Guid Guid
        {
            get { throw new NotImplementedException(); }
        }


        public void ExchangeData(DataExchange.IDataExchangeTarget target)
        {
            throw new NotImplementedException();
        }
    }
}

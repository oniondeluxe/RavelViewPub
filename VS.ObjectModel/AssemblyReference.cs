using Odl.Tools.VisualStudio.DataExchange;
using Odl.Tools.VisualStudio.Formatting;
using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    public class AssemblyReference : DevEnvItem, IProjectReferrer
    {
        public AssemblyReferenceSegment Data { get; private set; }

        public IReferenceTarget Target { get; set; }

        public Project Owner { get; private set; }


        public AssemblyReference(AssemblyReferenceSegment seg, Project owner, IPathSyntax syntax)
            :base(syntax)
        {
            Data = seg;
            Owner = owner;
        }


        public bool IsMatching(IProjectReferrer i)
        {
            return false;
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
           

        public string AbsolutePath
        {
            get
            { 
                throw new NotImplementedException();
            }
        }


        public string Name
        {
            get
            {
                return Data.ToString();
            }
        }


        public Guid Guid
        {
            get
            { 
                throw new NotImplementedException();
            }
        }


        public void ExchangeData(IDataExchangeTarget target)
        {
            
        }


        public string TypeKey
        {
            get
            {
                return "assyref";
            }
        }
    }
}

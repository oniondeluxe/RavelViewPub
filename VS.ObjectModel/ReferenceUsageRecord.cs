using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    // #######
    // #######
    // #######
    public class ReferenceUsageRecord : ILinkingItem, ITaggedItem
    {
        //IReferenceOwner
        //ILinkOwner

        //Owners
        //Referrers

        private string _id;

        public List<IProjectReferrer> Referrers { get; private set; }

        public Project Target { get; private set; }

        public object Tag { get; set; }

        public string TextData
        {
            get
            {
                return _id;
            }
        }

        public string Name { get; private set; }


        public ReferenceUsageRecord(Project target, string owner)
            : this(target, owner, null)
        {
        }


        public ReferenceUsageRecord(Project target, string owner, string identity)
        {
            _id = owner;
            Name = identity;
            Target = target;
            Referrers = new List<IProjectReferrer>();

            // Tell the project hat we are referring to it
            target.AddLink(this);
        }


        public string Identity
        {
            get
            {
                return _id;
            }
        }


        public override string ToString()
        {
            return Target.ToString();
        }


        IList<IProjectReferrer> ILinkingItem.Referrers
        {
            get
            {
                return Referrers;
            }
        }
    }
}

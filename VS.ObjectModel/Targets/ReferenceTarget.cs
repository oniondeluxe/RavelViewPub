using Odl.Tools.VisualStudio.DataExchange;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    public abstract class ReferenceTarget : IReferenceTarget
    {
        public virtual void ExchangeData(IDataExchangeTarget target)
        {

        }


        public virtual bool IsMatching(ILinkedItem project)
        {
            return false;
        }


        public virtual bool IsMatching(IProjectReferrer projectRef)
        {
            return false;
        }


        public abstract TargetResolutions Resolutions { get; }
               
        public abstract string Identity { get; }

        public abstract IList<IProjectReferrer> GetFlattenedDependencies(object source);

        public virtual List<ILinkedItem> Sources
        {
            get
            {
                return new List<ILinkedItem>();
            }
        }

        public virtual List<IProjectReferrer> Origins
        {
            get
            {
                return new List<IProjectReferrer>();
            }
        }


        public virtual ILayer Layer
        {
            get 
            {
                return null;
            }
        }
    }
}

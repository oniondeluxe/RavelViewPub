using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    public class ReferenceRetrievalArgument
    {
        public virtual DevEnvItem GetInnerInstance()
        {
            return null;
        }
    }


    public class ReferenceUpdateArgument<T>: ReferenceRetrievalArgument
        where T : DevEnvItem
    {
        public T OldValue { get; set; }

        public T NewValue { get; set; }
    }

    

    public class ReferenceRetrievalArgument<T> : ReferenceRetrievalArgument
        where T : DevEnvItem
    {
        public T Instance { get; set; }


        public override DevEnvItem GetInnerInstance()
        {
            return Instance;
        }
    }


    public class MultiReferenceRetrievalArgument<T> : ReferenceRetrievalArgument
       where T : DevEnvItem
    {
        IEnumerable<T> _list;

        public MultiReferenceRetrievalArgument(IEnumerable<T> list)
        {
            _list = list;
        }


        public IEnumerable<T> Items
        {
            get
            {
                return _list;
            }
        }


        public override DevEnvItem GetInnerInstance()
        {
            return null;
        }
    }
}

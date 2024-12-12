using Odl.Tools.VisualStudio.DataExchange;
using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio
{
    public interface IProjectReferrer
    {
        bool IsMatching(IProjectReferrer i);

        ILinkedItem Owner { get; }
        IProjectReferrer Descendant { get; }

        IReferenceTarget Target { get; set; }
        string AbsolutePath { get; }
        string Name { get; }
        Guid Guid { get; }

        string TypeKey { get; }

        void ExchangeData(IDataExchangeTarget target);
    }
}

using Odl.Tools.VisualStudio.DataExchange;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio
{
    [Flags]
    public enum TargetResolutions : uint
    {
        Normal = 0,
        CannotMatchGuid = 1,
        CannotFindOnDisk = 2,
        AmbiguousGuidsInStack = 4,
        InconclusiveContent = 8
    }


    public interface IReferenceTarget
    {
        bool IsMatching(ILinkedItem project);
        bool IsMatching(IProjectReferrer projectRef);

        TargetResolutions Resolutions { get; }
      //  bool IsValid { get; }
        string Identity { get; }

        IList<IProjectReferrer> GetFlattenedDependencies(object source);

        List<ILinkedItem> Sources { get; }
        List<IProjectReferrer> Origins { get; }

        void ExchangeData(IDataExchangeTarget target);

        ILayer Layer { get; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio
{
    public interface ILinkedItem
    {
        string AbsolutePath { get; }
        string TypeKey { get; }
    }


    public interface ILinkingItem
    {
        IList<IProjectReferrer> Referrers { get; }
        string Identity { get; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.DataExchange
{
    public interface IDataExchangeTarget
    {
        void SetKnownHintPath(string path);
        void SetKnownProjectGuid(Guid uuid);

        void SetAssumedHintPath(string path);
        void SetAssumedProjectGuid(Guid uuid);
    }
}

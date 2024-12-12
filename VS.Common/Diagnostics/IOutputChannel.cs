using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.Diagnostics
{
    public class OutputRecord
    {
        public string Data { get; private set; }

        public string AuxInformation { get; set; }

        public string GroupId { get; set; }

        public OutputRecord(string data)
            : this(data, null)
        {
        }

        public OutputRecord(string data, string auxInfo)
        {
            Data = data;
            AuxInformation = auxInfo;
        }
    }



    public interface IReportable
    {
        void WriteLine(string data);

        //void WriteLine(string data, string groupId);

        void AppendRecord(string key, string groupId, OutputRecord data);

        void AppendRecord(string key, OutputRecord data);

        void FlushRecords(string key);

        void FlushAllRecords();

    }



    public interface IReportManager : IReportable
    {
        void RegisterChannel(string key, IReportChannel channel);

        bool UseFullPaths { get; set; }
    }



    public interface IReportChannel : IReportable
    {

    }
}

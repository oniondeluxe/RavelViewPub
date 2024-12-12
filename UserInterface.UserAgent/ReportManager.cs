using Odl.Tools.VisualStudio.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.Presentation
{
    public class ReportManager : IReportManager
    {
        Dictionary<string, IReportChannel> _channels;

        public bool UseFullPaths { get; set; }

        public ReportManager()
        {
            _channels = new Dictionary<string, IReportChannel>();
        }


        public void RegisterChannel(string key, IReportChannel channel)
        {
            _channels.Add(key, channel);
        }


        public void WriteLine(string data)
        {
            foreach (var item in _channels)
            {
                item.Value.WriteLine(data);
            }
        }


        public void AppendRecord(string key, OutputRecord data)
        {
            foreach (var item in _channels)
            {
                item.Value.AppendRecord(key, data);
            }
        }


        public void FlushRecords(string key)
        {
            foreach (var item in _channels)
            {
                item.Value.FlushRecords(key);
            }

        }


        public void AppendRecord(string key, string groupId, OutputRecord data)
        {
            foreach (var item in _channels)
            {
                item.Value.AppendRecord(key, groupId, data);
            }
        }


        public void FlushAllRecords()
        {
            foreach (var item in _channels)
            {
                item.Value.FlushAllRecords();
            }
        }
    }
}

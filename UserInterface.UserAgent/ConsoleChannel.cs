using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.Diagnostics
{
    public class ConsoleChannel : IReportChannel
    {
        Dictionary<string, List<OutputRecord>> _channels;
        ILogDevice _output;
        bool _verbose;

        public ConsoleChannel(ILogDevice output, bool verbose)
        {
            _channels = new Dictionary<string, List<OutputRecord>>();
            _output = output;
            _verbose = verbose;
        }

        public void AppendRecord(string key, OutputRecord data)
        {
            List<OutputRecord> theseToPrint = null;
            if (_channels.ContainsKey(key))
            {
                theseToPrint = _channels[key];
            }
            else
            {
                theseToPrint = new List<OutputRecord>();
                _channels.Add(key, theseToPrint);
            }

            theseToPrint.Add(data);
        }

        public void AppendRecord(string key, string groupId, OutputRecord data)
        {
            if (data.GroupId == null)
            {
                data.GroupId = groupId;
            }
            AppendRecord(key, data);

            //ReportManager.AppendRecord("GC", proj.FileInfo.Guid.ToString().ToUpper(), new OutputRecord("GC [" + proj.FileInfo.Guid.ToString().ToUpper() + "]: " + fn));
        }

        public void FlushRecords(string key)
        {
            List<OutputRecord> theseToPrint = null;
            if (_channels.ContainsKey(key))
            {
                theseToPrint = _channels[key];
                _channels.Remove(key);
            }

            if (theseToPrint != null)
            {
                var uniqueness = new HashSet<string>();
                var sorted = from elt in theseToPrint orderby elt.GroupId, elt.Data select elt;
                foreach (var item in sorted)
                {
                    if (!uniqueness.Contains(item.Data))
                    {
                        if (_verbose)
                        {
                            if (!string.IsNullOrEmpty(item.GroupId))
                            {
                                WriteLine(key + "(" + item.GroupId + "): " + item.Data);
                            }
                            else
                            {
                                WriteLine(key + ": " + item.Data);
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(item.GroupId))
                            {
                                WriteLine(item.GroupId + ": " + item.Data);                                
                            }
                            else
                            {
                                WriteLine(item.Data);
                            }                            
                        }
                        uniqueness.Add(item.Data);
                    }
                }
            }
        }


        public void FlushAllRecords()
        {
            var printThese = new List<string>();
            foreach (var item in _channels)
            {
                printThese.Add(item.Key);
            }
            foreach (var item in printThese)
            {
                FlushRecords(item);
            }
        }


        public void WriteLine(string data)
        {
            if (_output != null)
            {
                _output.WriteLine(data);
            }
            else
            {
                System.Diagnostics.Debug.WriteLine(data);
            }
        }
    }
}

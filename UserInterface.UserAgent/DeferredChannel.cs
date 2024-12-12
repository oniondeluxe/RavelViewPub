using Odl.Tools.VisualStudio.Diagnostics;
using Odl.Tools.VisualStudio.ObjectLibrary.Reporting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.Presentation
{
    public class DeferredChannel : IReportChannel
    {
        Dictionary<string, List<OutputRecord>> _channels;
        Dictionary<string, ReportRecipe> _recipes;

        public DeferredChannel()
        {
            _channels = new Dictionary<string, List<OutputRecord>>();
            _recipes = new Dictionary<string, ReportRecipe>();
        }


        public void RegisterRecipe(string key, ReportRecipe rec)
        {
            _recipes.Add(key, rec);
        }


        public ReportRecipe ResolveRecipe(string key)
        {
            return _recipes[key];
        }


        public void AppendRecord(string key, OutputRecord data)
        {
            AppendRecord(key, null, data);
        }


        public void AppendRecord(string key, string group, OutputRecord data)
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

            data.GroupId = group;
            theseToPrint.Add(data);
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
                var sorted = from elt in theseToPrint orderby elt.GroupId, elt.Data select elt;
                try
                {
                    BeginWrite(key);
                    foreach (var item in sorted)
                    {
                        WriteLine(key, item.GroupId, item.Data, item.AuxInformation);
                    }
                }
                finally
                {
                    EndWrite(key);
                }
            }
        }


        public void WriteLine(string key, string groupId, string data, string auxInformation)
        {
            // --- Add to the recipes, for later retrieval
            ReportRecipe rec = null;
            if (_recipes.ContainsKey(key))
            {
                rec = _recipes[key];
            }

            if (rec != null)
            {
                rec.WriteLine(data, groupId, auxInformation);
            }
        }


        private void BeginWrite(string key)
        {
            ReportRecipe rec = null;
            if (_recipes.ContainsKey(key))
            {
                rec = _recipes[key];
            }

            if (rec != null)
            {
                rec.BeginWrite();
            }
        }


        private void EndWrite(string key)
        {
            ReportRecipe rec = null;
            if (_recipes.ContainsKey(key))
            {
                rec = _recipes[key];
            }

            if (rec != null)
            {
                rec.EndWrite();
            }
        }



        public void WriteLine(string data)
        {
            // --- Add to the recipes, for later retrieval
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
    }
}

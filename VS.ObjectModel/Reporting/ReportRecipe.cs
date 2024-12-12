using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary.Reporting
{
    public class ReportRecipe : ITaggedItem
    {
        public event EventHandler<Tuple<string, string, string>> GotData;
        public event EventHandler BeginningWrite;
        public event EventHandler EndedWrite;

        public List<Tuple<string, string, string>> Lines { get; private set; }

        public object Tag { get; set; }

        public string TextData { get; set; }

        public bool HasUniqueRows { get; protected set; }
        
        public bool ExpandAll { get; protected set; }

        public bool HasGroupedData { get; protected set; }

        public ReportRecipe()
        {
            Lines = new List<Tuple<string, string, string>>();
            HasGroupedData = true;
            ExpandAll = true;
        }


        public void BeginWrite()
        {
            if (BeginningWrite != null)
            {
                BeginningWrite(this, null);
            }
        }


        public void EndWrite()
        {
            if (EndedWrite != null)
            {
                EndedWrite(this, null);
            }
        }


        public void WriteLine(string line, string groupId, string auxInformation)
        {
            var rec = new Tuple<string, string, string>(line, groupId, auxInformation);
            Lines.Add(rec);
            if (GotData != null)
            {
                GotData(this, rec);
            }
        }


        public void Reset()
        {
            Lines = new List<Tuple<string, string, string>>();
        }
    }



}

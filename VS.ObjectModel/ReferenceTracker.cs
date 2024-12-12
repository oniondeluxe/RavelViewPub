using Odl.Tools.VisualStudio.Formatting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    public class ReferenceTrackRecord
    {
        public string LibraryId { get; private set; }

        public IList<Project> Referrers { get; private set; }


        internal ReferenceTrackRecord(string libId)
        {
            LibraryId = libId;
            Referrers = new List<Project>();
        }
    }



    public class ReferenceTracker
    {
        Dictionary<string, ReferenceTrackRecord> _refs;

        public ReferenceTracker()
        {
            _refs = new Dictionary<string, ReferenceTrackRecord>();
        }


        public void AddReferences(Project proj)
        {
            if (proj.TypeKey == EntityTypes.CSharpProj)
            {
                foreach (var pref in proj.AssemblyReferences)
                {
                    // Is the lib included yet?
                    var record = default(ReferenceTrackRecord);

                    var vs = GetVersionString(pref.Data);
                    var key = pref.Name;
                    if(!string.IsNullOrWhiteSpace(vs))
                    {
                        key = key + "(" + vs + ")";
                    }
                    else
                    {
                        key = key + "(*)";
                    }
                    if (_refs.ContainsKey(key))
                    {
                        record = _refs[key];
                    }
                    else
                    {
                        record = new ReferenceTrackRecord(key);
                        _refs.Add(key, record);
                    }

                    record.Referrers.Add(proj);
                }
            }
        }


        private string GetVersionString(AssemblyReferenceSegment seg)
        {
            if (seg != null)
            {
                return seg.VersionString;
            }

            return string.Empty;
        }



        public IEnumerable<ReferenceTrackRecord> ReferenceTrackRecords
        {
            get
            {
                return from elt in _refs select elt.Value;
            }
        }
    }
}

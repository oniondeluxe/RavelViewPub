using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    class NamePartsElements
    {
        Dictionary<string, IList<Project>> _undesignedList;
        Dictionary<string, Dictionary<string, IList<Project>>> _keyedList;

        public NamePartsElements()
        {
            _undesignedList = new Dictionary<string, IList<Project>>();
            _keyedList = new Dictionary<string, Dictionary<string, IList<Project>>>();
        }


        public IEnumerable<Tuple<string, IList<Project>>> NameDuplicates
        {
            get
            {
                var lst = new List<Tuple<string, IList<Project>>>();
                lst.AddRange(GetNameDuplicates(_undesignedList));
                foreach (var item in _keyedList)
                {                
                    lst.AddRange(GetNameDuplicates(item.Value));
                }

                return lst;
            }
        }


        private static IEnumerable<Tuple<string, IList<Project>>> GetNameDuplicates(Dictionary<string, IList<Project>> src)
        {
            return from elt in src where elt.Value.Count > 1 select new Tuple<string, IList<Project>>(elt.Key, elt.Value);
        }


        public void AddProject(Project proj, string significantPart)
        {
            AddProjectToDict(_undesignedList, proj, significantPart);
        }


        public void AddProject(Project proj, string significantPart, string ending)
        {
            Dictionary<string, IList<Project>> dict = null;
            if (_keyedList.ContainsKey(ending.ToLower()))
            {
                dict = _keyedList[ending.ToLower()];
            }
            else
            {
                dict = new Dictionary<string, IList<Project>>();
                _keyedList.Add(ending.ToLower(), dict);
            }

            AddProjectToDict(dict, proj, significantPart);
        }


        private static void AddProjectToDict(Dictionary<string, IList<Project>> dict, Project proj, string significantPart)
        {
            IList<Project> foundRec = null;
            if (dict.ContainsKey(significantPart.ToLower()))
            {
                foundRec = dict[significantPart.ToLower()];
            }
            else
            {
                foundRec = new List<Project>();
                dict.Add(significantPart.ToLower(), foundRec);
            }

            proj.SignificantName = significantPart;
            foundRec.Add(proj);
        }
    }



    public class NamePartsLookup
    {
        string[] _approvedEndings;
        NamePartsElements _pieces;

        public NamePartsLookup(string[] approvedEndings)
        {
            _approvedEndings = approvedEndings;
            _pieces = new NamePartsElements();
        }


        public IEnumerable<Tuple<string, IList<Project>>> NameDuplicates
        {
            get
            {
                return _pieces.NameDuplicates;
            }
        }


        public void Register(Project proj)
        {
            var pNameSuffix = proj.FileInfo.ProjectName;
            var parts = GetNameParts(pNameSuffix);
            Register(parts, proj);
        }


        private void Register(string[] parts, Project proj)
        {
            // Skip the ending?
            var significantPart = parts[parts.Length - 1];
            var skipEnding = false;
            var ending = string.Empty;
            if (parts.Length > 1)
            {
                var last = significantPart;
                foreach (var item in _approvedEndings)
                {
                    if (item.Equals(last, StringComparison.InvariantCultureIgnoreCase))
                    {
                        skipEnding = true;
                        ending = item;
                        break;
                    }
                }
            }
            if (skipEnding)
            {
                significantPart = parts[parts.Length - 2];
            }


            if (string.IsNullOrEmpty(ending))
            {
                _pieces.AddProject(proj, significantPart);
            }
            else
            {
                _pieces.AddProject(proj, significantPart, ending);
            }
        }



        private string[] GetNameParts(string pNameSuffix)
        {
            var s = pNameSuffix.Split(".".ToCharArray());
            return s;
        }


    }
}

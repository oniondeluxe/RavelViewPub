using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio
{
    public class ProjectTypeRegistry
    {
        public enum ProjectTypes
        {
            Solution,
            Project
        }


        public class ProjectTypeRegistryCollection
        {
            private ProjectTypeRegistry _reg;

            public ProjectTypeRegistryCollection(ProjectTypeRegistry reg)
            {
                _reg = reg;
            }


            public IEnumerable<string> this[ProjectTypes st]
            {
                get
                {
                    Dictionary<string, ProjectType> foundElt = null;
                    if (_reg._projectTypes.ContainsKey(st))
                    {
                        foundElt = _reg._projectTypes[st];
                    }

                    if (foundElt != null)
                    {
                        return from elt in foundElt select elt.Key;
                    }
                    else
                    {
                        return new List<string>();
                    }
                }
            }
        }


        Dictionary<ProjectTypes, Dictionary<string, ProjectType>> _projectTypes;
        Dictionary<ProjectType, IList<ILinkedItem>> _ptSolutionAssoc;


        public ProjectTypeRegistry()
        {
            _projectTypes = new Dictionary<ProjectTypes, Dictionary<string, ProjectType>>();
            _ptSolutionAssoc = new Dictionary<ProjectType, IList<ILinkedItem>>();
        }


        public void AddProjectType(ProjectType proj, ProjectTypes subType)
        {
            Dictionary<string, ProjectType> foundElt = null;
            if (_projectTypes.ContainsKey(subType))
            {
                foundElt = _projectTypes[subType];
            }

            if (foundElt == null)
            {
                foundElt = new Dictionary<string, ProjectType>();
                _projectTypes.Add(subType, foundElt);
            }

            foundElt.Add(proj.Extension, proj);
        }


        public ProjectType GetFromExtension(string key)
        {
            foreach (var item in _projectTypes)
            {
                if (item.Value.ContainsKey(key))
                {
                    return item.Value[key];
                }
            }

            return null;
        }


        public ProjectType GetFromFileExtension(string key)
        {
            foreach (var item in _projectTypes)
            {
                foreach (var si in item.Value)
                {
                    var hits = si.Value.GetFromFileExtension(key);
                    if (hits != null)
                    {
                        return hits;
                    }
                }
            }

            return null;
        }


        public ProjectTypeRegistryCollection Patterns
        {
            get
            {
                return new ProjectTypeRegistryCollection(this);
            }
        }


        public IEnumerable<string> HandledPatterns
        {
            get
            {
                var res = new List<string>();
                foreach (var item in _projectTypes)
                {
                    foreach (var si in item.Value)
                    {
                        res.AddRange(si.Value.HandledPatterns);
                    }
                }

                return res;
            }
        }


        public void RegisterSolution(ProjectType pt, ILinkedItem solution)
        {
            IList<ILinkedItem> hits = null;
            if (_ptSolutionAssoc.ContainsKey(pt))
            {
                hits = _ptSolutionAssoc[pt];
            }
            else
            {
                hits = new List<ILinkedItem>();
                _ptSolutionAssoc.Add(pt, hits);
            }

            hits.Add(solution);
        }


        public IEnumerable<ILinkedItem> GetSolutionsForProjectTypes(IEnumerable<ProjectType> ptList)
        {
            HashSet<ILinkedItem> uniqueSolutions = new HashSet<ILinkedItem>();

            foreach (var pt in ptList)
            {
                IList<ILinkedItem> hits = null;
                if (_ptSolutionAssoc.ContainsKey(pt))
                {
                    hits = _ptSolutionAssoc[pt];
                }

                if (hits != null)
                {
                    foreach (var li in hits)
                    {
                        if (!uniqueSolutions.Contains(li))
                        {
                            uniqueSolutions.Add(li);
                        }
                    }
                }
            }

            return from elt in uniqueSolutions select elt;
        }
    }
}

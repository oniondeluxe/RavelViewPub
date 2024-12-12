using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    public class ReferrersIndexer
    {
        [Flags]
        public enum ReferenceTypes : uint
        {
            None = 0,
            Solution = 1,
            Project = 2,
            SourceFile = 4,
            All = Solution | Project | SourceFile
        }


        private List<ILinkingItem> _links;
        private Project _owner;


        internal ReferrersIndexer(List<ILinkingItem> links, Project owner)
        {
            _links = links;
            _owner = owner;
        }


        public IEnumerable<IProjectReferrer> this[ReferenceTypes refs]
        {
            get
            {
                if (_owner.ToString() == "Trio.Common.Options")
                {
                    int u = 9;
                }


                var uniqueHits = new Dictionary<string, IProjectReferrer>();

                foreach (var pref in _links)
                {
                    var incl = true;
                    if (((refs & ReferenceTypes.Solution) == ReferenceTypes.Solution) || ((refs & ReferenceTypes.Project) == ReferenceTypes.Project))
                    {
                        incl = pref.Identity == "G" || pref.Identity == "L";
                    }

                    if (incl)
                    {
                        foreach (var link in pref.Referrers)
                        {
                            var path = link.Owner.AbsolutePath.ToLower();
                            if (!uniqueHits.ContainsKey(path))
                            {
                                uniqueHits.Add(path, link);
                            }
                        }
                    }
                }

                return from elt in uniqueHits select elt.Value;
            }
        }
    }
}

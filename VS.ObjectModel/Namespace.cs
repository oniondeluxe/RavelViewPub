using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    public class Namespace : DevEnvItem
    {
        public string NamespaceName { get; private set; }
        

        public Namespace(string nsName)
            :base(null)
        {
            NamespaceName = nsName;
        }
    }



    public class NamespaceReferences : Namespace
    {
        private List<Project> _referredProjects;


        public NamespaceReferences(string nsName)
            : base(nsName)
        {
            _referredProjects = new List<Project>();
        }


        public void AddProject(Project proj)
        {
            _referredProjects.Add(proj);
        }


        public bool RemoveProject(Project proj)
        {
            Project foundItem = null;
            foreach (var item in _referredProjects)
            {
                if(item == proj)
                {
                    foundItem = item;
                    break;
                }
            }

            if(foundItem != null)
            {
                _referredProjects.Remove(foundItem);
            }

            return _referredProjects.Count == 0;
        }


        public IEnumerable<Project> ReferredProjects
        {
            get
            {
                return _referredProjects;
            }
        }
    }
}

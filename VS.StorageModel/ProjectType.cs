using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio
{
    public class ProjectType
    {
        private List<string> _extensions;


        public string Extension { get; private set; }


        public ProjectType(string extension)
            : this(extension, new string[] { })
        {
        }


        public ProjectType(string extension, string[] extensions)
        {
            Extension = extension;
            _extensions = new List<string>();
            if (extensions != null)
            {
                _extensions.AddRange(extensions);
            }
        }


        public void RegisterExtension(string ext)
        {
            _extensions.Add(ext);
        }


        public IEnumerable<string> HandledExtensions
        {
            get
            {
                return _extensions;
            }
        }


        public ProjectType GetFromFileExtension(string fnExt)
        {
            var qry = from elt in _extensions where (elt).Equals(fnExt, StringComparison.InvariantCultureIgnoreCase) select elt;

            if (qry.FirstOrDefault() != null)
            {
                return this;
            }
            else
            {
                return null;
            }
        }


        public IEnumerable<string> HandledPatterns
        {
            get
            {
                var lst = new List<string>();
                if (IsHandled)
                {
                    lst.Add(Extension);
                }
                lst.AddRange(HandledInternalPatterns);
                return lst;
            }
        }


        protected virtual bool IsHandled
        {
            get
            {
                return true;
            }
        }


        protected virtual IEnumerable<string> HandledInternalPatterns
        {
            get
            {
                return _extensions;
            }
        }
    }
}

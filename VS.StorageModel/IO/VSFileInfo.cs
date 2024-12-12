using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.IO
{
    public class VSFileInfo
    {
        public string ProjectName { get; set; }

        public string FileName { get; set; }

        public string RelativeDirectory { get; set; }

        public string RootPath { get; set; }

        public bool IsLibrary { get; set; }

        public Guid Guid { get; set; }

        public long Revision { get; set; }

        public DateTime RevisionDate { get; set; }

        public string Author { get; set; }

        public IList<string> Elements { get; set; }
        
        public int NumExternalItems { get; set; }

        public VSFileInfo()
        {

        }
    }
}

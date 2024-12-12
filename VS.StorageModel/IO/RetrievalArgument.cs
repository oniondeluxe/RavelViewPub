using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.IO
{
    public class RetrievalArgument
    {
       // public DevEnvItem DevEnvItem { get; set; }

        public VSFileInfo FileInfo { get; set; }

        public bool Cancel { get; set; }

        //public virtual DevEnvItem GetInnerInstance()
        //{
        //    return null;
        //}
    }
}

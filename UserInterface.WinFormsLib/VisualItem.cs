using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.Presentation
{
    class VisualItem : IVisualItem
    {
        public VisualItem(ITaggedItem innerInstance)
        {
            InnerInstance = innerInstance;
        }


        public ITaggedItem InnerInstance { get; set; }


        public IItemViewer Viewer { get; set; }
        
        //public IItemViewer<DevEnvItem> Viewer2 { get; set; }
    }
}

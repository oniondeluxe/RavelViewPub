using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.Presentation
{
    public interface IVisualItem
    {
        ITaggedItem InnerInstance { get; set; }

        IItemViewer Viewer { get; set; }

       // IItemViewer<DevEnvItem> Viewer2 { get; set; }
    }
}

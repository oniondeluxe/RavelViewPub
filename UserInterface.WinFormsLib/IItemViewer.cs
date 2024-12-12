using Odl.Tools.VisualStudio.IO;
using Odl.Tools.VisualStudio.ObjectLibrary.Parsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Odl.Tools.Presentation
{
    public interface IItemViewer
    {
        Control Control { get; }

        void Populate(ITaggedItem data, ViewFactory factory);

        event Func<IRepositoryBuilder> RequestBuilder;

        string HelpText { get; }

        IItemViewer InnerViewer { get; }
    }


    public interface IItemViewer<in T> : IItemViewer
        where T : ITaggedItem
    {
        void Populate(T data, ViewFactory factory);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.IO
{
    public interface ITaggedItem
    {
        object Tag { get; set; }

        string TextData { get; }
    }


    public class DevEnvItem : ITaggedItem
    {
        //[Flags]
        //public enum StatusType : uint
        //{
        //    StatusOK,
        //    ImproperNaming = 1
        //}
        
        public object Tag { get; set; }

        public virtual string TextData
        {
            get
            {
                return string.Empty;
            }
        }

        public IPathSyntax PathSyntax { get; private set; }

        public DevEnvItem(IPathSyntax syntax)
        {
            PathSyntax = syntax;
        }
    }
}

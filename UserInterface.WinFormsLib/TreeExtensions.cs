using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Odl.Tools.Presentation
{
    static class TreeExtensions
    {
        //public static RetrievalArgument ToModel(this TreeNode node)
        //{
        //    if (node != null)
        //    {
        //        var args = ToVisualItem(node);

        //        if (args != null)
        //        {
        //            return args.InnerInstance as RetrievalArgument;
        //        }
        //    }

        //    return null;
        //}


        public static IVisualItem ToVisualItem(this TreeNode node)
        {
            if (node != null)
            {
                return node.Tag as IVisualItem;
            }

            return null;
        }


        public static IVisualItem ToVisualItem(this ListViewItem node)
        {
            if (node != null)
            {
                return node.Tag as IVisualItem;
            }

            return null;
        }
    }
}

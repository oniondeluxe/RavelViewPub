using Odl.Tools.VisualStudio.Diagnostics;
using Odl.Tools.VisualStudio.ObjectLibrary;
using Odl.Tools.VisualStudio.Parsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Odl.Tools.Presentation.Controllers
{
    class LayersTreeController : TreeController
    {
        public static int ICN_LAYER;

        public LayersTreeController(SolutionBuilder builder, TreeView view, ViewFactory factory, Panel container, TabPage page, IReportManager channel)
            : base(builder, view, factory, container, page, channel)
        {
            builder.ProjectRetrivalDone += (s, rep) =>
            {
                SafeExecute(() =>
                {
                    PopulateLayers(rep);
                });
            };

            builder.ProjectRetrivalStart += (s, args) =>
            {
                SafeExecute(() =>
                {
                    View.Cursor = Cursors.AppStarting;
                });
            };


            builder.RegenerationDone += (s, rep) =>
            {
                SafeExecute(() =>
                {
                    View.Cursor = Cursors.Default;
                });
            };
        }


        public void PopulateLayers(CodeRepository rep)
        {
            try
            {
                View.BeginUpdate();
                View.Nodes.Clear();

                foreach (var lrDef in rep.LayerDefinitions)
                {
                    var tn = View.Nodes.Add(lrDef.Name, lrDef.Name, ICN_LAYER, ICN_LAYER);
                    tn.Tag = new VisualItem(lrDef);
                    lrDef.Tag = tn;

                    PopulateSubLayers(tn, lrDef);
                }
            }
            finally
            {
                View.EndUpdate();
            }
        }


        private void PopulateSubLayers(TreeNode subRoot, LayerDefinition parent)
        {
            foreach (var sub in parent.SubLayers)
            {
                var tn = subRoot.Nodes.Add(sub.Name, sub.Name, ICN_LAYER, ICN_LAYER);
                tn.Tag = new VisualItem(sub);
                sub.Tag = tn;

                PopulateSubLayers(tn, sub);
            }
        }

    }
}

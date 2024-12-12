using Odl.Tools.VisualStudio.Diagnostics;
using Odl.Tools.VisualStudio.ObjectLibrary.Reporting;
using Odl.Tools.VisualStudio.Parsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Odl.Tools.Presentation.Controllers
{
    class ReportsListController : ListController
    {
        //const int ICN_PROJECT_ORPHAN = 10;
        //const int ICN_NULL_GUID = 115;
        //const int ICN_COLLISION = 114;
        //const int ICN_EXTERNALS = 116;

        public static int ICN_PROJECT_ORPHAN;
        public static int ICN_NULL_GUID;
        public static int ICN_COLLISION;
        public static int ICN_EXTERNALS;


        public ListView View { get; private set; }

        private DeferredChannel _channel;

        public ReportsListController(SolutionBuilder builder, ListView view, ViewFactory factory, Panel container, TabPage page, DeferredChannel channel)
            : base(builder, factory, container, page, null)
        {
            View = view;
            _channel = channel;

            View.SelectedIndexChanged += (s, e) =>
            {
                var cur = Cursor.Current;
                try
                {
                    Cursor.Current = Cursors.WaitCursor;
                    if (View.SelectedItems.Count == 1)
                    {
                        AdjustViewer(View.SelectedItems[0]);
                    }
                }
                finally
                {
                    Cursor.Current = cur;
                }
            };

            builder.RegenerationDone += (s, args) =>
            {
                // Fill in reports
            };
        }


        public void PopulateReportRecipes()
        {
            var li = View.Items.Add("GUID Collisions", ICN_COLLISION);
            li.Tag = new VisualItem(_channel.ResolveRecipe(GuidConflictRecipe.Key));

            li = View.Items.Add("Name Collisions (fully qualified)", ICN_COLLISION);
            li.Tag = new VisualItem(_channel.ResolveRecipe(NameConflictRecipe.Key));

            li = View.Items.Add("Name Collisions (relative)", ICN_COLLISION);
            li.Tag = new VisualItem(_channel.ResolveRecipe(NamePartsConflictRecipe.Key));

            li = View.Items.Add("Null GUID", ICN_NULL_GUID);
            li.Tag = new VisualItem(_channel.ResolveRecipe(GuidNullRecipe.Key));

            li = View.Items.Add("Orphaned projects", ICN_PROJECT_ORPHAN);
            li.Tag = new VisualItem(_channel.ResolveRecipe(OrphanedProjectRecipe.Key));

            li = View.Items.Add("External components", ICN_EXTERNALS);
            li.Tag = new VisualItem(_channel.ResolveRecipe(ExternalReferenceRecipe.Key));
        }


        protected void AdjustViewer(ListViewItem treeNode)
        {
            var vi = treeNode.ToVisualItem();
            AdjustViewer(vi);
        }
    }
}

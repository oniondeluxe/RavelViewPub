using Odl.Tools.VisualStudio.Parsing;
using Odl.Tools.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odl.Tools.VisualStudio.Diagnostics;

namespace Odl.Tools.Presentation.Controllers
{
    class HistoryListController : ListController
    {
        public static int ICN_LOGITEM;

        public ListView View { get; private set; }


        public HistoryListController(SolutionBuilder builder, ListView view, ViewFactory factory, Panel container, TabPage page, IReportManager channel)
            : base(builder, factory, container, page, channel)
        {
            View = view;

            //  TreeControllers.Instance.Add(this);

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

            //(TabPage.Parent as TabControl).Selected += (s, a) =>
            //    {
            //        if (a.TabPage == TabPage)
            //        {
            //            SwitchViewer();
            //        }
            //    };


            builder.RegenerationDone += (s, args) =>
                {
                    SafeExecute(() =>
                    {
                        View.Cursor = Cursors.Default;
                    });
                };


            builder.ProjectRetrivalStart += (s, args) =>
                {
                    SafeExecute(() =>
                    {
                        View.Cursor = Cursors.AppStarting;
                    });
                };


            builder.HistoryItemRetrieve += (s, retrivalArgs) =>
                {
                    SafeExecute(() =>
                    {
                        var args = retrivalArgs.Instance;
                        var lv = View.Items.Add(args.FileInfo.Revision.ToString(), ICN_LOGITEM);
                        lv.SubItems.Add(args.FileInfo.RevisionDate.ToShortDateString());
                        lv.SubItems.Add(args.FileInfo.Author);
                        lv.Tag = args.FileInfo;
                        var vi = new VisualItem(retrivalArgs.Instance);
                        lv.Tag = vi;
                        args.Tag = lv;
                    });
                };
        }


        protected void AdjustViewer(ListViewItem treeNode)
        {
            var vi = treeNode.ToVisualItem();
            AdjustViewer(vi);
        }


        protected void SafeExecute(Action func)
        {
            lock (_lock)
            {
                // if (_isRunning)
                {
                    View.BeginInvoke(new Action(() =>
                    {
                        func();
                    }));
                }
            }
        }

    }
}

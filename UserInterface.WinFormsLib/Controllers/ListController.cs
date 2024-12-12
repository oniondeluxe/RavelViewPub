using Odl.Tools.VisualStudio.Diagnostics;
using Odl.Tools.VisualStudio.Parsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Odl.Tools.Presentation.Controllers
{
    class ListController
    {
        protected static object _lock = new object();

        public ViewFactory Factory { get; private set; }

        public Panel Panel { get; private set; }

        public TabPage TabPage { get; private set; }

        public SolutionBuilder Builder { get; private set; }
        
        public IReportManager ReportManager { get; private set; }


        public ListController(SolutionBuilder builder, ViewFactory factory, Panel container, TabPage page, IReportManager channel)
        {
            Builder = builder;
            Panel = container;
            Factory = factory;
            TabPage = page;
            ReportManager = channel;

            (TabPage.Parent as TabControl).Selected += (s, a) =>
            {
                if (a.TabPage == TabPage)
                {
                    SwitchViewer();
                }
            };

        }


        protected void SwitchViewer()
        {
            Panel.Controls.Clear();
            AdjustHelpText(null);

            var existingControl = TabPage.Tag as Control;
            if (existingControl != null)
            {
                existingControl.Dock = DockStyle.Fill;
                Panel.Controls.Add(existingControl);

                AdjustHelpText(existingControl);
            }
        }


        protected void AdjustHelpText(Control sCtl)
        {
            if (TreeControllers.Instance.HelpTextLabel != null)
            {
                var viewer = sCtl as IItemViewer;
                if (viewer != null)
                {
                    var innerViewer = viewer.InnerViewer;
                    if (innerViewer != null)
                    {
                        viewer = innerViewer;
                    }

                    TreeControllers.Instance.HelpTextLabel.Text = viewer.HelpText;
                }
                else
                {
                    TreeControllers.Instance.HelpTextLabel.Text = string.Empty;
                }
            }
        }


        protected void AdjustViewer(IVisualItem vi)
        {
            //var vi = treeNode.ToVisualItem();
            Control insertThis = null;
            if (vi != null)
            {
                // Do we have viewer or need to create one?
                if (vi.Viewer == null)
                {
                    var data = vi.InnerInstance;
                    var viewer = Factory.CreateViewer(data);
                    if (viewer != null)
                    {
                        insertThis = viewer.Control;
                        vi.Viewer = viewer;
                        vi.Viewer.Populate(data, Factory);
                    }
                }
                else
                {
                    insertThis = vi.Viewer.Control;
                }
            }

            // Swap in the panel
            AdjustHelpText(null);
            if (insertThis != null)
            {
                // Compare to existing
                Control existing = null;
                if (Panel.Controls.Count > 0)
                {
                    existing = Panel.Controls[0];
                }

                if (existing != insertThis)
                {
                    Panel.Controls.Clear();
                    insertThis.Dock = DockStyle.Fill;
                    Panel.Controls.Add(insertThis);
                    TabPage.Tag = insertThis;
                    AdjustHelpText(insertThis);
                }
            }
            else
            {
                Panel.Controls.Clear();
            }
        }

    }
}

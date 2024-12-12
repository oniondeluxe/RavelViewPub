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
    class TreeController : ListController
    {
        private const string C_ProjectEditorName = "ProjectEditor.Name";
        private const string C_ProjectEditorPath = "ProjectEditor.Path";


        protected virtual void ExecEdit(string path)
        {
            var cmd = new System.Diagnostics.Process();
            cmd.StartInfo.FileName = Factory.GetConfigValue(C_ProjectEditorPath); // @"C:\Program Files (x86)\Notepad++\notepad++.exe";
            cmd.StartInfo.Arguments = path;
            cmd.Start();
        }


        protected string EditorName
        {
            get
            {
                return Factory.GetConfigValue(C_ProjectEditorName);
            }
        }



        public TreeView View { get; private set; }


        public TreeController(SolutionBuilder builder, TreeView view, ViewFactory factory, Panel container, TabPage page, IReportManager channel)
            : base(builder, factory, container, page, channel)
        {
            View = view;

            TreeControllers.Instance.Add(this);

            View.AfterSelect += (s, e) =>
                {
                    var cur = Cursor.Current;
                    try
                    {
                        Cursor.Current = Cursors.WaitCursor;
                        AdjustViewer(e.Node);
                    }
                    finally
                    {
                        Cursor.Current = cur;
                    }
                };

            View.NodeMouseClick += (s, args) =>
            {
                if (args.Button == MouseButtons.Right)
                {
                    DisplayMenu(args.Node, args.Location);
                }
            };

            //(TabPage.Parent as TabControl).Selected += (s, a) =>
            //    {
            //        if (a.TabPage == TabPage)
            //        {
            //            SwitchViewer();
            //        }
            //    };
        }


        public virtual void BeginBuild()
        {
            //lock (_lock)
            //{
            //    _isRunning = true;
            //}
        }


        public virtual void EndBuild()
        {

        }


        protected virtual void DisplayMenu(TreeNode node, System.Drawing.Point pt)
        {
            System.Diagnostics.Debug.WriteLine("TN: [" + node.Text + "]");
            View.ContextMenu = null;

            var w = (View.Parent.Parent.Parent.Parent.Parent.Parent as MainForm);
            if (w != null)
            {
                var items = BuildMenuItems(node);
                if ((items != null) && (items.ToList().Count > 0))
                {
                    var strip = new ContextMenu(items);
                    View.ContextMenu = strip;
                    //strip.Show(View, pt);
                }
            }
        }


        protected virtual MenuItem[] BuildMenuItems(TreeNode node)
        {
            return new MenuItem[] { };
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

        protected void AdjustViewer(TreeNode treeNode)
        {
            var vi = treeNode.ToVisualItem();
            AdjustViewer(vi);
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odl.Tools.VisualStudio.ObjectLibrary.Reporting;
using Odl.Tools.VisualStudio.IO;

namespace Odl.Tools.Presentation.Viewers
{
    public partial class ReportViewer : NodeViewer, IItemViewer<ReportRecipe>
    {
        public ReportViewer()
        {
            InitializeComponent();
        }


        public void Populate(ReportRecipe data, ViewFactory factory)
        {
            ExecPopulate(data, factory);
        }


        public override void Populate(ITaggedItem data, ViewFactory factory)
        {
            ExecPopulate(data as ReportRecipe, factory);
        }


        private void AddNode(ReportRecipe recipe, string data, string gid, string tooltip)
        {
            TreeNode subRoot = null;
            HashSet<string> uniqueness = null;
            if (!string.IsNullOrEmpty(tooltip))
            {
                tvData.ShowNodeToolTips = true;
            }

            var tag = tvData.Tag as Dictionary<string, TreeNode>;
            if (tag != null)
            {
                if (!string.IsNullOrEmpty(gid))
                {
                    var groupId = gid.ToLower();
                    if (tag.ContainsKey(groupId))
                    {
                        subRoot = tag[groupId];
                    }
                    else
                    {
                        subRoot = tvData.Nodes.Add(gid);
                        //subRoot.TreeView.ShowNodeToolTips = true;
                        subRoot.Tag = new HashSet<string>();
                        tag.Add(groupId, subRoot);
                    }
                }
            }


            var coll = tvData.Nodes;
            if (subRoot != null)
            {
                uniqueness = subRoot.Tag as HashSet<string>;
                coll = subRoot.Nodes;
            }

            bool add = true;
            if (uniqueness != null)
            {
                var dataKey = data.ToLower();
                if (!uniqueness.Contains(dataKey))
                {
                    uniqueness.Add(dataKey);
                }
                else
                {
                    add = false;
                }
            }
            if (add)
            {
                var n = coll.Add(data);
                if (!string.IsNullOrEmpty(tooltip))
                {
                    n.ToolTipText = tooltip;
                }
            }
        }


        private void ExecPopulate(ReportRecipe data, ViewFactory factory)
        {
            if (!data.HasGroupedData)
            {
                tvData.ShowLines = false;
                tvData.ShowRootLines = false;
            }

            data.BeginningWrite += (s, args) =>
                {
                    SafeExecute(() =>
                        {
                            tvData.BeginUpdate();
                            tvData.Nodes.Clear();

                            tvData.Tag = new Dictionary<string, TreeNode>();
                        });
                };

            data.GotData += (s, line) =>
                {
                    SafeExecute(() =>
                    {
                        AddNode(data, line.Item1, line.Item2, line.Item3);
                    });

                    //tvData.Nodes.Add(line);
                };

            data.EndedWrite += (s, args) =>
            {
                SafeExecute(() =>
                {
                    if (data.ExpandAll)
                    {
                        tvData.ExpandAll();
                    }
                    tvData.EndUpdate();
                });
            };


            try
            {
                tvData.BeginUpdate();
                tvData.Nodes.Clear();
                tvData.Tag = new Dictionary<string, TreeNode>();
                foreach (var item in data.Lines)
                {
                    AddNode(data, item.Item1, item.Item2, item.Item3);
                }
            }
            finally
            {
                if (data.ExpandAll)
                {
                    tvData.ExpandAll();
                }
                tvData.EndUpdate();
            }

            data.Reset();
        }
    }
}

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
    class NamespaceTreeController : TreeController
    {
        public static int ICN_NAMESPACE;
        public static int ICN_PROJECT_PLAIN;

        public NamespaceTreeController(SolutionBuilder builder, TreeView view, ViewFactory factory, Panel container, TabPage page, IReportManager channel)
            : base(builder, view, factory, container, page, channel)
        {
            builder.NamespaceUpdated += (s, args) =>
            {
                //var ctl = new NamespaceTreeController(tvNamespaces, ICN_PROJECT_PLAIN, ICN_NAMESPACE);
                UpdateNamespace(args.OldValue, args.NewValue);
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

            builder.ProjectRetrivalDone += (s, rep) =>
            {
                SafeExecute(() =>
                {
                    PopulateNamespaces(rep);
                });
            };
        }


        public void PopulateNamespaces(CodeRepository rep)
        {
            try
            {
                View.BeginUpdate();
                View.Nodes.Clear();

                var sortedNs = from elt in rep.AllNamespaces orderby elt.NamespaceName select elt;

                foreach (var ns in sortedNs)
                {
                    var nsn = ns.NamespaceName;
                    if (string.IsNullOrWhiteSpace(nsn))
                    {
                        nsn = "<Blank>";
                    }

                    var tn = View.Nodes.Add(nsn, nsn, ICN_NAMESPACE, ICN_NAMESPACE);
                    foreach (var proj in ns.ReferredProjects)
                    {
                        tn.Nodes.Add(proj.ToString(), proj.ToString(), ICN_PROJECT_PLAIN, ICN_PROJECT_PLAIN);
                    }
                    tn.Tag = new VisualItem(ns);
                    ns.Tag = tn;
                }
            }
            finally
            {
                View.EndUpdate();
            }
        }


        public void UpdateNamespace(NamespaceReferences oldValue, NamespaceReferences newValue)
        {
            try
            {
                View.BeginUpdate();

                var oldTreeNode = oldValue.Tag as TreeNode;
                if (oldTreeNode != null)
                {
                    if (oldValue.ReferredProjects.ToList().Count == 0)
                    {
                        View.Nodes.Remove(oldTreeNode);
                    }
                    else
                    {
                        // Remove from tree if not last
                        var existingNodes = new List<TreeNode>();
                        var removeTheseNodes = new List<TreeNode>();
                        foreach (TreeNode node in oldTreeNode.Nodes)
                        {
                            existingNodes.Add(node);        // AddRange in reality
                            removeTheseNodes.Add(node);
                        }

                        var keepTheseNodes = new List<TreeNode>();
                        foreach (var oldNode in oldValue.ReferredProjects)
                        {
                            keepTheseNodes.Add(oldNode.Tag as TreeNode);
                        }

                        foreach (var existing in existingNodes)
                        {
                            foreach (var shouldBeKept in keepTheseNodes)
                            {
                                if (shouldBeKept.ToString() == existing.ToString())
                                {
                                    removeTheseNodes.Remove(existing);
                                    break;
                                }
                            }
                        }

                        // The real removal
                        foreach (var node in removeTheseNodes)
                        {
                            oldTreeNode.Nodes.Remove(node);
                        }
                    }
                }
                var newTreeNode = newValue.Tag as TreeNode;
                if (newTreeNode == null)
                {
                    // Add new first
                    newTreeNode = View.Nodes.Add(newValue.NamespaceName, newValue.NamespaceName, ICN_NAMESPACE, ICN_NAMESPACE);
                    newTreeNode.Tag = new VisualItem(newValue);
                    newValue.Tag = newTreeNode;
                }

                var proj = newValue.ReferredProjects.Last();
                newTreeNode.Nodes.Add(proj.ToString(), proj.ToString(), ICN_PROJECT_PLAIN, ICN_PROJECT_PLAIN);
            }
            finally
            {
                View.EndUpdate();
            }
        }
    }
}

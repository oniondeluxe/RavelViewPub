using Odl.Tools.VisualStudio.ObjectLibrary;
using Odl.Tools.VisualStudio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odl.Tools.VisualStudio.Parsing;
using Odl.Tools.VisualStudio.Diagnostics;

namespace Odl.Tools.Presentation.Controllers
{
    class SolutionTreeController : TreeController
    {
        public static int ICN_PROJREF_GOOD;
        public static int ICN_PROJREF_MISSING;
        public static int ICN_PROJREF_PATH_MISSING;
        public static int ICN_PROJREF_GUID_MISSING;
        public static int ICN_PROJREF_MULTIPLE_GUIDS;

        public static int ICN_SOLUTION_PENDING;
        public static int ICN_SOLUTION_LOADED;
        public static int ICN_SOLUTION_ERROR;
        public static int ICN_SOLUTION_INCONCLUSIVE;
        public static int ICN_PROJREF_INCOMPLETE;

        public SolutionTreeController(SolutionBuilder builder, TreeView view, ViewFactory factory, Panel container, TabPage page, IReportManager channel)
            : base(builder, view, factory, container, page, channel)
        {
            builder.SolutionRetrivalStart += (s, args) =>
                {
                    View.BeginUpdate();
                    View.Nodes.Clear();
                };

            builder.SolutionRetrieving += (s, args) =>
                {
                    //return;
                    //var solName = System.IO.Path.GetFileName(args.FileInfo.FileName);

                    //if (!solName.Equals(@"EI.Release.OAMPSSnapin.sln", StringComparison.InvariantCultureIgnoreCase))
                    //{
                    //    args.Cancel = true;
                    //}
                };

            builder.SolutionRetrieved += (s, args) =>
                {
                    AddSolutionToTree(args.Instance.Root.RootLocation.ToString(), args);
                };

            builder.SolutionRetrivalDone += (s, args) =>
                {
                    View.EndUpdate();
                    if (args == null)
                    {
                        View.Cursor = Cursors.AppStarting;
                    }
                };

            builder.RegenerationDone += (s, args) =>
                {
                    SafeExecute(() =>
                    {
                        View.Cursor = Cursors.Default;
                    });
                };

            builder.InclusionsProcessed += (s, args) =>
                {
                    // We get here when there is something more found about a solution
                    SafeExecute(() =>
                    {
                        CreateSolutionSubNodes(args);
                    });
                };

            builder.ReferenceTargetsProcessed += (s, args) =>
                {
                    // Make sure to adjust icons if we have mismatches between whats included and whats needed
                    SafeExecute(() =>
                    {
                        AdjustMissingTargets(args.Instance);
                    });
                };

        }


        private int ResolveIcon(VisualStudio.TargetResolutions targetResolutions, int defaultIcnIdx)
        {
            if (
                ((targetResolutions & VisualStudio.TargetResolutions.CannotFindOnDisk) == VisualStudio.TargetResolutions.CannotFindOnDisk)
                && ((targetResolutions & VisualStudio.TargetResolutions.CannotMatchGuid) == VisualStudio.TargetResolutions.CannotMatchGuid))
            {
                return ICN_PROJREF_MISSING;
            }
            else if ((targetResolutions & VisualStudio.TargetResolutions.CannotFindOnDisk) == VisualStudio.TargetResolutions.CannotFindOnDisk)
            {
                return ICN_PROJREF_PATH_MISSING;
            }
            else if ((targetResolutions & VisualStudio.TargetResolutions.CannotMatchGuid) == VisualStudio.TargetResolutions.CannotMatchGuid)
            {
                return ICN_PROJREF_GUID_MISSING;
            }
            if ((targetResolutions & VisualStudio.TargetResolutions.AmbiguousGuidsInStack) == VisualStudio.TargetResolutions.AmbiguousGuidsInStack)
            {
                return ICN_PROJREF_MULTIPLE_GUIDS;
            }
            else
            {
                return defaultIcnIdx;
            }
        }


        public void CreateSolutionSubNode(TreeNode treeNode, ProjectInclusion data)
        {
            if (treeNode != null)
            {
                TreeNode sub = null;
                if (treeNode.ImageIndex != ICN_SOLUTION_ERROR)
                {
                    treeNode.ImageIndex = ICN_SOLUTION_LOADED;
                    treeNode.SelectedImageIndex = ICN_SOLUTION_LOADED;
                }

                if (data.Target.Resolutions == VisualStudio.TargetResolutions.Normal)
                {
                    sub = treeNode.Nodes.Add(data.Name, data.Name, ICN_PROJREF_GOOD, ICN_PROJREF_GOOD);
                }
                else
                {
                    treeNode.ImageIndex = ICN_SOLUTION_ERROR;
                    treeNode.SelectedImageIndex = ICN_SOLUTION_ERROR;

                    var icn = ResolveIcon(data.Target.Resolutions, ICN_PROJREF_GUID_MISSING);
                    sub = treeNode.Nodes.Add(data.Name, data.Name, icn, icn); //ICN_PREF_INVALID, ICN_PREF_INVALID);
                }

                if (sub != null)
                {
                    var vi = new VisualItem(data);
                    sub.Tag = vi;
                    data.Tag = sub;
                }
            }
        }


        public void CreateSolutionSubNodes(MultiReferenceRetrievalArgument<ProjectInclusion> args)
        {
            try
            {
                View.BeginUpdate();
                foreach (var item in args.Items)
                {
                    var tn = item.Owner.Tag as TreeNode;
                    if (tn != null)
                    {
                        CreateSolutionSubNode(tn, item);
                    }
                }
            }
            finally
            {
                View.EndUpdate();
            }
        }


        public void AddSolutionToTree(string rootPath, ReferenceRetrievalArgument<Solution> args)
        {
            var solution = args.Instance;
            var subPath = solution.FileInfo.FileName.ToRepositoryRelativePath(rootPath); // .Substring(rootPath.Length, solution.FileInfo.FileName.Length - rootPath.Length);
            var tn = View.Nodes.Add(subPath, CodeRepository.RootCharacter + subPath, ICN_SOLUTION_PENDING, ICN_SOLUTION_PENDING);

            // Double directed reference between display and business object
            tn.Tag = new VisualItem(solution);
            solution.Tag = tn;

            ReportManager.WriteLine(CodeRepository.RootCharacter + subPath);
        }



        public void AdjustMissingTargets(Solution solution)
        {
            var foundNodes = new List<TreeNode>();
            foreach (var pi in solution.IncompleteInclusions)
            {
                var node = pi.Tag as TreeNode;
                if (node != null)
                {
                    foundNodes.Add(node);
                }
            }

            var adjustSolutionAsWell = default(TreeNode);

            foreach (var tn in foundNodes)
            {
                tn.ImageIndex = ICN_PROJREF_INCOMPLETE;
                tn.SelectedImageIndex = ICN_PROJREF_INCOMPLETE;
                adjustSolutionAsWell = tn.Parent;
            }

            if (adjustSolutionAsWell != null)
            {
                if (adjustSolutionAsWell.ImageIndex != ICN_SOLUTION_ERROR)
                {
                    adjustSolutionAsWell.ImageIndex = ICN_SOLUTION_INCONCLUSIVE;
                    adjustSolutionAsWell.SelectedImageIndex = ICN_SOLUTION_INCONCLUSIVE;
                }
            }
        }


    }
}

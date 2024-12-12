using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odl.Tools.VisualStudio.IO;
using Odl.Tools.VisualStudio.ObjectLibrary;

namespace Odl.Tools.Presentation.Viewers
{
    public partial class SolutionNodeViewer : NodeViewer, IItemViewer<Solution>
    {
        const int ICN_PROJREF = 0;
        const int ICN_PROJREF_GOOD = 8;
        const int ICN_PROJREF_MISSING = 4;
        const int ICN_PROJREF_WARNING = 11;
        const int ICN_PROJREF_BLANK = 10;
        //const int ICN_PROJREF_INCOMPLETE = 7;
        const int ICN_PROJREF_INCOMPLETE = 11;


        public SolutionNodeViewer()
        {
            InitializeComponent();
        }

        //protected void AdjustHeaders(ListView source)
        //{
        //    if (source.Columns.Count > 0)
        //    {
        //        source.Columns[0].Width = source.Width - 20 - (source.Scrollable ? 20 : 0);
        //    }
        //}



        private static int ResolveIcon(VisualStudio.TargetResolutions targetResolutions, int defaultIcnIdx, bool invalid)
        {
            if (invalid)
            {
                return ICN_PROJREF_INCOMPLETE;
            }

            if (
                ((targetResolutions & VisualStudio.TargetResolutions.CannotFindOnDisk) == VisualStudio.TargetResolutions.CannotFindOnDisk)
                && ((targetResolutions & VisualStudio.TargetResolutions.CannotMatchGuid) == VisualStudio.TargetResolutions.CannotMatchGuid))
            {
                return ICN_PROJREF_MISSING;
            }
            else if ((targetResolutions & VisualStudio.TargetResolutions.CannotFindOnDisk) == VisualStudio.TargetResolutions.CannotFindOnDisk)
            {
                return ICN_PROJREF_WARNING;
            }
            else if ((targetResolutions & VisualStudio.TargetResolutions.CannotMatchGuid) == VisualStudio.TargetResolutions.CannotMatchGuid)
            {
                return ICN_PROJREF_WARNING;
            }
            if ((targetResolutions & VisualStudio.TargetResolutions.AmbiguousGuidsInStack) == VisualStudio.TargetResolutions.AmbiguousGuidsInStack)
            {
                return ICN_PROJREF_WARNING;
            }
            else
            {
                return defaultIcnIdx;
            }
        }


        void IItemViewer<Solution>.Populate(Solution solution, ViewFactory factory)
        {
            ExecPopulate(solution, factory);
        }


        void IItemViewer.Populate(ITaggedItem solution, ViewFactory factory)
        {
            ExecPopulate(solution as Solution, factory);
        }




        private void ExecPopulate(Solution solution, ViewFactory factory)
        {
            // Event sub
            solution.ReferenceTargetsProcessed += (s, args) =>
                {
                    SafeExecute(() =>
                    {
                        RePopulate(s as Solution, false);
                    });
                };


            if (solution != null)
            {
                RePopulate(solution, true);
            }
        }


        private void RePopulate(Solution solution, bool dis)
        {
            textBox1.Text = solution.FileInfo.FileName;
            bool disable = dis;

            try
            {
                lvProjects.BeginUpdate();
                lvProjects.Items.Clear();                

                foreach (var pRef in solution.ProjectInclusions)
                {
                    var invalid = false;
                    foreach (var pi in solution.IncompleteInclusions)
                    {
                        if (pi.IsMatching(pRef))
                        {
                            invalid = true;
                            break;
                        }
                    }

                    if (pRef.Target != null)
                    {
                        var t = lvProjects.Items.Add(pRef.Name, ResolveIcon(pRef.Target.Resolutions, ICN_PROJREF_GOOD, invalid));
                        t.Tag = pRef;
                        disable = false;
                    }
                    else
                    {
                        disable = true;
                    }
                }
            }
            finally
            {
                if(disable)
                {
                    lvProjects.Enabled = false;
                }
                else
                {
                    lvProjects.Enabled = true;
                }
                lvProjects.EndUpdate();
            }

            try
            {
                lvNeededReferences.BeginUpdate();
                lvNeededReferences.Items.Clear();

                if (solution.NeededInclusions != null)
                {
                    foreach (var refTarget in solution.NeededInclusions)
                    {
                        var t = lvNeededReferences.Items.Add(refTarget.ToString(), ICN_PROJREF_BLANK); //, refTarget.ToString(), 9);
                        t.Tag = refTarget;
                    }
                }
            }
            finally
            {
                if (disable)
                {
                    lvNeededReferences.Enabled = false;
                }
                else
                {
                    lvNeededReferences.Enabled = true;
                }
                lvNeededReferences.EndUpdate();
            }
        }


        private void lvNeededReferences_SizeChanged(object sender, EventArgs e)
        {
            AdjustHeaders(lvNeededReferences);
        }


        private void lvProjects_SizeChanged(object sender, EventArgs e)
        {
            AdjustHeaders(lvProjects);
        }
    }
}

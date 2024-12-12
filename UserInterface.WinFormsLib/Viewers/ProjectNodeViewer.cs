using System;
using Odl.Tools.VisualStudio.ObjectLibrary;
using Odl.Tools.VisualStudio.IO;

namespace Odl.Tools.Presentation.Viewers
{
    public partial class ProjectNodeViewer : NodeViewer, IItemViewer<Project>
    {
        private const int ICN_SOLUTION = 56;
        private const int ICN_PROJREF = 0;
        private const int ICN_PROJECT = 13;
        private const int ICN_PROJECT_INCONCLUSIVE = 52;
        private const int ICN_SOLUTION_INCONCLUSIVE = 70;
        private const int ICN_NUGETPKG_OK = 57;
        private const int ICN_NUGETPKG_SYS = 66;

        public Project Data { get; private set; }


        public ProjectNodeViewer()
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


        public void Populate(Project data, ViewFactory factory)
        {
            ExecPopulate(data, factory);
        }


        public override void Populate(ITaggedItem data, ViewFactory factory)
        {
            ExecPopulate(data as Project, factory);
        }


        public override string HelpText
        {
            get
            {
                if (Data.HasAmbigousGuid)
                {
                    return "There is more than one project in the stack that has the same GUID";
                }
                else
                {
                    return base.HelpText;
                }
            }
        }


        private void ExecPopulate(Project data, ViewFactory factory)
        {
            Data = data;

            txtProject.Text = data.FileInfo.FileName;
            txtNamespace.Text = data.RootNamespace;
            txtOutput.Text = data.AssemblyName;

            //txtExpectedName.Text = data.CompileInclusions[0].AbsolutPath;

            if (data.Root.HasLayerDefinitions)
            {
                var layer = data.Layer;
                if (layer != null)
                {
                    txtLayer.Text = layer.Path;
                }
                else
                {
                    txtLayer.Enabled = false;
                    txtExpectedName.Enabled = false;
                }
            }
            else
            {
                txtLayer.Visible = false;
                txtExpectedName.Visible = false;
                label6.Visible = false;
                label7.Visible = false;
            }

            try
            {
                lvSolutionUsages.BeginUpdate();
                lvSolutionUsages.Items.Clear();
                // var rnd = new Random();

                //if (data.ToString() == "Trio.Common.Options")
                //{
                //    int u = 9;
                //}


                foreach (var link in data.Referrers[ReferrersIndexer.ReferenceTypes.Solution | ReferrersIndexer.ReferenceTypes.Project])
                {
                    var sol = link.Owner;
                    if (sol.TypeKey == Solution.TypeKeyData)
                    {
                        var icn = ICN_SOLUTION;
                        var solution = sol as Solution;
                        if (solution != null)
                        {
                            foreach (var item in solution.ProjectInclusions)
                            {
                                if (((item.Target.Resolutions & VisualStudio.TargetResolutions.CannotMatchGuid) == VisualStudio.TargetResolutions.CannotMatchGuid)
                                    || ((item.Target.Resolutions & VisualStudio.TargetResolutions.AmbiguousGuidsInStack) == VisualStudio.TargetResolutions.AmbiguousGuidsInStack))
                                {
                                    icn = ICN_SOLUTION_INCONCLUSIVE;
                                }
                            }
                        }
                        //var val = rnd.Next(0, 9);

                        //if (val < 4)
                        //{
                        //    icn = ICN_SOLUTION_INCONCLUSIVE;
                        //}

                        lvSolutionUsages.Items.Add(sol.ToString(), icn);
                    }
                    else if ((link.TypeKey == VisualStudio.EntityTypes.CSharpProj) || (link.TypeKey == "projref"))
                    {
                        var icn = ICN_PROJECT;
                        lvSolutionUsages.Items.Add(sol.ToString(), icn);
                    }

                }
            }
            finally
            {

                lvSolutionUsages.EndUpdate();
            }


            if (data.TypeKey == VisualStudio.EntityTypes.CSharpProj)
            {
                try
                {
                    lvNeededReferences.BeginUpdate();
                    lvNeededReferences.Items.Clear();

                    foreach (var pref in data.ProjectReferences)
                    {
                        var thisLayer = data.Layer;
                        var thatLayer = pref.Target.Layer;

                        //if ((data.ToString() == "EICC.Applications.iOS") && (pref.ToString() == "UserClients.Framework.Definitions"))
                        //{
                        //    int u = 9;
                        //}

                        var icon = ICN_PROJREF;
                        if ((thisLayer != null) && (!thisLayer.IsAllowedToDependOn(thatLayer)))
                        {
                            icon = 4;
                        }

                        //var lr = ((Odl.Tools.VisualStudio.ObjectLibrary.CompleteReferenceTarget)(pref.Target)).Project.Layer;

                        //if (pref.ToString().StartsWith("EICC.Modules"))
                        //{
                        //    icon = 4;
                        //}

                        var tn = lvNeededReferences.Items.Add(pref.ToString(), icon);
                        tn.Tag = new VisualItem(pref);
                    }

                    foreach (var aref in data.AssemblyReferences)
                    {
                        var icn = ICN_NUGETPKG_OK;
                        if (string.IsNullOrEmpty(aref.Data.HintPath))
                        {
                            icn = ICN_NUGETPKG_SYS;
                        }
                        lvNeededReferences.Items.Add(aref.Name, icn);
                    }
                }
                finally
                {

                    lvNeededReferences.EndUpdate();
                }
            }
            else
            {
                lvNeededReferences.Enabled = false;
            }
        }


        private void lvNeededReferences_SizeChanged(object sender, EventArgs e)
        {
            AdjustHeaders(lvNeededReferences);
        }


        private void lvSolutionUsages_SizeChanged(object sender, EventArgs e)
        {
            AdjustHeaders(lvSolutionUsages);
        }
    }
}

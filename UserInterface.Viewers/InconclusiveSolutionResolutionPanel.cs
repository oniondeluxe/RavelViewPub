using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odl.Tools.VisualStudio.DataExchange;
using Odl.Tools.VisualStudio.ObjectLibrary;
using Odl.Tools.VisualStudio.IO;
using Odl.Tools.VisualStudio;

namespace Odl.Tools.Presentation
{
    public partial class InconclusiveSolutionResolutionPanel : ResolutionPanel, IItemViewer<ProjectInclusion>
    {
        private const int ICN_PROJREF = 1;

        public InconclusiveSolutionResolutionPanel()
        {
            InitializeComponent();
        }


        protected override void ExecuteUpdateStates()
        {
            butRepair.Enabled = lvPossibleProjects.SelectedItems.Count > 0;
        }


        public override void Populate(ITaggedItem data, ViewFactory factory)
        {
            ExecPopulate(data as ProjectInclusion, factory);
        }


        public void Populate(ProjectInclusion data, ViewFactory factory)
        {
            ExecPopulate(data, factory);
        }


        private void ExecPopulate(ProjectInclusion data, ViewFactory factory)
        {
            var whatsInSolution = data.Owner.ProjectInclusions;

            if (!factory.DeviceFactory.CreateDevice().IsWritable)
            {
                butRepair.Visible = false;
            }

            var thisProject = data.Target as CompleteReferenceTarget;
            if (thisProject != null)
            {
                var whatsNeededInThisProject = thisProject.Project.ProjectReferences;

                var thisShouldBeEmpty = new List<IProjectReferrer>();
                thisShouldBeEmpty.AddRange(whatsNeededInThisProject);
                foreach (var required in whatsNeededInThisProject)
                {
                    foreach (var solItem in whatsInSolution)
                    {
                        if (solItem.IsMatching(required))
                        {
                            thisShouldBeEmpty.Remove(required);
                            break;
                        }
                    }
                }

                try
                {
                    lvPossibleProjects.BeginUpdate();
                    lvPossibleProjects.Items.Clear();
                    foreach (var item in thisShouldBeEmpty)
                    {
                        lvPossibleProjects.Items.Add(item.ToString(), ICN_PROJREF);
                    }
                }
                finally
                {
                    lvPossibleProjects.EndUpdate();
                }
            }
        }


        private void lvPossibleProjects_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateStates();
        }


        private void butRepair_Click(object sender, EventArgs e)
        {

        }
    }
}

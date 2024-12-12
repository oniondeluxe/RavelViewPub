using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odl.Tools.VisualStudio.ObjectLibrary;
using Odl.Tools.VisualStudio.DataExchange;
using Odl.Tools.VisualStudio.IO;
using Odl.Tools.VisualStudio;

namespace Odl.Tools.Presentation
{
    public partial class MissingTargetResolutionPanel : ResolutionPanel, IItemViewer<ProjectInclusion>
    {
        ProjectInclusion _data;

        public MissingTargetResolutionPanel()
        {
            InitializeComponent();
        }


        private bool Repair(Project proj)
        {
            _data.RepairWithProject(proj);
            return true;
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
            _data = data;
            data.ExchangeData(this);

            txtHintPath.Text = (data.Target as InvalidReferenceTarget).Path;

            lvPossibleProjects.BeginUpdate();
            lvPossibleProjects.Items.Clear();
            try
            {
                foreach (var item in data.Root.AllProjects)
                {
                    var tn = lvPossibleProjects.Items.Add(CodeRepository.RootCharacter + item.FileInfo.FileName.ToRepositoryRelativePath(data.Root.RootLocation.ToString()), 0);
                    tn.Tag = item;
                }
            }
            finally
            {
                lvPossibleProjects.EndUpdate();
            }
        }


        private void lvPossibleProjects_DoubleClick(object sender, EventArgs e)
        {
            if (lvPossibleProjects.SelectedItems.Count == 1)
            {
                var si = lvPossibleProjects.SelectedItems[0];
                var proj = si.Tag as Project;
                if (proj != null)
                {
                    if (Repair(proj) == true)
                    {

                    }
                }
            }
        }


        private void lvPossibleProjects_MouseDoubleClick(object sender, MouseEventArgs e)
        {

        }


        private void lvPossibleProjects_Resize(object sender, EventArgs e)
        {
            AdjustHeaders(lvPossibleProjects);
        }
    }
}

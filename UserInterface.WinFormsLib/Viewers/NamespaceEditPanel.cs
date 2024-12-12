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

namespace Odl.Tools.Presentation.Viewers
{
    public partial class NamespaceEditPanel : NodeViewer, IItemViewer<NamespaceReferences>
    {
        private const int ICN_PROJREF = 1;

        public NamespaceEditPanel()
        {
            InitializeComponent();
        }



        private void RepairNamespaces(IEnumerable<Project> selProjs, string newNamespace)
        {
            SolutionBuilder.RepairNamespaces(selProjs, newNamespace);
        }


        protected override void ExecuteUpdateStates()
        {
            butRepair.Enabled = lvPossibleProjects.SelectedItems.Count > 0;
        }


        private void lvPossibleProjects_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateStates();
        }


        public void Populate(NamespaceReferences data, ViewFactory factory)
        {
            ExecPopulate(data, factory);
        }


        public override void Populate(ITaggedItem data, ViewFactory factory)
        {
            ExecPopulate(data as NamespaceReferences, factory);
        }


        private void ExecPopulate(NamespaceReferences data, ViewFactory factory)
        {
            txtNamespace.Text = data.NamespaceName;

            if(!factory.DeviceFactory.CreateDevice().IsWritable)
            {
                butRepair.Visible = false;
            }

            try
            {
                lvPossibleProjects.BeginUpdate();
                lvPossibleProjects.Items.Clear();

                foreach (var proj in data.ReferredProjects)
                {
                    var tn = lvPossibleProjects.Items.Add(proj.ToString(), 0);
                    tn.Tag = proj;
                }
            }
            finally
            {

                lvPossibleProjects.EndUpdate();
            }

        }


        private void butRepair_Click(object sender, EventArgs e)
        {
            Execute(() =>
                {
                    var selProjs = new List<Project>();
                    var removeThese = new List<ListViewItem>();
                    foreach (ListViewItem elt in lvPossibleProjects.SelectedItems)
                    {
                        selProjs.Add(elt.Tag as Project);
                        removeThese.Add(elt);
                    }

                    RepairNamespaces(selProjs, txtNamespace.Text.Trim());

                    try
                    {
                        lvPossibleProjects.BeginUpdate();
                        foreach (var item in removeThese)
                        {
                            lvPossibleProjects.Items.Remove(item);
                        }
                    }
                    finally
                    {
                        lvPossibleProjects.EndUpdate();
                    }
                });
        }
    }
}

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
using Odl.Tools.VisualStudio.IO;

namespace Odl.Tools.Presentation.Viewers
{
    public partial class LayerViewer : NodeViewer, IItemViewer<LayerDefinition>
    {
        const int ICN_LAYER = 2;
        const int ICN_PROJECT = 4;

        public LayerViewer()
        {
            InitializeComponent();
        }


        public void Populate(LayerDefinition data, ViewFactory factory)
        {
            ExecPopulate(data, factory);
        }


        public override void Populate(ITaggedItem data, ViewFactory factory)
        {
            ExecPopulate(data as LayerDefinition, factory);
        }



        private void ExecPopulate(LayerDefinition data, ViewFactory factory)
        {
            txtLayer.Text = data.Path;
            if (data.Parent != null)
            {
                txtParentLayer.Text = data.Parent.Name;
            }
            else
            {
                txtParentLayer.Enabled = false;
            }

            try
            {
                lvDependTargets.BeginUpdate();
                lvDependTargets.Items.Clear();

                foreach (var pref in data.EffectiveDependencyTargets)
                {
                    var icon = ICN_LAYER;
                    var tn = lvDependTargets.Items.Add(pref.Path, icon);
                    tn.Tag = new VisualItem(pref as LayerDefinition);
                }
            }
            finally
            {

                lvDependTargets.EndUpdate();
            }


            try
            {
                lvMembers.BeginUpdate();
                lvMembers.Items.Clear();

                var membersSortedList = from elt in data.AllMembers orderby elt.ToString() select elt;

                foreach (var proj in membersSortedList)
                {
                    var icon = ICN_PROJECT;
                    var tn = lvMembers.Items.Add(proj.ToString(), icon);
                    tn.Tag = new VisualItem(proj);
                }
            }
            finally
            {

                lvMembers.EndUpdate();
            }
        }


        private void lvDependTargets_SizeChanged(object sender, EventArgs e)
        {
            AdjustHeaders(lvDependTargets);
        }

        private void lvNeededReferences_SizeChanged(object sender, EventArgs e)
        {
            AdjustHeaders(lvMembers);
        }
    }
}

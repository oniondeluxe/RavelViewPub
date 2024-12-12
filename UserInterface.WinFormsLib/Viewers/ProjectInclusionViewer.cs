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
    public partial class ProjectInclusionViewer : NodeViewer, IItemViewer<ProjectInclusion>
    {
        public ProjectInclusionViewer()
        {
            InitializeComponent();
        }



        void IItemViewer<ProjectInclusion>.Populate(ProjectInclusion data, ViewFactory factory)
        {
            ExecPopulate(data, factory);
        }


        void IItemViewer.Populate(ITaggedItem data, ViewFactory factory)
        {
            ExecPopulate(data as ProjectInclusion, factory);
        }


        private IItemViewer _innerViewer;

        public override IItemViewer InnerViewer
        {
            get
            {
                return _innerViewer;
            }
        }


        private void ExecPopulate(ProjectInclusion data, ViewFactory factory)
        {
            txtName.Text = data.Target.Resolutions.ToString();
            var resolutions = data.Target.Resolutions;
            if(data.IsInconclusive)
            {
                txtName.Text = "Inconclusive";
                resolutions = VisualStudio.TargetResolutions.InconclusiveContent;
            }

            // Create sub panels
            var view = factory.CreateViewer(resolutions);
            if (view != null)
            {
                _innerViewer = view;
                view.Control.Dock = DockStyle.Fill;
                pluginControlPlaceholder.Controls.Add(view.Control);
                view.Populate(data, factory);
            }
        }
    }
}

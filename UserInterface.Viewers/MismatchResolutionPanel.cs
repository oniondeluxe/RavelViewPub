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
using Odl.Tools.VisualStudio.DataExchange;

namespace Odl.Tools.Presentation
{
    public partial class MismatchResolutionPanel : ResolutionPanel, IItemViewer<ProjectInclusion>
    {
        public MismatchResolutionPanel()
        {
            InitializeComponent();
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
            data.ExchangeData(this);         
        }


        public override void SetKnownHintPath(string path)
        {
            txtSolPath.Text = path;
        }


        public override void SetKnownProjectGuid(Guid uuid)
        {
            txtSolGuid.Text = uuid.ToString().ToUpper();
        }


        public override void SetAssumedHintPath(string path)
        {
            txtAssumedPath.Text = path;
        }


        public override void SetAssumedProjectGuid(Guid uuid)
        {
            txtAssumedGuid.Text = uuid.ToString().ToUpper();
        }
    }
}

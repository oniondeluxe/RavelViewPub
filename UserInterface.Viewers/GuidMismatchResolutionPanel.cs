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
    public partial class GuidMismatchResolutionPanelOld : ResolutionPanel, IItemViewer<ProjectInclusion>
    {
        public GuidMismatchResolutionPanelOld()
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


        public override void SetKnownProjectGuid(Guid assumedGuid)
        {
            textBox1.Text = assumedGuid.ToString().ToUpper();
        }
                
        
        private void ExecPopulate(ProjectInclusion data, ViewFactory factory)
        {
            data.ExchangeData(this);          
        }
    }
}

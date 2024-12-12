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
//using Odl.Tools.VisualStudio.IO;
using Odl.Tools.VisualStudio;
using Odl.Tools.VisualStudio.IO;

namespace Odl.Tools.Presentation
{
    public partial class AmbigousGuidsResolutionPanel : ResolutionPanel, IItemViewer<ProjectInclusion>
    {
        public AmbigousGuidsResolutionPanel()
        {
            InitializeComponent();
        }


        public override string HelpText
        {
            get
            {
                return this.label2.Text + "\n" + this.label3.Text;
            }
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
            this.label2.Visible = false;
            this.label3.Visible = false;

            data.ExchangeData(this);

            var targ = data.Target as IncompleteReferenceTargetWithMultiGuid;
            if (targ != null)
            {
                lvPossibleProjects.BeginUpdate();
                lvPossibleProjects.Items.Clear();
                try
                {
                    foreach (var item in targ.PossibleProjects)
                    {
                        lvPossibleProjects.Items.Add(CodeRepository.RootCharacter + item.Target.FileInfo.FileName.ToRepositoryRelativePath(data.Root.RootLocation.ToString()), 1);                        
                    }
                }
                finally
                {
                    lvPossibleProjects.EndUpdate();
                }
            }
        }
    }
}

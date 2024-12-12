using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.Presentation
{
  
    public class PathMismatchResolutionPanel : MismatchResolutionPanel
    {     
        public override void SetAssumedProjectGuid(Guid uuid)
        {
            txtAssumedPath.Text = uuid.ToString().ToUpper();
            label5.Text = "Assumed GUID:";
            label6.Visible = false;
            txtAssumedGuid.Visible = false;
        }


        protected override void SetHelpTexts()
        {
            label2.Text = "Solution contains reference to project with a GUID that cannot be found anywhere";
            label3.Text = "Path is used to resolve dependency. Must fix GUID in solution";
            txtSolGuid.ForeColor = System.Drawing.Color.Red;
            this.label2.Visible = false;
            this.label3.Visible = false;
        }

        public override string HelpText
        {
            get
            {
                return this.label2.Text + System.Environment.NewLine + this.label3.Text;
            }
        }
    }


    public class GuidMismatchResolutionPanel : MismatchResolutionPanel
    {     
        protected override void SetHelpTexts()
        {
            this.label2.Text = "Solution contains reference to project where the HintPath is pointing nowhere";
            this.label3.Text = "A project with a matching GUID is assumed to be the right one. Should fix the proper path";
            txtSolPath.ForeColor = System.Drawing.Color.Red;

            this.label2.Visible = false;
            this.label3.Visible = false;
            label6.Visible = false;
            txtAssumedGuid.Visible = false;
        }


        public override string HelpText
        {
            get
            {
                return this.label2.Text + "\n" + this.label3.Text;
            }
        }
    }


}

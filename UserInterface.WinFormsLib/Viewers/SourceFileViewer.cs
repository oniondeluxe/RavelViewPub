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
    public partial class SourceFileViewer : NodeViewer, IItemViewer<ReferenceUsageRecord>
    {
        private const int ICN_USED_PROJECT = 13;

        public SourceFileViewer()
        {
            InitializeComponent();

            lvProjects.SizeChanged += (s, e) =>
                {
                    AdjustHeaders(lvProjects);
                };

            lvNeededReferences.SizeChanged += (s, e) =>
            {
                AdjustHeaders(lvNeededReferences);
            };
        }


        void IItemViewer<ReferenceUsageRecord>.Populate(ReferenceUsageRecord solution, ViewFactory factory)
        {
            ExecPopulate(solution, factory);
        }


        void IItemViewer.Populate(ITaggedItem solution, ViewFactory factory)
        {
            ExecPopulate(solution as ReferenceUsageRecord, factory);
        }




        private void ExecPopulate(ReferenceUsageRecord srcInclusion, ViewFactory factory)
        {
            textBox1.Text = srcInclusion.Identity;


            try
            {
                lvProjects.BeginUpdate();
                lvProjects.Items.Clear();

                foreach (var pRef in srcInclusion.Referrers)
                {
                    var t = lvProjects.Items.Add(pRef.Owner.ToString(), pRef.Owner.ToString(), ICN_USED_PROJECT);
                    t.Tag = pRef;
                }
            }
            finally
            {
                lvProjects.EndUpdate();
            }
        }
    }
}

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
    public partial class HistoryElementViewer : NodeViewer, IItemViewer<HistoryFact>
    {
        public HistoryElementViewer()
        {
            InitializeComponent();
        }


        public void Populate(HistoryFact data, ViewFactory factory)
        {
            ExecPopulate(data, factory);
        }


        public override void Populate(ITaggedItem data, ViewFactory factory)
        {
            ExecPopulate(data as HistoryFact, factory);
        }


        private void ExecPopulate(HistoryFact data, ViewFactory factory)
        {
            if ((data.FileInfo == null) || (data.FileInfo.Elements == null))
            {
                return;
            }

            try
            {
                lbFiles.BeginUpdate();
                foreach (var item in data.FileInfo.Elements)
                {
                    lbFiles.Items.Add(CodeRepository.RootCharacter + item);
                }
                if(data.FileInfo.NumExternalItems > 0)
                {
                    lbFiles.Items.Add("<Additional " + data.FileInfo.NumExternalItems.ToString() + " items>");
                }
            }
            finally
            {

                lbFiles.EndUpdate();
            }
        }
    }
}

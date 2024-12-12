using Odl.Tools.VisualStudio.IO;
using Odl.Tools.VisualStudio.DataExchange;
using Odl.Tools.VisualStudio.ObjectLibrary.Parsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Odl.Tools.Presentation
{
    public class ResolutionPanel : UserControl, IItemViewer, IDataExchangeTarget
    {
        private bool _isUpdating;

        public event Func<IRepositoryBuilder> RequestBuilder;


        protected IRepositoryBuilder SolutionBuilder
        {
            get
            {
                if (RequestBuilder != null)
                {
                    return RequestBuilder();
                }

                return null;
            }
        }


        public ResolutionPanel()
        {
            _isUpdating = false;
            this.Load += (s, args) =>
                {
                    SetHelpTexts();
                    UpdateStates();
                };
        }


        Control IItemViewer.Control
        {
            get
            {
                return this;
            }
        }


        protected void UpdateStates()
        {
            try
            {
                if (!_isUpdating)
                {
                    _isUpdating = true;
                    ExecuteUpdateStates();
                }
            }
            finally
            {
                _isUpdating = false;
            }
        }


        protected virtual void SetHelpTexts()
        {

        }



        protected virtual void ExecuteUpdateStates()
        {

        }


        public virtual void Populate(ITaggedItem data, ViewFactory factory)
        {
            //data.ExchangeData(this);
        }


        protected void AdjustHeaders(ListView source)
        {
            if (source.Columns.Count > 0)
            {
                source.Columns[0].Width = source.Width - 20 - (source.Scrollable ? 20 : 0);
            }
        }


        public virtual void SetKnownHintPath(string path)
        {

        }


        public virtual void SetKnownProjectGuid(Guid uuid)
        {

        }


        public virtual void SetAssumedHintPath(string path)
        {

        }


        public virtual void SetAssumedProjectGuid(Guid uuid)
        {

        }


        public virtual string HelpText
        {
            get
            {
                return this.ToString();
            }
        }


        public virtual IItemViewer InnerViewer
        {
            get
            {
                return null;
            }
        }
    }
}

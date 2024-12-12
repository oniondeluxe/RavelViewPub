using Odl.Tools.VisualStudio.IO;
using Odl.Tools.VisualStudio.ObjectLibrary.Parsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Odl.Tools.Presentation
{
    public class NodeViewer : UserControl, IItemViewer
    {
        private bool _isUpdating;
        protected static object _lock = new object();

        public event Func<IRepositoryBuilder> RequestBuilder;


        protected void AdjustHeaders(ListView source)
        {
            if (source.Columns.Count > 0)
            {
                source.Columns[0].Width = source.Width - 20 - (source.Scrollable ? 20 : 0);
            }
        }


        protected void SafeExecute(Action func)
        {
            lock (_lock)
            {
                // if (_isRunning)
                {
                    this.BeginInvoke(new Action(() =>
                    {
                        func();
                    }));
                }
            }
        }
        

        protected void Execute(Action execFunc)
        {
            var cur = Cursor.Current;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                execFunc();
                UpdateStates();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Execution error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = cur;
            }
        }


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


        public NodeViewer()
        {
            _isUpdating = false;
            this.Load += (s, args) =>
                {
                    UpdateStates();
                };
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



        Control IItemViewer.Control
        {
            get
            {
                return this;
            }
        }




        protected virtual void ExecuteUpdateStates()
        {

        }



        public virtual void Populate(ITaggedItem data, ViewFactory factory)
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

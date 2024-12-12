using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.Presentation.Controllers
{
    class TreeControllers
    {
        List<TreeController> _controllers;

        static TreeControllers _instance;

        public static TreeControllers Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new TreeControllers();
                }

                return _instance;
            }
        }

        public System.Windows.Forms.Label HelpTextLabel { get; set; }


        private TreeControllers()
        {
            _controllers = new List<TreeController>();
        }


        public void Add(TreeController tc)
        {
            _controllers.Add(tc);
        }


        public void BeginLoading()
        {
            foreach (var tc in _controllers)
            {
                tc.BeginBuild();
            }
        }


        public void EndLoading()
        {
            foreach (var tc in _controllers)
            {
                tc.EndBuild();
            }
        }
    }
}

using Odl.Tools.VisualStudio.Diagnostics;
using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Odl.Tools.Presentation
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            AppStarter.Run(args, (options, ld, useSvn) =>
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                var v = new MainForm(options[0], ld);
                //            v.ViewFactory.Register(Odl.Tools.VisualStudio.TargetResolutions.CannotFindOnDisk, typeof(GuidMismatchResolutionPanel));
                v.ViewFactory.Register(Odl.Tools.VisualStudio.TargetResolutions.CannotFindOnDisk, typeof(GuidMismatchResolutionPanel));
                v.ViewFactory.Register(Odl.Tools.VisualStudio.TargetResolutions.CannotMatchGuid, typeof(PathMismatchResolutionPanel));
                v.ViewFactory.Register(Odl.Tools.VisualStudio.TargetResolutions.AmbiguousGuidsInStack, typeof(AmbigousGuidsResolutionPanel));
                v.ViewFactory.Register(Odl.Tools.VisualStudio.TargetResolutions.InconclusiveContent, typeof(InconclusiveSolutionResolutionPanel));
                v.ViewFactory.Register(Odl.Tools.VisualStudio.TargetResolutions.CannotMatchGuid | VisualStudio.TargetResolutions.CannotFindOnDisk, typeof(MissingTargetResolutionPanel));

                Application.Run(v);
            }, (s) =>
            {
                MessageBox.Show(s);
            }, () =>
            {
            },
            false);
        }
    }
}

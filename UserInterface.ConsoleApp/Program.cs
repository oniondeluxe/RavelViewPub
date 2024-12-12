using Odl.Tools.Presentation;
using Odl.Tools.VisualStudio.Diagnostics;
using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserInterface.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            AppStarter.Run(args, (parameters, ld, options) =>
            {
                // Console.WriteLine("Starting");

                var trx = -1;
                if (options.UseSvn)
                {
                    if (!string.IsNullOrEmpty(parameters[AppStarter.OPT_TRX]))
                    {
                        if (!Int32.TryParse(parameters[AppStarter.OPT_TRX], out trx))
                        {
                            Console.WriteLine("Not a valid transaction ID");
                            return;
                        }
                    }
                }

                IReportManager output = new ReportManager();
                output.UseFullPaths = options.FullPaths;
                var log = new StdOutLogDevice();
                var uri = DeviceFactoryManager.Instance.Factory.CreateUri(parameters[AppStarter.OPT_SVN]);
                var engine = new RepositoryAnalyzer(uri, log, parameters[AppStarter.OPT_XML]);
                engine.AnalyzeRepository(output, trx, ParseReports(parameters[AppStarter.OPT_REPS]), options);
            }, (s) =>
            {
                Console.WriteLine(s);
                Console.WriteLine(UsageString);
            }, () =>
            {
                Console.WriteLine(HelpString);
            },
            true);
        }


        private static string[] ParseReports(string input)
        {
            var parts = input.Split(":".ToCharArray());
            return parts;
        }


        private static string UsageString
        {
            get
            {
                var an = System.IO.Path.GetFileNameWithoutExtension(System.Reflection.Assembly.GetEntryAssembly().CodeBase);

                return "Use:" + System.Environment.NewLine + an + " /? for options";
            }
        }


        private static string HelpString
        {
            get
            {
                var an = System.IO.Path.GetFileNameWithoutExtension(System.Reflection.Assembly.GetEntryAssembly().CodeBase);

                return System.Environment.NewLine + an + " [/svn] <path> [/t <svn rev>] [/f] [/r <reports>] [/ldef <layer file>]";
            }
        }
    }
}

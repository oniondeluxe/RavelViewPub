using Odl.Tools.VisualStudio;
using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.Presentation
{
    public static class AppStarter
    {
        public const int OPT_UPW = 6;
        public const int OPT_UID = 5;
        public const int OPT_REPS = 4;
        public const int OPT_TRX = 3;
        public const int OPT_SVN = 2;
        public const int OPT_LOG = 1;
        public const int OPT_XML = 0;

        public static void Run(string[] args, Action<string[], ILogDevice, AppStartOptions> runFunc, Action<string> OutFunc, Action HelpFunc, bool useBatchMode)
        {
            const int NO_ARG = -1;

            bool useFullPaths = false;
            var useSvn = false;
            var argIdx = NO_ARG;
            var options = new string[] { string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty };
            var reqOptions = new bool[] { false, false, false, false, false, false, false };
            if (args != null)
            {
                bool canTakeSvnArgs = false;
                bool requiresOpts = false;
                for (int i = 0; i < args.ToList().Count; i++)
                {
                    if (args[i].Equals("/?", StringComparison.InvariantCultureIgnoreCase))
                    {
                        HelpFunc();
                        return;
                    }
                    else if (args[i].Equals("/svn", StringComparison.InvariantCultureIgnoreCase))
                    {
                        argIdx = NO_ARG;
                        canTakeSvnArgs = true;
                        useSvn = true;
                    }
                    else if (args[i].Equals("/ldef", StringComparison.InvariantCultureIgnoreCase))
                    {
                        requiresOpts = true;
                        reqOptions[OPT_XML] = true;
                        argIdx = OPT_XML;
                    }
                    else if (args[i].Equals("/uid", StringComparison.InvariantCultureIgnoreCase))
                    {
                        requiresOpts = true;
                        reqOptions[OPT_UID] = true;
                        argIdx = OPT_UID;
                    }
                    else if (args[i].Equals("/upw", StringComparison.InvariantCultureIgnoreCase))
                    {
                        requiresOpts = true;
                        reqOptions[OPT_UPW] = true;
                        argIdx = OPT_UPW;
                    }
                    else if (args[i].Equals("/log", StringComparison.InvariantCultureIgnoreCase))
                    {
                        requiresOpts = true;
                        reqOptions[OPT_LOG] = true;
                        argIdx = OPT_LOG;
                    }
                    else if (args[i].Equals("/t", StringComparison.InvariantCultureIgnoreCase))
                    {
                        requiresOpts = true;
                        reqOptions[OPT_TRX] = true;
                        argIdx = OPT_TRX;
                    }
                    else if (args[i].Equals("/r", StringComparison.InvariantCultureIgnoreCase))
                    {
                        requiresOpts = true;
                        reqOptions[OPT_REPS] = true;
                        argIdx = OPT_REPS;
                    }
                    else if (args[i].Equals("/f", StringComparison.InvariantCultureIgnoreCase))
                    {
                        requiresOpts = false;
                        useFullPaths = true;
                        argIdx = NO_ARG;
                    }
                    else if (args[i].StartsWith("/", StringComparison.InvariantCultureIgnoreCase))
                    {
                        OutFunc("Unknown option " + args[i]);
                        return;
                    }
                    else if (canTakeSvnArgs)
                    {
                        if (string.IsNullOrEmpty(options[OPT_SVN]))
                        {
                            options[OPT_SVN] = args[i];
                        }
                        requiresOpts = false;
                        canTakeSvnArgs = false;
                    }
                    else if (requiresOpts)
                    {
                        if (argIdx != NO_ARG)
                        {
                            options[argIdx] = args[i];
                        }
                        requiresOpts = false;
                        argIdx = NO_ARG;
                    }
                    else
                    {
                        if ((argIdx == NO_ARG) && string.IsNullOrEmpty(options[OPT_SVN]))
                        {
                            options[OPT_SVN] = args[i];
                        }
                    }
                }
                if (requiresOpts && string.IsNullOrEmpty(options[OPT_XML]) && reqOptions[OPT_XML])
                {
                    OutFunc("Must specify layer definition file if /ldef is used");
                    return;
                }
                if (requiresOpts && string.IsNullOrEmpty(options[OPT_LOG]) && reqOptions[OPT_LOG])
                {
                    OutFunc("Must specify log file if /log is used");
                    return;
                }
                if (requiresOpts && string.IsNullOrEmpty(options[OPT_TRX]) && reqOptions[OPT_TRX])
                {
                    OutFunc("Must specify svn transaction ID if /t is used");
                    return;
                }
                if (requiresOpts && string.IsNullOrEmpty(options[OPT_REPS]) && reqOptions[OPT_REPS])
                {
                    OutFunc("Must specify which reports if /r is used");
                    return;
                }
                if (useBatchMode && string.IsNullOrEmpty(options[OPT_SVN])) // && reqOptions[OPT_SVN])
                {
                    OutFunc("Must specify path for repository root");
                    return;
                }
            }
            //OutFunc("Starting");

            //if ((args != null) && (args.ToList().Count > 0))
            //{
            //    useSvn = args[0].Equals("/svn", StringComparison.InvariantCultureIgnoreCase);
            //}

            // --- Providers
            OutFileLogDevice ld = null;
            if (!string.IsNullOrEmpty(options[OPT_LOG]))
            {
                ld = new OutFileLogDevice(options[OPT_LOG]);
            }
            if (useSvn)
            {
                DeviceFactoryManager.Instance.RegisterFactory(new SvnDeviceFactory(ld));
            }
            else
            {
                DeviceFactoryManager.Instance.RegisterFactory(new FileSystemDeviceFactory());
            }

            runFunc(options, ld, new AppStartOptions
            {
                UseSvn = useSvn,
                Verbose = false,
                FullPaths = useFullPaths,
                UserName = options[OPT_UID],
                UserPassword = options[OPT_UPW]
            });

            if (ld != null)
            {
                ld.Close();
            }
        }

    }
}

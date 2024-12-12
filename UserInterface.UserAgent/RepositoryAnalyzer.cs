using Odl.Tools.VisualStudio;
using Odl.Tools.VisualStudio.Diagnostics;
using Odl.Tools.VisualStudio.IO;
using Odl.Tools.VisualStudio.ObjectLibrary;
using Odl.Tools.VisualStudio.ObjectLibrary.Reporting;
using Odl.Tools.VisualStudio.Parsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.Presentation
{
    public class RepositoryAnalyzer
    {
        const string LAYERDEF_FILE = "Layers.xml";

        private IUri _svnUri;
        private IIoDeviceFactory _deviceFactory;
        private ILogDevice _logDevice;

        private AppStartOptions _options;

        public RepositoryAnalyzer(IUri svnUri, ILogDevice logDevice, string layerDefs)
        {
            _svnUri = svnUri;
            _logDevice = logDevice;
            _layerDefFile = layerDefs;
            _deviceFactory = DeviceFactoryManager.Instance.Factory;
            _deviceFactory.RequestCredentials += (s, args) =>
            {
                // Provide what was input
                args.UserName = _options.UserName;
                args.Password = _options.UserPassword;
            };
        }

        private string _layerDefFile;
        public string LayerDefFile
        {
            get
            {
                if (string.IsNullOrEmpty(_layerDefFile))
                {
                    return LAYERDEF_FILE;
                }
                else
                {
                    return _layerDefFile;
                }
            }
            private set
            {
                _layerDefFile = value;
            }
        }


        public void AnalyzeRepository(IReportManager output, int transactionID, string[] reports, AppStartOptions options)
        {
            _options = options;

            var builder = new SolutionBuilder(_deviceFactory, output);

            var channel = new ConsoleChannel(_logDevice, options.Verbose);
            output.RegisterChannel("STDOUT", channel);
            //var channel = new DeferredChannel();
            //channel.RegisterRecipe(GuidConflictRecipe.Key, new GuidConflictRecipe());
            //channel.RegisterRecipe(GuidNullRecipe.Key, new GuidNullRecipe());
            //channel.RegisterRecipe(NameConflictRecipe.Key, new NameConflictRecipe());
            //channel.RegisterRecipe(NamePartsConflictRecipe.Key, new NamePartsConflictRecipe());
            //channel.RegisterRecipe(OrphanedProjectRecipe.Key, new OrphanedProjectRecipe());
            //output.RegisterChannel("REPS", channel);

            var repository = new CodeRepository(_svnUri, _deviceFactory.CreateSyntax());
            builder.LoadProjectTypes(string.Empty, repository);
            builder.LoadLayerDefinitions(LayerDefFile, repository);

            try
            {
                if (reports == null)
                {
                    reports = new string[] { };
                }
                builder.SolutionRetrivalError += (s, a) =>
                {
                    channel.WriteLine(a.Message);
                };

                builder.BuildStack(repository, false, reports, transactionID);
            }
            catch
            {
                throw;
            }
            finally
            {
            }
        }
    }
}

using Odl.Applications.Clients.Configuration;
using Odl.Tools.Presentation.Controllers;
using Odl.Tools.VisualStudio;
using Odl.Tools.VisualStudio.Diagnostics;
using Odl.Tools.VisualStudio.IO;
using Odl.Tools.VisualStudio.ObjectLibrary;
using Odl.Tools.VisualStudio.ObjectLibrary.Parsing;
using Odl.Tools.VisualStudio.ObjectLibrary.Reporting;
using Odl.Tools.VisualStudio.Parsing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Odl.Tools.Presentation
{
    public partial class MainForm : Form
    {
        const string LAYERDEF_FILE = "Layers.xml";

        const int ICN_SOLUTION_PENDING = 43;
        const int ICN_SOLUTION_LOADED = 45;
        const int ICN_SOLUTION_ERROR = 47;
        const int ICN_SOLUTION_INCONCLUSIVE = 56;
        const int ICN_PROJREF_GOOD = 84;                //document.ico
        const int ICN_PROJREF_GUID_MISSING = 87;        //document_warning
        const int ICN_PROJREF_PATH_MISSING = 87;        //document.error
        const int ICN_PROJREF_MULTIPLE_GUIDS = 87;      //documentrefresh
        const int ICN_PROJREF_MISSING = 80;      //documentrefresh
        const int ICN_PROJREF_INCOMPLETE = 87;      //documentrefresh

        const int ICN_PROJECT_UNKNOWN_STATUS = 0;
        const int ICN_PROJECT_OK = 23;
        const int ICN_PROJECT_LAYER_VIOLATION = 39;
        const int ICN_PROJECT_ORPHAN = 10;
        const int ICN_PROJECT_CORRUPT = 12;
        const int ICN_EXTERNALS = 116;

        const int ICN_SRC_GROUP = 112;
        const int ICN_SRC_ITEM = 22;
        const int ICN_SRC_ITEM_EXTERNAL = 24;

        const int ICN_NAMESPACE = 91;
        const int ICN_LAYER = 90;

        const int ICN_CPLUSPLUS = 109;
        const int ICN_CSHARP = 110;

        const int ICN_LOGITEM = 2;

        const int ICN2_PROJECT_ORPHAN = 4;
        const int ICN2_NULL_GUID = 3;
        const int ICN2_COLLISION = 1;
        const int ICN2_EXTERNALS = 2;

        //private bool _isShuttingDown;
        private bool _isUpdatingStates;
        private ControlSettings _settings;
        private SolutionBuilder _builder;
        private ViewFactory _viewFactory;
        private IIoDeviceFactory _deviceFactory;

        SolutionTreeController _solutionTC;
        ProjectTreeController _projectTC;
        NamespaceTreeController _namespaceTC;
        ReportsListController _reportsTC;
        LayersTreeController _layerTC;
        HistoryListController _historyTC;
        TextBox _activeUriSource;

        ILogDevice _logDevice;

        public ViewFactory ViewFactory
        {
            get
            {
                return _viewFactory;
            }
        }


        public MainForm(string layersDefFile, ILogDevice logDevice)
        {
            _logDevice = logDevice;
            LayerDefFile = layersDefFile;
            InitializeComponent();
            _settings = new ControlSettings("DependencyMgmt");

            _deviceFactory = DeviceFactoryManager.Instance.Factory;
            //_deviceFactory.RequestCredentials += (s, args) =>
            //    {
            //        // Bring up authentication screen
            //        args.UserName = "Jenkins";
            //        args.Password = "Jenkins";
            //    };


            _viewFactory = new ViewFactory(_deviceFactory, () =>
            {
                return _builder;
            });
        }


        public MainForm()
            : this(string.Empty, null)
        {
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


        private Label HelpTextLabel
        {
            get
            {
                return helpTextLabel;
            }
        }


        private void UpdateStates()
        {
            try
            {
                if (!_isUpdatingStates)
                {
                    _isUpdatingStates = true;
                    ExecuteUpdateStates();
                }
            }
            finally
            {
                _isUpdatingStates = false;
            }
        }


        private void Execute(Action execFunc)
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
                MessageBox.Show(ex.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = cur;
            }
        }


        protected virtual void ExecuteUpdateStates()
        {
            var hasInput = !string.IsNullOrWhiteSpace(_activeUriSource.Text);
            //var isRunning = ((_builder != null) && (_builder.IsRunning)) || (_builder == null);

            butLoad.Enabled = hasInput && (!_builder.IsRunning);
            filterModeToolStripMenuItem.Enabled = _builder != null;
        }


        // --------------------------------------------------------------------
        // WinForms Event handlers

        private void MainForm_Load(object sender, EventArgs e)
        {
            //var assy = System.Reflection.Assembly.GetExecutingAssembly();
            //var test = assy.GetName();
            HelpTextLabel.Text = string.Empty;
            this.lblVersion.Text = System.Reflection.Assembly.GetEntryAssembly().GetName().Version.ToString();
            this.Text = "RavelView - " + this.Text;

            IReportManager output = new ReportManager();
            _builder = new SolutionBuilder(_deviceFactory, output);

            // Probe if we can run with layers
            var canUseLayers = _builder.LoadLayerDefinitions(LayerDefFile, null);
            var canUseChangeTracking = false;
            if (!canUseLayers)
            {
                MessageBox.Show("Could not load layer definition XML file. Layer handling will not be available", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tabControl1.TabPages.Remove(tabPage3);
            }

            // Provider mgmt
            if (DeviceFactoryManager.Instance.Factory.Provider == "svn")
            {
                txtSvnPath.Location = txtPath.Location;
                txtPath.Visible = false;
                button1.Visible = false;
                _activeUriSource = txtSvnPath;
                canUseChangeTracking = true;
            }
            else
            {
                // No change tracking of running locally
                tabControl1.TabPages.Remove(tabPage5);
                txtSvnPath.Visible = false;
                _activeUriSource = txtPath;
            }

            // Viewers
            _viewFactory.Register(typeof(Solution), typeof(Odl.Tools.Presentation.Viewers.SolutionNodeViewer));
            _viewFactory.Register(typeof(ProjectInclusion), typeof(Odl.Tools.Presentation.Viewers.ProjectInclusionViewer));
            _viewFactory.Register(typeof(Project), typeof(Odl.Tools.Presentation.Viewers.ProjectNodeViewer));
            _viewFactory.Register(typeof(LayerDefinition), typeof(Odl.Tools.Presentation.Viewers.LayerViewer));
            _viewFactory.Register(typeof(NamespaceReferences), typeof(Odl.Tools.Presentation.Viewers.NamespaceEditPanel));
            _viewFactory.Register(typeof(ReferenceUsageRecord), typeof(Odl.Tools.Presentation.Viewers.SourceFileViewer));
            _viewFactory.Register(typeof(HistoryFact), typeof(Odl.Tools.Presentation.Viewers.HistoryElementViewer));

            // Reports
            _viewFactory.Register(typeof(Odl.Tools.VisualStudio.ObjectLibrary.Reporting.GuidConflictRecipe), typeof(Odl.Tools.Presentation.Viewers.ReportViewer));
            _viewFactory.Register(typeof(Odl.Tools.VisualStudio.ObjectLibrary.Reporting.GuidNullRecipe), typeof(Odl.Tools.Presentation.Viewers.ReportViewer));
            _viewFactory.Register(typeof(Odl.Tools.VisualStudio.ObjectLibrary.Reporting.NameConflictRecipe), typeof(Odl.Tools.Presentation.Viewers.ReportViewer));
            _viewFactory.Register(typeof(Odl.Tools.VisualStudio.ObjectLibrary.Reporting.NamePartsConflictRecipe), typeof(Odl.Tools.Presentation.Viewers.ReportViewer));
            _viewFactory.Register(typeof(Odl.Tools.VisualStudio.ObjectLibrary.Reporting.OrphanedProjectRecipe), typeof(Odl.Tools.Presentation.Viewers.ReportViewer));
            _viewFactory.Register(typeof(Odl.Tools.VisualStudio.ObjectLibrary.Reporting.ExternalReferenceRecipe), typeof(Odl.Tools.Presentation.Viewers.ReportViewer));
                        

            // View Controllers
            TreeControllers.Instance.HelpTextLabel = HelpTextLabel;
            SolutionTreeController.ICN_PROJREF_GOOD = ICN_PROJREF_GOOD;
            SolutionTreeController.ICN_PROJREF_GUID_MISSING = ICN_PROJREF_GUID_MISSING;
            SolutionTreeController.ICN_PROJREF_MULTIPLE_GUIDS = ICN_PROJREF_MULTIPLE_GUIDS;
            SolutionTreeController.ICN_PROJREF_PATH_MISSING = ICN_PROJREF_PATH_MISSING;
            SolutionTreeController.ICN_PROJREF_MISSING = ICN_PROJREF_MISSING;
            SolutionTreeController.ICN_PROJREF_INCOMPLETE = ICN_PROJREF_INCOMPLETE;
            SolutionTreeController.ICN_SOLUTION_ERROR = ICN_SOLUTION_ERROR;
            SolutionTreeController.ICN_SOLUTION_INCONCLUSIVE = ICN_SOLUTION_INCONCLUSIVE;
            SolutionTreeController.ICN_SOLUTION_LOADED = ICN_SOLUTION_LOADED;
            SolutionTreeController.ICN_SOLUTION_PENDING = ICN_SOLUTION_PENDING;
            NamespaceTreeController.ICN_NAMESPACE = ICN_NAMESPACE;
            NamespaceTreeController.ICN_PROJECT_PLAIN = ICN_PROJECT_UNKNOWN_STATUS;
            LayersTreeController.ICN_LAYER = ICN_LAYER;
            ProjectTreeController.ICN_CPLUSPLUS = ICN_CPLUSPLUS;
            ProjectTreeController.ICN_CSHARP = ICN_CSHARP;

            ProjectTreeController.ICN_PROJECT_ORPHAN = ICN_PROJECT_ORPHAN;
            ProjectTreeController.ICN_PROJECT_CORRUPT = ICN_PROJECT_CORRUPT;
            ProjectTreeController.ICN_PROJECT_UNKNOWN_STATUS = ICN_PROJECT_UNKNOWN_STATUS;
            ProjectTreeController.ICN_PROJECT_OK = ICN_PROJECT_OK;
            ProjectTreeController.ICN_PROJECT_LAYER_VIOLATION = ICN_PROJECT_LAYER_VIOLATION;

            ProjectTreeController.ICN_SRC_GROUP = ICN_SRC_GROUP;
            ProjectTreeController.ICN_SRC_ITEM = ICN_SRC_ITEM;
            ProjectTreeController.ICN_SRC_ITEM_EXTERNAL = ICN_SRC_ITEM_EXTERNAL;

            ReportsListController.ICN_PROJECT_ORPHAN = ICN2_PROJECT_ORPHAN;
            ReportsListController.ICN_NULL_GUID = ICN2_NULL_GUID;
            ReportsListController.ICN_COLLISION = ICN2_COLLISION;
            ReportsListController.ICN_EXTERNALS = ICN2_EXTERNALS;


            HistoryListController.ICN_LOGITEM = ICN_LOGITEM;

            output.RegisterChannel("STDOUT", new ConsoleChannel(null, true));
            var channel = new DeferredChannel();
            channel.RegisterRecipe(GuidConflictRecipe.Key, new GuidConflictRecipe());
            channel.RegisterRecipe(ExternalReferenceRecipe.Key, new ExternalReferenceRecipe());
            channel.RegisterRecipe(GuidNullRecipe.Key, new GuidNullRecipe());
            channel.RegisterRecipe(NameConflictRecipe.Key, new NameConflictRecipe());
            channel.RegisterRecipe(NamePartsConflictRecipe.Key, new NamePartsConflictRecipe());
            channel.RegisterRecipe(OrphanedProjectRecipe.Key, new OrphanedProjectRecipe());
            output.RegisterChannel("REPS", channel);

            _reportsTC = new ReportsListController(_builder, lvReports, _viewFactory, splitContainer2.Panel1, tabPage6, channel);
            _solutionTC = new SolutionTreeController(_builder, tvSolutions, _viewFactory, splitContainer2.Panel1, tabPage1, output); //  tabControl1.TabPages[0]);
            _projectTC = new ProjectTreeController(_builder, tvProjects, _viewFactory, splitContainer2.Panel1, tabPage2, output); // tabControl1.TabPages[1]);
            _namespaceTC = new NamespaceTreeController(_builder, tvNamespaces, _viewFactory, splitContainer2.Panel1, tabPage4, output); // tabControl1.TabPages[3]);
            if (canUseLayers)
            {
                _layerTC = new LayersTreeController(_builder, tvLayers, _viewFactory, splitContainer2.Panel1, tabPage3, output); // tabControl1.TabPages[2]);
            }
            if (canUseChangeTracking)
            {
                _historyTC = new HistoryListController(_builder, lvHistory, _viewFactory, splitContainer2.Panel1, tabPage5, output);
            }

            _settings.LoadControlSetting(txtPath);
            _settings.LoadControlSetting(txtSvnPath);
            _settings.LoadWindowLayout(this);

            _reportsTC.PopulateReportRecipes();

            UpdateStates();
        }


        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_builder != null)
            {
                //_isShuttingDown = true;
                //TreeController.Abort();
                _builder.Abort(0);
            }

            _settings.SaveControlSetting(txtPath);
            _settings.SaveControlSetting(txtSvnPath);
            _settings.SaveWindowLayout(this);
        }


        private void txtPath_TextChanged(object sender, EventArgs e)
        {
            UpdateStates();
        }

        private void txtSvnPath_TextChanged(object sender, EventArgs e)
        {
            UpdateStates();
        }


        private bool _hasEventHandlers;

        private void butLoad_Click(object sender, EventArgs e)
        {
            Execute(() =>
            {
                if (_logDevice != null)
                {
                    _logDevice.WriteLine("============================================================");
                }

                //_isShuttingDown = false;
                TreeControllers.Instance.HelpTextLabel.Text = string.Empty;
                var rootPath = _activeUriSource.Text.Trim();
                var uri = _deviceFactory.CreateUri(rootPath);

                var repository = new CodeRepository(uri, _deviceFactory.CreateSyntax());
                _builder.LoadProjectTypes(string.Empty, repository);
                _builder.LoadLayerDefinitions(LayerDefFile, repository);

                try
                {
                    splitContainer2.Panel1.Controls.Clear();
                    TreeControllers.Instance.BeginLoading();

                    if (!_hasEventHandlers)
                    {
                        _hasEventHandlers = true;

                        _builder.SolutionRetrivalError += (s, args) =>
                        {
                            butLoad.Enabled = true;
                            throw args;
                        };

                        _builder.RegenerationDone += (s, args) =>
                           {
                               this.BeginInvoke(new Action(() =>
                               {
                                   UpdateStates();
                               }));
                           };
                    }

                    butLoad.Enabled = false;
                    _builder.BuildStack(repository, true, null, null);
                }
                catch
                {
                    butLoad.Enabled = true;
                    throw;
                }
                finally
                {
                    TreeControllers.Instance.EndLoading();
                    UpdateStates();
                }
            });
        }


        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void filterModeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tvSolutions.CheckBoxes = !tvSolutions.CheckBoxes;
            if (tvSolutions.CheckBoxes)
            {
                filterModeToolStripMenuItem.Checked = true;
                // Clear all sub nodes
                try
                {
                    tvSolutions.BeginUpdate();
                    foreach (TreeNode item in tvSolutions.Nodes)
                    {
                        item.Nodes.Clear();
                    }
                }
                finally
                {
                    tvSolutions.EndUpdate();
                }
            }
            else
            {
                filterModeToolStripMenuItem.Checked = false;
            }
        }


        private void browseDirectories_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.SelectedPath = txtPath.Text;
            //folderBrowserDialog1.RootFolder = Environment.SpecialFolder.Recent;
            if (folderBrowserDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                txtPath.Text = folderBrowserDialog1.SelectedPath;
                UpdateStates();
            }
        }

        private void lvReports_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

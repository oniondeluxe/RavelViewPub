using Odl.Tools.VisualStudio.Diagnostics;
using Odl.Tools.VisualStudio.IO;
using Odl.Tools.VisualStudio.ObjectLibrary;
using Odl.Tools.VisualStudio.ObjectLibrary.Parsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;

namespace Odl.Tools.VisualStudio.Parsing
{
    class ReportRecord
    {
        public ReportRecord(string s1, string s2, OutputRecord rec)
        {
            Key = s1;
            RevisionString = s2;
            OutputRecord = rec;
        }

        public string Key { get; private set; }
        public string RevisionString { get; private set; }
        public OutputRecord OutputRecord { get; private set; }

        public override string ToString()
        {
            return OutputRecord.Data;
        }

    }


    public class SolutionBuilder : IRepositoryBuilder, ISolutionBuilderInternal
    {
        private IReportManager ReportManager { get; set; }

        private ManualResetEvent _finishLock;

        public event EventHandler SolutionRetrivalStart;

        public event EventHandler<Exception> SolutionRetrivalError;

        public event EventHandler<RetrievalArgument> SolutionRetrieving;

        public event EventHandler<ReferenceRetrievalArgument<Solution>> SolutionRetrieved;

        public event EventHandler<Exception> SolutionRetrivalDone;

        public event EventHandler ProjectRetrivalStart;

        public event EventHandler<RetrievalArgument> ProjectRetrieving;

        public event EventHandler<CodeRepository> ProjectRetrivalDone;

        public event EventHandler HistoryRetrivalStart;

        public event EventHandler<ReferenceRetrievalArgument<HistoryFact>> HistoryItemRetrieve;

        public event EventHandler HistoryRetrivalEnd;


        public event EventHandler RegenerationDone;

        public event EventHandler<MultiReferenceRetrievalArgument<ProjectInclusion>> InclusionsProcessed;

        public event EventHandler<ReferenceRetrievalArgument<ProjectReference>> ReferenceProcessed;

        public event EventHandler<ReferenceRetrievalArgument<Solution>> ReferenceTargetsProcessed;

        // TODO: Move these
        // ####
        public event EventHandler<ReferenceRetrievalArgument<Project>> ProjectUpdated;

        public event EventHandler<ReferenceUpdateArgument<NamespaceReferences>> NamespaceUpdated;
        // ####


        public IIoDeviceFactory DeviceFactory { get; private set; }


        public SolutionBuilder(IIoDeviceFactory factory, IReportManager repMgr)
        {
            DeviceFactory = factory;
            ReportManager = repMgr;
        }


        public bool Abort(int graceTime)
        {
            //if (_cleanupRatchet != null)
            //{
            //    _cleanupRatchet.Set();
            //}
            if (_finishLock != null)
            {
                _finishLock.WaitOne();
            }

            return true;
        }


        public void EmitReferenceTargetsProcessed(Solution sol)
        {
            if (ReferenceTargetsProcessed != null)
            {
                if (sol != null)
                {
                    ReferenceTargetsProcessed(this, new ReferenceRetrievalArgument<Solution> { Instance = sol });
                }
            }
        }


        public void EmitInclusionsProcessed(IEnumerable<ProjectInclusion> inclusions)
        {
            if (InclusionsProcessed != null)
            {
                InclusionsProcessed(this, new MultiReferenceRetrievalArgument<ProjectInclusion>(inclusions));
            }
        }


        public void EmitInclusionProcessed(ProjectReference incl)
        {
            if (ReferenceProcessed != null)
            {
                ReferenceProcessed(this, new ReferenceRetrievalArgument<ProjectReference> { Instance = incl });
            }
        }


        public void EmitProjectUpdate(Project proj)
        {
            var fn = CodeRepository.RootCharacter + proj.FileInfo.FileName.ToRepositoryRelativePath(proj.Root.RootLocation.ToString());

            if (ProjectUpdated != null)
            {
                ProjectUpdated(this, new ReferenceRetrievalArgument<Project> { Instance = proj });

                if (proj.Referrers[ReferrersIndexer.ReferenceTypes.Solution | ReferrersIndexer.ReferenceTypes.Project].ToList().Count == 0)
                {
                    // Report orphans
                    //                    var fn = CodeRepository.RootCharacter + proj.FileInfo.FileName.ToRepositoryRelativePath(proj.Root.RootLocation.ToString());
                    ReportManager.AppendRecord(ObjectLibrary.Reporting.OrphanedProjectRecipe.Key, new OutputRecord(fn));
                }
            }

            // --- Create reports            
            if (proj.HasAmbigousGuid)
            {
                //if (proj.FileInfo.Guid.ToString().ToUpper().StartsWith("90AB"))
                //{
                //    var lst = proj.Root.GetAllProjectsByGuid(proj.FileInfo.Guid).ToList();
                //}
                //if(proj.ToString() == "prrerout")
                //{
                //    int u = 9;
                //}

                // var fn = CodeRepository.RootCharacter + proj.FileInfo.FileName.ToRepositoryRelativePath(proj.Root.RootLocation.ToString());
                var g = proj.ProjectGuid;
                if (g == Guid.Empty)
                {
                    ReportManager.AppendRecord(ObjectLibrary.Reporting.GuidNullRecipe.Key, new OutputRecord(fn));
                }
                else
                {
                    ReportManager.AppendRecord(ObjectLibrary.Reporting.GuidConflictRecipe.Key, g.ToString().ToUpper(), new OutputRecord(fn));
                }
            }
            if (proj.NameDuplicates.Count > 1)
            {
                var pn = proj.FileInfo.ProjectName;

                foreach (var item in proj.NameDuplicates)
                {
                    //  var fn = CodeRepository.RootCharacter + proj.FileInfo.FileName.ToRepositoryRelativePath(proj.Root.RootLocation.ToString());
                    ReportManager.AppendRecord(ObjectLibrary.Reporting.NameConflictRecipe.Key, pn, new OutputRecord(fn));
                }
            }
            if (proj.NameSuffixDuplicates.Count > 1)
            {
                var pn = proj.FileInfo.ProjectName;

                foreach (var item in proj.NameSuffixDuplicates)
                {
                    // var fn = CodeRepository.RootCharacter + proj.FileInfo.FileName.ToRepositoryRelativePath(proj.Root.RootLocation.ToString());
                    ReportManager.AppendRecord(ObjectLibrary.Reporting.NamePartsConflictRecipe.Key, proj.SignificantName, new OutputRecord(fn));
                }
            }
        }



        public void RepairNamespaces(IEnumerable<Project> selProjs, string newNamespace)
        {
            var dev = DeviceFactory.CreateDevice();
            if (!dev.IsWritable)
            {
                throw new NotSupportedException("Cannot modify namespaces with this device (" + dev.Title + "). Try to run with a different device connection.");
            }

            foreach (var proj in selProjs)
            {
                var oldNs = proj.RootNamespace;
                proj.RootNamespace = newNamespace;

                // Save data
                using (var sfw = dev.CreateStreamWriter(proj.FileInfo.FileName)) //  new System.IO.StreamWriter(proj.FileInfo.FileName, false))
                {
                    proj.WriteToFile(sfw);
                    var notificationData = proj.Root.ReflectNamespaceChange(proj, oldNs);
                    sfw.Flush();

                    if ((notificationData != null) && (NamespaceUpdated != null))
                    {
                        NamespaceUpdated(this, new ReferenceUpdateArgument<NamespaceReferences> { OldValue = notificationData.Item1, NewValue = notificationData.Item2 });
                    }
                }
            }
        }


        private bool _isRunning;

        public bool IsRunning
        {
            get
            {
                return _isRunning;
            }
            set
            {
                _isRunning = value;
            }
        }

        IReportManager ISolutionBuilderInternal.ReportManager
        {
            get
            {
                return this.ReportManager;
            }
        }

        public void BuildStack(CodeRepository rep, bool runAsync, string[] reportsToPrint, int? transactionId)
        {
            BuildStack(rep, BuilderOptions.eHistory | BuilderOptions.eProjects | BuilderOptions.eSolutions, runAsync, reportsToPrint, transactionId);
        }


        public void BuildStack(CodeRepository rep, BuilderOptions options, bool runAsync, string[] reportsToPrint, int? transactionId)
        {
            IsRunning = true;

            var ignorePattern = new string[] { "Ext.NET" };

            // First part is synchronous
            var solutions = new SolutionSearcher(rep.RootLocation, DeviceFactory.CreateDevice(), rep.ProjectTypes);
            Exception exArgs = null;
            try
            {
                solutions.InfoFound += (fi) =>
                    {
                        // System.Diagnostics.Debug.WriteLine(fi.FileName);

                        // Notify
                        var ra = new RetrievalArgument { FileInfo = fi };
                        if (SolutionRetrieving != null)
                        {
                            SolutionRetrieving(this, ra);
                        }

                        // Cancel?
                        if (!ra.Cancel)
                        {
                            // --- Load and parse the solution file itself
                            var sol = Solution.ParseFromFile(fi, rep, DeviceFactory);
                            rep.AppendSolution(sol);

                            if (SolutionRetrieved != null)
                            {
                                SolutionRetrieved(this, new ReferenceRetrievalArgument<Solution> { Instance = sol }); //, FileInfo = fi });
                            }
                        }
                    };

                if (SolutionRetrivalStart != null)
                {
                    SolutionRetrivalStart(this, null);
                }

                solutions.Search(ignorePattern, false);
            }
            catch (Exception ex)
            {
                exArgs = ex;
                if (SolutionRetrivalError != null)
                {
                    IsRunning = false;

                    SolutionRetrivalError(this, ex);

                    if (RegenerationDone != null)
                    {
                        RegenerationDone(this, null);
                    }


                    if (_finishLock != null)
                    {
                        _finishLock.Set();
                    }

                    return;
                }
                else
                {
                    IsRunning = false;
                    throw;
                }
            }
            finally
            {
                if (SolutionRetrivalDone != null)
                {
                    if(exArgs != null)
                    {
                        SolutionRetrivalDone(this, exArgs);
                    }
                    else
                    {
                        SolutionRetrivalDone(this, null);
                    }
                }
            }

            _finishLock = new ManualResetEvent(false);
            _finishLock.Reset();

            var t = new Thread(() =>
                {
                    try
                    {
                        if (ProjectRetrivalStart != null)
                        {
                            ProjectRetrivalStart(this, null);
                        }

                        // --- Now, load the project files, ie fill in the missing parts for the references in the solutions
                        var projects = new ProjectSearcher(rep.RootLocation, DeviceFactory.CreateDevice(), rep.ProjectTypes);
                        projects.InfoFound += (fi) =>
                        {
                            //System.Diagnostics.Debug.WriteLine(fi.FileName);
                            //Thread.Sleep(500);

                            // Notify
                            var ra = new RetrievalArgument { FileInfo = fi };
                            if (ProjectRetrieving != null)
                            {
                                ProjectRetrieving(this, ra);
                            }

                            if (!ra.Cancel)
                            {
                                var proj = Project.ParseFromFile(fi, rep, DeviceFactory);
                                rep.AppendProject(proj);
                            }
                        };

                        try
                        {
                            projects.Search(ignorePattern, false);
                        }
                        finally
                        {
                            if (ProjectRetrivalDone != null)
                            {
                                ProjectRetrivalDone(this, rep);
                            }
                        }

                        // Regenerate map
                        rep.BuildContent(this);

                        // Search Revision History
                        var history = new RevisionLogSearcher(rep.RootLocation, DeviceFactory.CreateDevice());
                        history.InfoFound += (fi) =>
                        {
                            OnHistoryInfoFound(rep, fi);
                        };

                        if (HistoryRetrivalStart != null)
                        {
                            HistoryRetrivalStart(this, null);
                        }

                        try
                        {
                            history.GetHistory(new TimeSpan(60, 0, 0, 0), transactionId);
                        }
                        finally
                        {
                            if (HistoryRetrivalEnd != null)
                            {
                                HistoryRetrivalEnd(this, null);
                            }
                        }
                    }
                    finally
                    {
                        IsRunning = false;
                        _finishLock.Set();

                        if (RegenerationDone != null)
                        {
                            RegenerationDone(this, null);
                        }

                        if (reportsToPrint == null)
                        {
                            ReportManager.FlushAllRecords();
                        }
                        else
                        {
                            foreach (var item in reportsToPrint)
                            {
                                ReportManager.FlushRecords(item);
                            }
                        }
                    }
                });

            t.Start();

            if ((!runAsync) && (_finishLock != null))
            {
                _finishLock.WaitOne();
            }
        }


        private void OnHistoryInfoFound(CodeRepository rep, VSFileInfo fi)
        {
            var syntax = DeviceFactory.CreateSyntax();
            if (HistoryItemRetrieve != null)
            {
                HistoryItemRetrieve(this, new ReferenceRetrievalArgument<HistoryFact>
                {
                    Instance = new HistoryFact(fi, rep, syntax)
                });
            }


            // Defer the result so we can print unique values
            var pendingOutput = new List<ReportRecord>();

            // Store all non-managed files here
            var unhandledFiles = new List<Tuple<string, VSFileInfo>>();

            // Generate report
            foreach (var fn in fi.Elements)
            {
                if (!syntax.IsDirectory(fn))
                {
                    if (!rep.IsManagedFileType(fn))
                    {
                        // TODO: Get list of solutions not managed by IsManagedFileType realm, but wait until later for resolving
                        unhandledFiles.Add(new Tuple<string, VSFileInfo>(fn, fi));

                        //ReportManager.AppendRecord(ObjectLibrary.Reporting.HistoryRecipe.Key, fi.Revision.ToString(), new OutputRecord("***"));
                    }
                    else
                    {
                        foreach (var sol in rep.GetAffectedSolutions(fn))
                        {
                            var pfn = string.Empty;
                            if (ReportManager.UseFullPaths)
                            {
                                pfn = sol.FileInfo.FileName;
                            }
                            else
                            {
                                pfn = sol.ToString() + "." + Solution.TypeKeyData;
                            }

                            pendingOutput.Add(new ReportRecord(ObjectLibrary.Reporting.HistoryRecipe.Key, fi.Revision.ToString(), new OutputRecord(pfn)));
                            //ReportManager.AppendRecord(ObjectLibrary.Reporting.HistoryRecipe.Key, fi.Revision.ToString(), new OutputRecord(pfn), true);
                        }
                    }
                }
            }

            // Calculate wich solutions we must rebuild, according to unhandled files
            var pt = GetProjTypesForUnhandledTypes(unhandledFiles, syntax, rep);

            // Which solutions is this/these file type(s) embracing?
            foreach (Solution sol in rep.ProjectTypes.GetSolutionsForProjectTypes(pt))
            {
                var pfn = string.Empty;
                if (ReportManager.UseFullPaths)
                {
                    pfn = sol.FileInfo.FileName;
                }
                else
                {
                    pfn = sol.ToString() + "." + Solution.TypeKeyData;
                }

                pendingOutput.Add(new ReportRecord(ObjectLibrary.Reporting.HistoryRecipe.Key, fi.Revision.ToString(), new OutputRecord(pfn)));
                //ReportManager.AppendRecord(ObjectLibrary.Reporting.HistoryRecipe.Key, fi.Revision.ToString(), new OutputRecord(pfn), true);
            }

            // Finalize oyutput
            var uniqueRecords = new Dictionary<string, ReportRecord>();
            foreach (var rec in pendingOutput)
            {
                if (!uniqueRecords.ContainsKey(rec.ToString()))
                {
                    uniqueRecords.Add(rec.ToString(), rec);
                }
            }
            foreach (var rec in uniqueRecords)
            {
                ReportManager.AppendRecord(rec.Value.Key, rec.Value.RevisionString, rec.Value.OutputRecord);
            }
        }

        private IEnumerable<ProjectType> GetProjTypesForUnhandledTypes(List<Tuple<string, VSFileInfo>> unhandledFiles, IPathSyntax syntax, CodeRepository rep)
        {
            var uniqueTypes = new Dictionary<string, ProjectType>();

            var res = new List<ProjectType>();
            foreach (var fi in unhandledFiles)
            {
                var ext = syntax.GetFileExtension(fi.Item1);

                // Is this a known extension for any project type?
                var pt = rep.ProjectTypes.GetFromFileExtension(ext);
                if (pt != null)
                {
                    if (!uniqueTypes.ContainsKey(pt.Extension))
                    {
                        uniqueTypes.Add(pt.Extension, pt);
                    }
                }
                //else
                //{
                //    // This is a file type we cannot recognize
                //    return res;
                //}
            }

            res.AddRange(from elt in uniqueTypes select elt.Value);
            return res;
        }



        public bool LoadLayerDefinitions(string path, CodeRepository rep)
        {
            try
            {
                using (var stream = new System.IO.StreamReader(path))
                {
                    var doc = new XmlDocument();
                    doc.Load(stream);
                    if (rep != null)
                    {
                        rep.PopulateLayers(doc, DeviceFactory.CreateSyntax());
                    }
                }
            }
            catch
            {
                return false;
            }


            return true;
        }


        public void LoadProjectTypes(string path, CodeRepository rep)
        {
            // TODO: Load those types from XML/config files?

            rep.ProjectTypes.AddProjectType(new DependencyHandledProjectType(EntityTypes.Solution), ProjectTypeRegistry.ProjectTypes.Solution);
            rep.ProjectTypes.AddProjectType(new DependencyHandledProjectType(EntityTypes.CSharpProj, new string[] { "cs", "resX" }), ProjectTypeRegistry.ProjectTypes.Project);
            rep.ProjectTypes.AddProjectType(new UnhandledProjectType(EntityTypes.CPlusPlusProj, new string[] { "cpp", "h", "rc", "rc2", "def" }), ProjectTypeRegistry.ProjectTypes.Project);
        }
    }
}

using Odl.Tools.VisualStudio.Diagnostics;
using Odl.Tools.VisualStudio.IO;
using Odl.Tools.VisualStudio.ObjectLibrary;
using Odl.Tools.VisualStudio.ObjectLibrary.Parsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    public class CodeRepository
    {
        private Dictionary<string, IList<Project>> _projectsFromFullName;
        private NamePartsLookup _projectsFromSuffixName;
        private Dictionary<string, ReferenceUsageRecord> _projectsFromSource;
        private Dictionary<string, Solution> _solutionsFromSource;
        private Dictionary<string, ReferenceUsageRecord> _projectsFromLocation;
        private Dictionary<Guid, GuidReferences> _projectsFromGuid;
        private Dictionary<string, NamespaceReferences> _projectsFromNamespaces;
        private List<Solution> _allSolutions;
        private List<Project> _allProjects;
        private List<LayerDefinition> _layers;
        private IPathSyntax _syntax;
        public ProjectTypeRegistry ProjectTypes { get; private set; }

        public IUri RootLocation { get; private set; }


        public static string RootCharacter
        {
            get
            {
                return "$";
            }
        }


        public CodeRepository(IUri location, IPathSyntax syntax)
        {
            _projectsFromLocation = new Dictionary<string, ReferenceUsageRecord>();
            _projectsFromGuid = new Dictionary<Guid, GuidReferences>();
            _projectsFromNamespaces = new Dictionary<string, NamespaceReferences>();
            _projectsFromSource = new Dictionary<string, ReferenceUsageRecord>();
            _projectsFromFullName = new Dictionary<string, IList<Project>>();
            _projectsFromSuffixName = new NamePartsLookup(new string[] { });
            _solutionsFromSource = new Dictionary<string, Solution>();
            _allSolutions = new List<Solution>();
            _allProjects = new List<Project>();
            _layers = new List<LayerDefinition>();
            _syntax = syntax;
            ProjectTypes = new ProjectTypeRegistry();
            RootLocation = location;
        }


        public bool HasLayerDefinitions { get; private set; }


        public IEnumerable<LayerDefinition> LayerDefinitions
        {
            get
            {
                return _layers;
            }
        }


        public IEnumerable<ReferenceUsageRecord> SourceFiles
        {
            get
            {
                return from elt in _projectsFromSource select elt.Value;
            }
        }


        public IList<NamespaceReferences> AllNamespaces
        {
            get
            {
                return (from elt in _projectsFromNamespaces select elt.Value).ToList();
            }
        }


        public IList<Project> AllProjects
        {
            get
            {
                return _allProjects;
            }
        }


        public void AppendSolution(Solution sol)
        {
            var path = sol.AbsolutePath.ToLower();
            if (!_solutionsFromSource.ContainsKey(path))
            {
                _solutionsFromSource.Add(path, sol);
            }

            _allSolutions.Add(sol);
        }


        public void AppendProject(Project proj)
        {
            _allProjects.Add(proj);

            foreach (var incl in proj.CompileInclusions)
            {
                // Only handle scalar items
                if (_syntax.IsSingleItem(incl.FileName))
                {

                    var path = incl.AbsolutePath.ToLower();
                    ReferenceUsageRecord rec = null;
                    if (!_projectsFromSource.ContainsKey(path))
                    {
                        rec = new ReferenceUsageRecord(proj, incl.AbsolutePath, incl.FileName);
                        _projectsFromSource.Add(path, rec);
                    }
                    else
                    {
                        rec = _projectsFromSource[path];
                    }

                    rec.Referrers.Add(incl);
                }
            }

            var pName = proj.FileInfo.ProjectName;
            var pKey = pName.ToLower();
            IList<Project> rec2 = null;
            if (!_projectsFromFullName.ContainsKey(pKey))
            {
                rec2 = new List<Project>();
                _projectsFromFullName.Add(pKey, rec2);
            }
            else
            {
                rec2 = _projectsFromFullName[pKey];
            }
            rec2.Add(proj);


            //var pNameSuffix = proj.FileInfo.ProjectName;
            //var parts = GetNameParts(pNameSuffix);
            _projectsFromSuffixName.Register(proj);

            //var pKeySuffix = pNameSuffix.ToLower();
            //IList<Project> rec3 = null;
            //if (!_projectsFromSuffixName.ContainsKey(pKeySuffix))
            //{
            //    rec3 = new List<Project>();
            //    _projectsFromSuffixName.Add(pKeySuffix, rec3);
            //}
            //else
            //{
            //    rec3 = _projectsFromSuffixName[pKeySuffix];
            //}
            //rec3.Add(proj);


            // --- Add project based on absolut location
            var absName = proj.FileInfo.FileName.ToLower();
            if (!_projectsFromLocation.ContainsKey(absName))
            {
                _projectsFromLocation.Add(absName, new ReferenceUsageRecord(proj, "L"));
            }
            if (proj.Header != null)
            {
                var guid = proj.Header.ProjectGuid;
                GuidReferences gRefs = null;
                if (!_projectsFromGuid.ContainsKey(guid))
                {
                    gRefs = new GuidReferences(guid);
                    _projectsFromGuid.Add(guid, gRefs);
                }
                else
                {
                    // We handle GUID collisions later
                    gRefs = _projectsFromGuid[guid];
                }

                gRefs.AddProject(proj);

                var ns = proj.Header.RootNamespace;
                NamespaceReferences nsRefs = null;
                if (!_projectsFromNamespaces.ContainsKey(ns))
                {
                    nsRefs = new NamespaceReferences(ns);
                    _projectsFromNamespaces.Add(ns, nsRefs);
                }
                else
                {
                    nsRefs = _projectsFromNamespaces[ns];
                }

                nsRefs.AddProject(proj);
            }
        }



        public Tuple<NamespaceReferences, NamespaceReferences> ReflectNamespaceChange(Project modifiedProject, string oldNamespace)
        {
            var newNamespace = modifiedProject.Header.RootNamespace;
            if (string.Equals(newNamespace, oldNamespace))
            {
                return null;
            }

            NamespaceReferences oldEntry = null;
            if (_projectsFromNamespaces.ContainsKey(oldNamespace))
            {
                oldEntry = _projectsFromNamespaces[oldNamespace];
            }
            if (oldEntry != null)
            {
                // Remove old project
                var wasLast = oldEntry.RemoveProject(modifiedProject);
                if (wasLast)
                {
                    _projectsFromNamespaces.Remove(oldNamespace);
                }
            }


            NamespaceReferences newEntry = null;
            if (_projectsFromNamespaces.ContainsKey(newNamespace))
            {
                newEntry = _projectsFromNamespaces[newNamespace];
            }
            if (newEntry == null)
            {
                // Add
                newEntry = new NamespaceReferences(newNamespace);
                _projectsFromNamespaces.Add(newNamespace, newEntry);
            }
            if (newEntry != null)
            {
                newEntry.AddProject(modifiedProject);
            }

            // Something was inconsistent
            return new Tuple<NamespaceReferences, NamespaceReferences>(oldEntry, newEntry);
        }


        public IList<Namespace> Namespaces
        {
            get
            {
                return new List<Namespace>();
            }
        }


        public IList<Solution> Solutions
        {
            get
            {
                return _allSolutions;
            }
        }



        public IList<IProjectReferrer> GetFlattenedDependencies(Solution input)
        {
            var rawList = input.GetFlattenedDependencies(this);

            // Make unique
            var dict = new Dictionary<string, IProjectReferrer>();
            foreach (var item in rawList)
            {
                var p = item.Name.ToLower();
                if (!dict.ContainsKey(p))
                {
                    dict.Add(p, item);
                }
            }

            return (from r in dict select r.Value).ToList();
        }



        public void BuildContent(ISolutionBuilderInternal builder)
        {
            // --- Link project inclusion to project
            foreach (var solution in _allSolutions)
            {
                var inclusions = new List<ProjectInclusion>();
                foreach (var inclusion in solution.ProjectInclusions)
                {
                    ProcessInclusion(inclusion); //, builder.DeviceFactory);
                    inclusions.Add(inclusion);
                    //builder.EmitInclusionProcessed(inclusion);
                }

                builder.EmitInclusionsProcessed(inclusions);
            }


            // Traverse project dependencies and complete the graph
            foreach (var proj in _projectsFromLocation)
            {
                foreach (var inclusion in proj.Value.Target.ProjectReferences)
                {
                    ProcessInclusion(inclusion); //, builder.DeviceFactory);
                    builder.EmitInclusionProcessed(inclusion);
                }
            }

            // Check for name duplicates
            foreach (var item in _projectsFromFullName)
            {
                if (item.Value.Count > 1)
                {
                    foreach (var de in item.Value)
                    {
                        de.NameDuplicates = item.Value;
                    }
                }
            }


            foreach (var item in _projectsFromSuffixName.NameDuplicates)
            {
                foreach (var de in item.Item2)
                {
                    de.NameSuffixDuplicates = item.Item2;
                }
            }


            foreach (var sol in _allSolutions)
            {
                var targetList = GetFlattenedDependencies(sol);
                sol.NeededInclusions = targetList;

                // Target was updated - Notify
                builder.EmitReferenceTargetsProcessed(sol);
                sol.EmitReferenceTargetsProcessed();
            }


            var tracker = new ReferenceTracker();
            foreach (var proj in _allProjects)
            {
                builder.EmitProjectUpdate(proj);

                // Report external dependencies
                tracker.AddReferences(proj);
            }

            // Print report            
            foreach (var record in tracker.ReferenceTrackRecords)
            {
                bool first = true;

                foreach (var referrer in record.Referrers)
                {
                    var prLibId = record.LibraryId;
                    if (!first)
                    {
                        prLibId = Blanks(record.LibraryId);
                    }
                    //builder.ReportManager.AppendRecord(Reporting.ExternalReferenceRecipe.Key, record.LibraryId, new OutputRecord(prLibId + ": " + referrer.FileInfo.ProjectName));

                    builder.ReportManager.AppendRecord(Reporting.ExternalReferenceRecipe.Key, record.LibraryId, new OutputRecord(referrer.FileInfo.ProjectName, referrer.FileInfo.FileName));
                    //first = false;
                }
            }
        }


        private static string Blanks(string input)
        {
            return new string(' ', input.Length);
        }


        private void ProcessInclusion(IProjectReferrer inclusion) //, IIoDeviceFactory factory)
        {
            //System.Threading.Thread.Sleep(75);

            ReferenceUsageRecord projectFromGuid = null;
            ReferenceUsageRecord projectFromLocation = null;
            IReferenceTarget foundTarget = null;
            var guid = inclusion.Guid;

            var path = inclusion.AbsolutePath.ToLower();
            if (_projectsFromLocation.ContainsKey(path))
            {
                // This will ensure that the project actually exists
                projectFromLocation = _projectsFromLocation[path];

                // Mark that this is used by at least this solution
                projectFromLocation.Referrers.Add(inclusion);
            }

            var wasAmbigousGuid = false;

            if (_projectsFromGuid.ContainsKey(guid))
            {
                var multiList = _projectsFromGuid[guid].RegisteredProjects;

                if (multiList.Count == 1)
                {
                    projectFromGuid = multiList[0];
                }
                else
                {
                    // Ambiguity - Select the one mathing the location
                    if (projectFromLocation != null)
                    {
                        foreach (var item in multiList)
                        {
                            if (string.Equals(item.Target.FileInfo.FileName, projectFromLocation.Target.FileInfo.FileName, StringComparison.InvariantCultureIgnoreCase))
                            {
                                projectFromGuid = item;
                                wasAmbigousGuid = true;
                                break;
                            }
                        }
                    }
                    else
                    {
                        foundTarget = new IncompleteReferenceTargetWithMultiGuid(multiList, guid);
                    }
                }

                if (projectFromGuid != null)
                {
                    if (projectFromGuid.Target.FileInfo.Guid == Guid.Empty)
                    {
                        projectFromGuid.Target.FileInfo.Guid = guid;
                    }

                    // Mark that this is used by at least this solution
                    projectFromGuid.Referrers.Add(inclusion);
                }
            }

            if (foundTarget == null)
            {
                // Case 1: All is peachy
                if ((projectFromGuid != null) && (projectFromLocation != null))
                {
                    foundTarget = new CompleteReferenceTarget(projectFromGuid, inclusion);
                }
                else if (projectFromGuid != null)
                {
                    foundTarget = new IncompleteReferenceTargetWithPath(projectFromGuid, path, wasAmbigousGuid);
                }
                else if (projectFromLocation != null)
                {
                    foundTarget = new IncompleteReferenceTargetWithGuid(projectFromLocation, guid);
                }
                else
                {
                    foundTarget = new InvalidReferenceTarget(guid, path);
                }

                // foundTarget = new ResolvedReferenceTarget(projectFromGuid, projectFromLocation);
            }

            inclusion.Target = foundTarget;

            // Notify the solution which kind of file type it embraces
            var solution = inclusion.Owner;
            var projectTarget = foundTarget as CompleteReferenceTarget;
            if ((projectTarget != null) && (solution != null))
            {
                var pt = projectTarget.Project.ProjectType;
                this.ProjectTypes.RegisterSolution(pt, solution);
            }
        }


        public bool IsManagedFileType(string fi) //VSFileInfo
        {
            var fnExt = System.IO.Path.GetExtension(fi);
            var qry = from elt in ProjectTypes.HandledPatterns where ("." + elt).Equals(fnExt, StringComparison.InvariantCultureIgnoreCase) select elt;

            return qry.FirstOrDefault() != null;
        }


        public IList<Project> OrphanedProjects
        {
            get
            {
                var qry = from elt in _projectsFromLocation
                          where elt.Value.Referrers.Count == 0
                          select elt.Value.Target;
                return qry.ToList();
            }
        }


        public IEnumerable<Solution> GetAffectedSolutions(string sourceFile)
        {
            var absPath = _syntax.Combine(RootLocation.ToString(), sourceFile).ToLower();
            if (_solutionsFromSource.ContainsKey(absPath))
            {
                return new List<Solution>(new Solution[] { _solutionsFromSource[absPath] });
            }
            else if (_projectsFromSource.ContainsKey(absPath))
            {
                var elem = _projectsFromSource[absPath];
                var sols = from elt in elem.Target.Referrers[ReferrersIndexer.ReferenceTypes.Solution]
                           where elt.Owner != null && elt.Owner.TypeKey == Solution.TypeKeyData
                           select elt.Owner as Solution;
                return sols;
                //int u = 9;
            }

            return new List<Solution>();
        }


        internal Project GetProjectByPath(string path)
        {
            var p = path.ToLower();
            if (_projectsFromLocation.ContainsKey(p))
            {
                return _projectsFromLocation[p].Target;
            }

            return null;
        }


        internal Project GetProjectByGuid(Guid uuid, string supportPath)
        {
            if (_projectsFromGuid.ContainsKey(uuid))
            {
                var multiList = _projectsFromGuid[uuid].RegisteredProjects;

                if (multiList.Count == 1)
                {
                    return multiList[0].Target;
                }

                // #### TODO
                else
                {
                    //System.Diagnostics.Debug.Assert(false);
                }
            }

            return null;
        }


        internal IEnumerable<Project> GetAllProjectsByGuid(Guid uuid)
        {
            if (_projectsFromGuid.ContainsKey(uuid))
            {
                return from el in _projectsFromGuid[uuid].RegisteredProjects select el.Target;
            }
            else
            {
                return new List<Project>();
            }
        }


        public void PopulateLayers(XmlDocument doc, IPathSyntax syntax)
        {
            _layers.Clear();

            var suffixes = new List<string>();

            var dict = new Dictionary<string, LayerDefinition>();
            var pairs = new List<Tuple<string, string, string, string>>();

            HasLayerDefinitions = true;
            var rules = default(LayerRules);
            foreach (XmlNode master in doc.DocumentElement.ChildNodes)
            {
                if ((master.Name == LayerDefinition.XML_TAG_LAYERSCOLL))
                {
                    var attribs = master.Attributes["Base"];
                    if (attribs != null)
                    {
                        rules = new LayerRules(attribs.Value.ToString(), syntax);
                    }
                    else
                    {
                        rules = new LayerRules("", syntax);
                    }

                    foreach (XmlNode cld in master.ChildNodes)
                    {
                        if ((cld.Name == LayerDefinition.XML_TAG_LAYER))
                        {
                            var lDef = LayerDefinition.CreateFromXmlNode(cld, this, syntax, null, rules);
                            if (lDef != null)
                            {
                                if (!dict.ContainsKey(lDef.ToString()))
                                {
                                    _layers.Add(lDef);
                                    lDef.PopulateSubLayers(cld, dict);

                                    dict.Add(lDef.ToString(), lDef);
                                }
                                else
                                {
                                    System.Diagnostics.Debug.WriteLine("Multiply defined layers (" + lDef.ToString() + ")");
                                }
                            }
                        }
                    }
                }
                else if (master.Name == LayerDefinition.XML_TAG_DEPENDENCIESCOLL)
                {
                    foreach (XmlNode cld in master.ChildNodes)
                    {
                        if ((cld.Name == LayerDefinition.XML_TAG_DEPENDENCY))
                        {
                            var fromIdentity = cld.Attributes["From"];
                            var toIdentity = cld.Attributes["To"];
                            var impact = cld.Attributes["Impact"];
                            var text = cld.Attributes["Comment"];
                            if ((fromIdentity != null) && (toIdentity != null))
                            {
                                pairs.Add(new Tuple<string, string, string, string>(fromIdentity.Value, toIdentity.Value,
                                    impact != null ? impact.Value : string.Empty, text != null ? text.Value : string.Empty));
                            }
                        }
                    }
                }
                else if (master.Name == LayerDefinition.XML_TAG_SUFFIXCOLL)
                {
                    foreach (XmlNode cld in master.ChildNodes)
                    {
                        if ((cld.Name == LayerDefinition.XML_TAG_SUFFIX))
                        {
                            var attr = cld.Attributes["Name"];
                            if (attr != null)
                            {
                                suffixes.Add(attr.Value);
                            }
                        }
                    }
                }
            }

            _projectsFromSuffixName = new NamePartsLookup(suffixes.ToArray());

            // Connect layers to their dependencies
            foreach (var item in pairs)
            {
                var fromLr = item.Item1;
                var toLr = item.Item2;

                LayerDefinition lFrom = null;
                LayerDefinition lTo = null;
                if (dict.ContainsKey(fromLr))
                {
                    lFrom = dict[fromLr];
                }
                if (dict.ContainsKey(toLr))
                {
                    lTo = dict[toLr];
                }
                if ((lTo != null) & (lFrom != null))
                {
                    lFrom.AddAllowDependencyTo(lTo, LayerDependency.Parse(item.Item3), item.Item4);
                }
            }
        }
    }
}

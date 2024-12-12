using Odl.Tools.VisualStudio.Formatting;
using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    class SolutionReaderHelpData
    {
        public ProjectInclusionSegment CurrentInclusionSegment { get; set; }
        public List<string> IntermediateLines { get; set; }
    }


    public class Solution : DevEnvFile, ILinkedItem
    {
        public const string TypeKeyData = "sln";

        public CodeRepository Root { get; private set; }

        public List<ProjectInclusion> ProjectInclusions { get; private set; }

        public IList<IProjectReferrer> NeededInclusions { get; internal set; }

        public event EventHandler<ReferenceRetrievalArgument<Solution>> ReferenceTargetsProcessed;


        internal void EmitReferenceTargetsProcessed()
        {
            if (ReferenceTargetsProcessed != null)
            {
                ReferenceTargetsProcessed(this, new ReferenceRetrievalArgument<Solution> { Instance = this });
            }
        }


        private Solution(VSFileInfo input, CodeRepository rep, IPathSyntax syntax)
            : base(input, syntax)
        {
            Root = rep;
            input.IsLibrary = true;
            ProjectInclusions = new List<ProjectInclusion>();

            var relDir = input.RelativeDirectory;
            var strippedDir = input.RelativeDirectory.Split("\\".ToCharArray());
            if (strippedDir.Length > 0)
            {
                relDir = strippedDir[0];
            }

            // **
            // Differ between STORAGE, DOM and USAGE(Enghouse Stack)
            // Layer belongs to the latter one
            // **
            //this.Layer = relDir.ParseLayer();
            //  this.Layer = LayerType.Ignored;
        }


        public override string ToString()
        {
            return this.FileInfo.ProjectName;
        }


        internal void RepairWithProject(ProjectInclusion source, Project correctTarget)
        {
            // Should go back to solution and repair
        }


        public static Solution ParseFromFile(VSFileInfo ifo, CodeRepository rep, IIoDeviceFactory fact)
        {
            var sol = new Solution(ifo, rep, fact.CreateSyntax());
            sol.Populate(fact);

            return sol;
        }


        protected override FileFormatter GetFormatter(IIoDeviceFactory factory)
        {
            var fmt = new LineFileFormatter<SolutionReaderHelpData>(
               () =>
               {
                   ProjectInclusions = new List<ProjectInclusion>();
                   return new SolutionReaderHelpData();
               },

                (line, data) =>
                {
                    if (line.StartsWith("Project("))
                    {
                        if (data.IntermediateLines != null)
                        {
                            // Save what has come before
                            var segment = new UnkownFileSegment(data.IntermediateLines);
                            AllSegments.Add(segment);
                            data.IntermediateLines = null;
                        }

                        // Begin collecting project data
                        data.CurrentInclusionSegment = ProjectInclusionSegment.ParseFromLine(factory, line, 
                                                                    this.FileInfo.FileName,
                                                                    this.FileInfo.RootPath, Root.ProjectTypes);
                        if (data.CurrentInclusionSegment == null)
                        {
                            // --- If we didnt handle what we found in Project (could be solution folder etc)                            
                            var item = new UnhandledProjectInclusion(line);
                            AllSegments.Add(item);
                        }
                    }
                    else if (line.StartsWith("EndProject"))
                    {
                        if (data.CurrentInclusionSegment != null)
                        {
                            // Finish/close the project, prepare for new lines
                            if (data.IntermediateLines != null)
                            {
                                data.CurrentInclusionSegment.IntermediateLines = data.IntermediateLines;
                                data.IntermediateLines = null;
                            }

                            ProjectInclusions.Add(new ProjectInclusion(data.CurrentInclusionSegment, this, Root, this.PathSyntax));
                            AllSegments.Add(data.CurrentInclusionSegment);
                            data.CurrentInclusionSegment = null;
                        }
                        else
                        {
                            //System.Diagnostics.Debug.Assert(false);
                        }
                    }
                    else
                    {
                        // Add unknown lines to the buffer
                        if (data != null)
                        {
                            if (data.IntermediateLines == null)
                            {
                                data.IntermediateLines = new List<string>();
                            }

                            data.IntermediateLines.Add(line);
                        }
                    }
                }, 

                (data) =>
                {
                    // Finish

                    // Process whats left in the buffer
                    if (data.IntermediateLines != null)
                    {
                        // Save what has come before
                        var segment = new UnkownFileSegment(data.IntermediateLines);
                        AllSegments.Add(segment);
                    }
                });


            return fmt;
        }
            

        public IList<ProjectInclusion> IncompleteInclusions
        {
            get
            {
                //if (this.ToString() == "Trio.Servers.FileReplicator")
                //{
                //}

                var result = new List<ProjectInclusion>();
                if(this.NeededInclusions == null)
                {
                    return result;
                }
                var shouldBeEmpty = new List<IProjectReferrer>();
                shouldBeEmpty.AddRange(this.NeededInclusions);

                foreach (var targ in this.NeededInclusions)
                {
                    //if (targ.ToString() == "Trio.Servers.FileReplicator.Wcf") //.IsMatching(targ))
                    //{
                    //    int u = 9;
                    //}


                    foreach (var pIncl in this.ProjectInclusions)
                    {
                        //if (pIncl.ToString() == "Trio.Servers.FileReplicator.Wcf") //.IsMatching(targ))
                        //{
                        //    int u = 9;
                        //}

                        if (targ.IsMatching(pIncl))
                        {
                            shouldBeEmpty.Remove(targ);
                            break;
                        }
                    }
                }

                var whatsInvalid = new List<ILinkedItem>();
                foreach (var missing in shouldBeEmpty)
                {
                    // --- Find which project is needing this                   
                    whatsInvalid.Add(missing.Owner);
                }

                foreach (var pi in this.ProjectInclusions)
                {
                    foreach (var item in whatsInvalid)
                    {
                        if (pi.Target.IsMatching(item))
                        {
                            result.Add(pi);
                            break;
                        }
                    }
                }

                return result;
            }
        }


        internal IList<IProjectReferrer> GetFlattenedDependencies(CodeRepository source)
        {
            var tempList = new List<IProjectReferrer>();

            foreach (var item in this.ProjectInclusions)
            {
                var pRef = item.Target;
                System.Diagnostics.Debug.Assert(pRef != null);
                if (pRef != null)
                {
                    var subList = pRef.GetFlattenedDependencies(source);
                    if (subList != null)
                    {
                        tempList.AddRange(subList);
                    }
                }

                tempList.Add(item);
            }

            // Make sure to make unique in the caller
            return tempList;
        }
        

        public string AbsolutePath
        {
            get
            {
                return this.FileInfo.FileName;
            }
        }


        public string TypeKey
        {
            get
            {
                return TypeKeyData;
            }
        }
    }
}

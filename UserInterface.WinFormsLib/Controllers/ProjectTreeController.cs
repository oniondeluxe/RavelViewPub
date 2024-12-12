using Odl.Tools.VisualStudio.ObjectLibrary;
using Odl.Tools.VisualStudio.Parsing;
using Odl.Tools.VisualStudio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Odl.Tools.VisualStudio.Diagnostics;

namespace Odl.Tools.Presentation.Controllers
{
    class ProjectTreeController : TreeController
    {
        public static int ICN_CPLUSPLUS;
        public static int ICN_CSHARP;
        public static int ICN_PROJECT_UNKNOWN_STATUS;
        public static int ICN_PROJECT_OK;
        public static int ICN_PROJECT_LAYER_VIOLATION;
        public static int ICN_PROJECT_ORPHAN;

        public static int ICN_SRC_GROUP;
        public static int ICN_SRC_ITEM;
        public static int ICN_SRC_ITEM_EXTERNAL;
        public static int ICN_PROJECT_CORRUPT;

        public ProjectTreeController(SolutionBuilder builder, TreeView view, ViewFactory factory, Panel container, TabPage page, IReportManager channel)
            : base(builder, view, factory, container, page, channel)
        {
            builder.ProjectRetrivalStart += (s, args) =>
                {
                    SafeExecute(() =>
                    {
                        View.Cursor = Cursors.AppStarting;
                    });
                };


            builder.ProjectRetrivalDone += (s, rep) =>
                {
                    SafeExecute(() =>
                    {
                        PopulateProjects(rep);
                    });
                };

            builder.RegenerationDone += (s, rep) =>
                {
                    SafeExecute(() =>
                    {
                        View.Cursor = Cursors.Default;

                        //ReportManager.FlushRecords("GC");
                        //ReportManager.FlushRecords("NC");
                    });
                };

            builder.ProjectUpdated += (s, args) =>
                {
                    SafeExecute(() =>
                    {
                        AdjustOrphans(args.Instance);
                    });
                };
        }


        public void AdjustOrphans(Project incl)
        {
            var node = incl.Tag as TreeNode;
            if (node != null)
            {
                var icn = ICN_PROJECT_ORPHAN;

                if (incl.IsCorrupt)
                {
                    node.ImageIndex = ICN_PROJECT_CORRUPT;
                    node.SelectedImageIndex = ICN_PROJECT_CORRUPT;
                }
                else if (incl.Referrers[ReferrersIndexer.ReferenceTypes.Solution | ReferrersIndexer.ReferenceTypes.Project].ToList().Count == 0)
                {
                    node.ImageIndex = icn;
                    node.SelectedImageIndex = icn;
                }
                else
                {
                    if (incl.HasAmbigousGuid)
                    {
                        icn = ICN_PROJECT_LAYER_VIOLATION;
                        node.ImageIndex = icn;
                        node.SelectedImageIndex = icn;

                        //var fn = CodeRepository.RootCharacter + incl.FileInfo.FileName.ToRepositoryRelativePath(incl.Root.RootLocation.ToString());
                        //ReportManager.AppendRecord("GC", new OutputRecord("GC [" + incl.FileInfo.Guid.ToString().ToUpper() + "]: " + fn));
                    }
                    else if (incl.NameDuplicates.Count > 1)
                    {
                        icn = 35;
                        node.ImageIndex = icn;
                        node.SelectedImageIndex = icn;

                        //var fn = CodeRepository.RootCharacter + incl.FileInfo.FileName.ToRepositoryRelativePath(incl.Root.RootLocation.ToString());
                        //ReportManager.AppendRecord("NC", new OutputRecord("NC: " + fn));
                    }
                    else if (incl.RootLayer != null)
                    {
                        icn = ICN_PROJECT_OK;
                        node.ImageIndex = icn;
                        node.SelectedImageIndex = icn;
                    }
                }
            }
        }


        protected override MenuItem[] BuildMenuItems(TreeNode node)
        {
            if (node.Tag == null)
            {
                return new MenuItem[] { };
            }

            var menu = new MenuItem("Edit in " + EditorName);
            menu.Click += (s, args) =>
            {
                var n = node.Tag as VisualItem;
                if (n != null)
                {
                    ExecEdit(n.InnerInstance.TextData);

                    //var pi = n.InnerInstance as Project;
                    //if (pi != null)
                    //{
                    //    ExecEdit(pi.AbsolutePath);
                    //}
                }
            };

            return new MenuItem[] { menu };
        }



        public void PopulateProjects(CodeRepository rep)
        {
            try
            {
                View.BeginUpdate();
                View.Nodes.Clear();

                var cPlusNode = View.Nodes.Add("CPP", "C/C++ Projects", ICN_CPLUSPLUS, ICN_CPLUSPLUS);
                var cSharpNode = View.Nodes.Add("CS", "C# Projects", ICN_CSHARP, ICN_CSHARP);

                var pListNode = View.Nodes.Add("SRC", "Source files", ICN_SRC_GROUP, ICN_SRC_GROUP);

                var sortedProj = from elt in rep.AllProjects orderby elt.ToString() select elt;

                foreach (var project in sortedProj)
                {
                    var icn = ICN_PROJECT_UNKNOWN_STATUS;
                    TreeNode tn = null;
                    if (project.TypeKey == EntityTypes.CSharpProj)
                    {
                        tn = cSharpNode.Nodes.Add(project.ToString(), project.ToString(), icn, icn);
                    }
                    else
                    {
                        tn = cPlusNode.Nodes.Add(project.ToString(), project.ToString(), icn, icn);
                    }
                    tn.Tag = new VisualItem(project);
                    project.Tag = tn;
                }


                var sortedSrc = from elt in rep.SourceFiles orderby elt.Name select elt;
                foreach (var src in sortedSrc)
                {
                    var syntax = this.Builder.DeviceFactory.CreateSyntax();

                    var icn = ICN_SRC_ITEM;
                    var fn = string.Empty;
                    if (syntax.HasSameBase(src.Identity, rep.RootLocation.ToString()))
                    {
                        fn = CodeRepository.RootCharacter + src.Identity.ToRepositoryRelativePath(rep.RootLocation.ToString());

                        if (src.Name.Equals("assemblyinfo.cs", StringComparison.InvariantCultureIgnoreCase))
                        {
                            var printWarning = true;
                            var fl = src.Target.CompileInclusions;
                            foreach (var fi in fl)
                            {
                                if (fi.FileName.Equals("einassemblyinfo.cs", StringComparison.InvariantCultureIgnoreCase))
                                {
                                    printWarning = false;
                                    break;
                                }
                            }

                            if (printWarning)
                            {
                                ReportManager.WriteLine(fn);
                            }
                        }
                    }
                    else
                    {
                        fn = "[" + syntax.GetFileName(src.Identity) + "]";
                        icn = ICN_SRC_ITEM_EXTERNAL;
                    }

                    var tn = pListNode.Nodes.Add(fn, fn, icn, icn);
                    tn.Tag = new VisualItem(src);
                }
            }
            finally
            {
                View.EndUpdate();
            }
        }

    }
}

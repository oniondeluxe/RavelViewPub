using Odl.Tools.VisualStudio.Formatting;
using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    public class Project : DevEnvFile, ILinkedItem
    {
        private XmlDocument _document;
        private List<ProjectReference> _references;
        private List<ILinkingItem> _links;

        public CodeRepository Root { get; private set; }

        internal PropertyGroupSegment Header { get; private set; }

        internal IEnumerable<PropertyGroupSegment> AllPropertyGroupSegments
        {
            get
            {
                return _allPropertyGroupSegments;
            }
        }

        //public IList<AssemblyReferenceSegment> AssemblyReferenceSegments { get; private set; }

        public IList<Project> NameDuplicates { get; internal set; }

        public IList<Project> NameSuffixDuplicates { get; internal set; }

        public string SignificantName { get; internal set; }

        public IList<ProjectReference> ProjectReferences { get; private set; }

        public IList<AssemblyReference> AssemblyReferences { get; private set; }

        public List<CompileInclusion> CompileInclusions { get; private set; }

        private List<PropertyGroupSegment> _allPropertyGroupSegments;


        public virtual bool IsCorrupt
        {
            get
            {
                return false;
            }
        }


        public Guid ProjectGuid
        {
            get
            {
                //if (this.FileInfo.FileName == @"C:\Develop\EIN\ProductSrc\Main\Code\Backend\Applications\Trio.Present.Servers\prcalnot\prcalnot.vcxproj")
                //{
                //    int u = 9;
                //}

                return Header != null ? Header.ProjectGuid : Guid.Empty;
            }
            set
            {
                if (Header != null)
                {
                    Header.ProjectGuid = value;
                }
            }
        }


        public string RootNamespace
        {
            get
            {
                return Header != null ? Header.RootNamespace : string.Empty;
            }
            set
            {
                if (Header != null)
                {
                    Header.RootNamespace = value;
                }
            }
        }


        public string AssemblyName
        {
            get
            {
                return Header != null ? Header.AssemblyName : string.Empty;
            }
            set
            {
                if (Header != null)
                {
                    Header.AssemblyName = value;
                }
            }
        }


        protected Project(VSFileInfo input, CodeRepository rep, IPathSyntax syntax)
            : base(input, syntax)
        {
            ProjectReferences = new List<ProjectReference>();
            AssemblyReferences = new List<AssemblyReference>();
            CompileInclusions = new List<CompileInclusion>();
            NameDuplicates = new List<Project>();
            NameSuffixDuplicates = new List<Project>();
            _allPropertyGroupSegments = new List<PropertyGroupSegment>();
            Root = rep;
            _links = new List<ILinkingItem>();
        }


        public static Project ParseFromFile(VSFileInfo ifo, CodeRepository rep, IIoDeviceFactory factory)
        {
            var proj = new Project(ifo, rep, factory.CreateSyntax());
            try
            {
                proj.Populate(factory);
            }
            catch (System.Xml.XmlException ex)
            {
                return new CorruptProject(ifo, rep, factory.CreateSyntax(), ex);
            }

            return proj;
        }


        public void AddLink(ILinkingItem linker)
        {
            _links.Add(linker);
        }


        public override string ToString()
        {
            return FileInfo.ProjectName;
        }


        protected override FileFormatter GetFormatter(IIoDeviceFactory factory)
        {
            var fmt = new XmlFileFormatter<object>((doc) =>
                {
                    _document = doc;
                    ProcessDocument(doc);
                });

            return fmt;
        }


        public ProjectType ProjectType
        {
            get
            {
                return Root.ProjectTypes.GetFromExtension(this.TypeKey);
            }
        }


        private IList<ILinkingItem> Links
        {
            get
            {
                return _links;
            }
        }


        public ReferrersIndexer Referrers
        {
            get
            {
                return new ReferrersIndexer(_links, this);
            }
        }

        //public IEnumerable<IProjectReferrer> Referrers
        //{
        //    get
        //    {
        //        var uniqueHits = new Dictionary<string, IProjectReferrer>();

        //        foreach (var pref in _links)
        //        {
        //            foreach (var link in pref.Referrers)
        //            {
        //                var path = link.Owner.AbsolutePath.ToLower();
        //                if (!uniqueHits.ContainsKey(path))
        //                {
        //                    uniqueHits.Add(path, link);
        //                }
        //            }
        //        }

        //        return from elt in uniqueHits select elt.Value;
        //    }
        //}


        private void ProcessDocument(XmlDocument xml) //, string replaceNamespace, string replaceAssembly)
        {
            _references = new List<ProjectReference>();

            var doc = xml.DocumentElement;
            XmlSegment currentSegment = null;
            foreach (XmlNode cld in doc.ChildNodes)
            {
                if ((cld.Name == "PropertyGroup"))
                {
                    currentSegment = PropertyGroupSegment.ParseFromXml(cld);
                    if (currentSegment != null)
                    {
                        if (Header == null)
                        {
                            Header = currentSegment as PropertyGroupSegment;
                        }

                        _allPropertyGroupSegments.Add(currentSegment as PropertyGroupSegment);
                    }
                    else
                    {
                        currentSegment = new XmlSegment(cld);
                    }
                }
                else if ((cld.Name == "ItemGroup"))
                {
                    var seg = ItemGroupSegment.ParseFromXml(cld);
                    if (seg != null)
                    {
                        // Populate
                        if (seg.ProjectReferenceSegments.Count > 0)
                        {
                            foreach (var item in seg.ProjectReferenceSegments)
                            {
                                ProjectReferences.Add(new ProjectReference(item, this, this.PathSyntax));
                            }
                        }
                        if (seg.AssemblyReferenceSegments.Count > 0)
                        {
                            foreach (var item in seg.AssemblyReferenceSegments)
                            {
                                AssemblyReferences.Add(new AssemblyReference(item, this, this.PathSyntax));
                            }
                        }
                        if (seg.CompileInclusionSegments.Count > 0)
                        {
                            foreach (var item in seg.CompileInclusionSegments)
                            {
                                CompileInclusions.Add(new CompileInclusion(item, this, this.PathSyntax));
                            }
                        }

                        currentSegment = seg;
                    }
                    else
                    {
                        currentSegment = new XmlSegment(cld);
                    }
                }
                else
                {
                    currentSegment = new XmlSegment(cld);
                }

                if (currentSegment != null)
                {
                    AllSegments.Add(currentSegment);
                }
            }
        }


        public override void WriteToFile(TextWriter wrt)
        {
            _document.Save(wrt);
        }



        internal IList<IProjectReferrer> GetFlattenedReferences(CodeRepository source)
        {
            var tempList = new List<IProjectReferrer>();

            foreach (var item in this.ProjectReferences)
            {
                var proj = item.Resolve(source);
                //System.Diagnostics.Debug.Assert(proj != null);
                if (proj != null)
                {
                    var subList = proj.GetFlattenedReferences(source);
                    tempList.AddRange(subList);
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
                var ext = System.IO.Path.GetExtension(this.FileInfo.FileName);
                ext = ext.Substring(1, ext.Length - 1);
                return ext;
            }
        }


        public LayerDefinition RootLayer
        {
            get
            {
                var retVal = default(LayerDefinition);
                var pathElem = PathSyntax.GetLayerInPath(0, this.FileInfo.FileName, this.Root.RootLocation);
                if (!string.IsNullOrEmpty(pathElem))
                {
                    foreach (var layer in Root.LayerDefinitions)
                    {
                        if (layer.Name == pathElem)
                        {
                            return layer;
                        }
                    }
                }

                return retVal;
            }
        }


        public LayerDefinition Layer
        {
            get
            {
                var retVal = default(LayerDefinition);
                var pathElem = PathSyntax.GetLayerInPath(0, this.FileInfo.FileName, this.Root.RootLocation);

                if (!string.IsNullOrEmpty(pathElem))
                {
                    foreach (var layer in Root.LayerDefinitions)
                    {
                        var probe = layer.FindLayer(this.FileInfo.FileName, this.Root.RootLocation);
                        if (probe != null)
                        {
                            return probe;
                        }

                        //if (layer.Name == pathElem)
                        //{
                        //    return layer;
                        //}
                    }
                }

                return retVal;
            }
        }


        public bool HasAmbigousGuid
        {
            get
            {
                return Root.GetAllProjectsByGuid(ProjectGuid).ToList().Count > 1;
            }
        }
    }
}

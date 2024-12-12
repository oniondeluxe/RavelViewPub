using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Odl.Tools.VisualStudio.Formatting
{
    public class ItemGroupSegment : XmlSegment
    {
        //private const string PACKAGE_PATTERN = "packages";
        //private const string SOLDIR_PATTERN = @"$(SolutionDir)";


        private ItemGroupSegment(XmlNode node)
            : base(node)
        {
            AssemblyReferenceSegments = new List<AssemblyReferenceSegment>();
            ProjectReferenceSegments = new List<ProjectReferenceSegment>();
        }


        public IList<ProjectReferenceSegment> ProjectReferenceSegments { get; private set; }

        public IList<AssemblyReferenceSegment> AssemblyReferenceSegments { get; private set; }

        public IList<CompileInclusionSegment> CompileInclusionSegments { get; private set; }


        public static ItemGroupSegment ParseFromXml(XmlNode cld)
        {
            ItemGroupSegment result = null;
            List<AssemblyReferenceSegment> assyRefSegs = new List<AssemblyReferenceSegment>();
            List<ProjectReferenceSegment> projRefSegs = new List<ProjectReferenceSegment>();
            List<CompileInclusionSegment> includes = new List<CompileInclusionSegment>();

            foreach (XmlNode sub in cld.ChildNodes)
            {
                if (sub.Name == "Reference")
                {
                    var seg = AssemblyReferenceSegment.ParseFromXml(sub);
                    if (seg != null)
                    {
                        if (result == null)
                        {
                            result = new ItemGroupSegment(cld);
                        }

                        //var hintPath = seg.HintPath;
                        assyRefSegs.Add(seg);
                    }
                }
                else if (sub.Name == "ProjectReference")
                {
                    var seg = ProjectReferenceSegment.ParseFromXml(sub);
                    if (seg != null)
                    {
                        if (result == null)
                        {
                            result = new ItemGroupSegment(cld);
                        }

                        //var incl = seg.IncludePath;
                        //var pg = seg.ProjectGuid;
                        projRefSegs.Add(seg);
                    }
                }
                else if (sub.Name == "Compile")
                {
                    var seg = CompileInclusionSegment.ParseFromXml(sub);
                    if (seg != null)
                    {
                        if (result == null)
                        {
                            result = new ItemGroupSegment(cld);
                        }
                    }

                    includes.Add(seg);
                }
                //else if (sub.Name == "ClCompile")
                //{
                //    var seg = CompileInclusionSegment.ParseFromXml(sub);
                //    if (seg != null)
                //    {
                //        if (result == null)
                //        {
                //            result = new ItemGroupSegment(cld);
                //        }
                //    }

                //    includes.Add(seg);
                //}
            }
            if (result != null)
            {
                result.AssemblyReferenceSegments = assyRefSegs;
                result.ProjectReferenceSegments = projRefSegs;
                result.CompileInclusionSegments = includes;
            }

            return result;
        }

    }
}

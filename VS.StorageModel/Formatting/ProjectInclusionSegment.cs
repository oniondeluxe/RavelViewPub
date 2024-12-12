using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.Formatting
{
    public class ProjectInclusionSegment : FileSegment
    {
        public string Header { get; private set; }

        public VSFileInfo DataInSolutionFile { get; private set; }

        public IList<string> IntermediateLines { get; set; }


        private ProjectInclusionSegment(string header, VSFileInfo info)
        {
            Header = header;
            DataInSolutionFile = info;
        }



        public override void WriteData(TextWriter dest)
        {
            dest.WriteLine(Header);
            if (IntermediateLines != null)
            {
                foreach (var line in IntermediateLines)
                {
                    dest.WriteLine(line);
                }
            }
            dest.WriteLine("EndProject");
        }


        public static ProjectInclusionSegment ParseFromLine(IIoDeviceFactory factory, string line, string solutionFilePath, string rootPath, ProjectTypeRegistry reg)
        {
            solutionFilePath = factory.CreateSyntax().GetDirectoryName(solutionFilePath);

            var segments = line.Split(",".ToCharArray());
            if ((segments != null) && (segments.Length > 2))
            {
                var part1 = segments[0].Trim();
                var part2 = segments[1].Trim();
                var part3 = segments[2].Trim();

                var projectNameSegs = part1.Split("=".ToCharArray());
                var projectName = projectNameSegs[1].Trim().Trim("\"".ToCharArray());

                var fileName = part2.Trim("\"".ToCharArray());
                fileName = fileName.Trim("\"".ToCharArray());

                fileName = factory.CreateSyntax().Combine(solutionFilePath, fileName);
                //fileName = System.IO.Path.GetFullPath(fileName);                              
                fileName = factory.CreateSyntax().GetResolvedPath(fileName, rootPath);

                var guidPart = part3.Trim().Trim("\"".ToCharArray());
                var pGuid = Guid.Parse(guidPart);

                bool isMatching = false;
                foreach (var pat in (from elt in reg.Patterns[ProjectTypeRegistry.ProjectTypes.Project] select "." + elt))
                {
                    if (fileName.EndsWith(pat))
                    {
                        isMatching = true;
                        break;
                    }
                }

                if (isMatching)
                {
                   // System.Diagnostics.Debug.WriteLine(fileName);

                    return new ProjectInclusionSegment(line, new VSFileInfo { FileName = fileName, ProjectName = projectName, Guid = pGuid, RootPath = rootPath });
                }
            }

            return null;
        }
    }
}

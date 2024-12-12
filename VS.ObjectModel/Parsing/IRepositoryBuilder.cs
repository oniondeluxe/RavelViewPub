using Odl.Tools.VisualStudio.Diagnostics;
using Odl.Tools.VisualStudio.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary.Parsing
{
    [Flags]
    public enum BuilderOptions : uint
    {
        eNone = 0,
        eSolutions = 1,
        eProjects = 2,
        eHistory = 4
    }



    public interface IRepositoryBuilder
    {
        bool LoadLayerDefinitions(string path, CodeRepository rep);

        void LoadProjectTypes(string path, CodeRepository rep);

        void BuildStack(CodeRepository rep, BuilderOptions options, bool runAsync, string[] reportsToPrint, int? transactionId);

        void RepairNamespaces(IEnumerable<Project> selProjs, string newNamespace);

        event EventHandler<ReferenceUpdateArgument<NamespaceReferences>> NamespaceUpdated;
    }


    public interface ISolutionBuilderInternal
    {
        void EmitInclusionsProcessed(IEnumerable<ProjectInclusion> incl);

        void EmitInclusionProcessed(ProjectReference incl);

        void EmitProjectUpdate(Project incl);

        void EmitReferenceTargetsProcessed(Solution sol);

        IIoDeviceFactory DeviceFactory { get; }

        IReportManager ReportManager { get; }
    }
}

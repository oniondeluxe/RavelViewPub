using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio
{
    public enum LayerDependencyPolicies
    {
        Unrestricted,
        TargetsMustBeDefined
        //TargetMustBeDefinedByChild
    }


    public enum LayerDefinitionInheritance
    {
        Local,
        Inherited,
        InheritedLocked,
        Abstract
    }


    public enum LayerDependencyImpacts
    {
        Single,
        SubTree,
        LeavesOnly
    }


    public interface ILayer
    {
        bool IsAllowedToDependOn(ILayer target);
        LayerDependencyPolicies ConfiguredDependencyPolicy { get; }
        IEnumerable<ILayer> DependencyTargets { get; }
        string Path { get; }
        IEnumerable<ILayer> AllowedDependencies { get; }
        IEnumerable<ILayer> Children { get; }
    }
}

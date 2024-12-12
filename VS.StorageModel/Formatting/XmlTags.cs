using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.Formatting
{
    public static class XmlTags
    {
        public static class Dependencies
        {
            public const string XT_FROM = "From";
            public const string XT_TO = "To";

            public const string XT_IMPACT_KEY = "Impact";
            public const string XT_IMPACT_VAL_LOCAL = "Local";
            public const string XT_IMPACT_VAL_SUBTREE = "SubTree";
            public const string XT_IMPACT_VAL_LEAVES = "LeavesOnly";
        }


        public static class Layers
        {
            public const string XT_INHERITPOLICY_KEY = "Policy";
            public const string XT_INHERITPOLICY_VAL_INHERITED = "Inherit";
            public const string XT_INHERITPOLICY_VAL_INHERITEDLOCKED = "InheritedLocked";
            
            public const string XT_DEPENDENCIES_KEY = "Dependencies";
            public const string XT_DEPENDENCIES_VAL_UNRESTRICTED = "Unrestricted";
            public const string XT_DEPENDENCIES_VAL_EXPLICITONLY = "ExplicitOnly";
        }
    }
}

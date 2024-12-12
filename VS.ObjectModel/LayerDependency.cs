using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Odl.Tools.VisualStudio.Formatting;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    class LayerDependency
    {
        public LayerDependencyImpacts DependencyImpacts { get; private set; }

        public LayerDefinition LayerDefinition { get; private set; }

        public string Comment { get; private set; }


        public LayerDependency(LayerDefinition layer, LayerDependencyImpacts impacts, string comment)
        {
            LayerDefinition = layer;
            DependencyImpacts = impacts;
            Comment = comment;
        }


        public static LayerDependencyImpacts Parse(string inp)
        {
            if (string.IsNullOrEmpty(inp))
            {
                return LayerDependencyImpacts.Single;
            }
            else if (inp.Equals(XmlTags.Dependencies.XT_IMPACT_VAL_LOCAL, StringComparison.InvariantCultureIgnoreCase))
            {
                return LayerDependencyImpacts.Single;
            }
            else if (inp.Equals(XmlTags.Dependencies.XT_IMPACT_VAL_SUBTREE, StringComparison.InvariantCultureIgnoreCase))
            {
                return LayerDependencyImpacts.SubTree;
            }
            else if (inp.Equals(XmlTags.Dependencies.XT_IMPACT_VAL_LEAVES, StringComparison.InvariantCultureIgnoreCase))
            {
                return LayerDependencyImpacts.LeavesOnly;
            }
            else
            {
                throw new ArgumentOutOfRangeException();
            }
        }
    }
}

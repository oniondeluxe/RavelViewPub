using Odl.Tools.VisualStudio.IO;
using Odl.Tools.VisualStudio.Formatting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Odl.Tools.VisualStudio.ObjectLibrary
{
    public class LayerDefinition : DevEnvItem, ILayer
    {
        public const string XML_TAG_DEPENDENCIESCOLL = "Dependencies";
        public const string XML_TAG_DEPENDENCY = "Dependency";
        public const string XML_TAG_SUFFIXCOLL = "Suffixes";
        public const string XML_TAG_SUFFIX = "Suffix";
        public const string XML_TAG_LAYERSCOLL = "Layers";
        public const string XML_TAG_LAYER = "Layer";
        public const string XML_TAG_LAYER_NAME = "Name";

        public string Name { get; private set; }

        public LayerDependencyPolicies ConfiguredDependencyPolicy { get; private set; }

        public LayerDefinitionInheritance ConfiguredInheritance { get; private set; }


        public LayerRules Rules { get; private set; }

        public CodeRepository Owner { get; private set; }

        public LayerDefinition Parent { get; private set; }

        private List<LayerDefinition> _subLayers;
        private List<LayerDependency> _dependencyTargets;


        public LayerDefinition(string name, CodeRepository owner, IPathSyntax syntax, LayerDefinition parent, LayerRules rules)
            : base(syntax)
        {
            Rules = rules;
            Parent = parent;
            Name = name;
            Owner = owner;
            _subLayers = new List<LayerDefinition>();
            _dependencyTargets = new List<LayerDependency>();
        }


        public LayerDependencyPolicies EffectiveDependencyPolicy
        {
            get
            {
                var descs = new List<LayerDefinition>();
                descs.AddRange(Descendants);
                descs.Reverse();

                // Determine the policy. Is layer rules required for instance, or can we allow anything?
                var pol = GetEffectivePolicy(descs);
                return pol;

                //return GetEffectivePolicy(new LayerDefinition[] { this });
            }
        }


        public IEnumerable<ILayer> EffectiveDependencyTargets
        {
            get
            {
                var descs = new List<LayerDefinition>();
                descs.AddRange(Descendants);
                descs.Reverse();

                // Which targets are included?
                var targets = GetPossibleTargets(descs);
                return targets;
            }
        }


        IEnumerable<ILayer> ILayer.DependencyTargets
        {
            get
            {
                return from elt in _dependencyTargets select elt.LayerDefinition;
            }
        }


        public LayerDefinition(string name, CodeRepository owner, IPathSyntax syntax, LayerRules rules)
            : this(name, owner, syntax, null, rules)
        {
        }



        public IEnumerable<LayerDefinition> Descendants
        {
            get
            {
                var res = new List<LayerDefinition>();
                res.Add(this);
                if (Parent != null)
                {
                    res.AddRange(Parent.Descendants);
                }

                return res;
            }
        }


        public void AddAllowDependencyTo(LayerDefinition toItem, LayerDependencyImpacts imp, string comment)
        {
            _dependencyTargets.Add(new LayerDependency(toItem, imp, comment));
        }


        public IEnumerable<LayerDefinition> DependencyTargets
        {
            get
            {
                var targets = GetDependencyTargets();
                var dict = new Dictionary<string, LayerDefinition>();
                foreach (var targ in targets)
                {
                    if (!dict.ContainsKey(targ.Path))
                    {
                        dict.Add(targ.Path, targ);
                    }
                }

                return from elt in dict select elt.Value;
            }
        }


        private IEnumerable<LayerDefinition> GetDependencyTargets()
        {
            var coll = new List<LayerDefinition>();
            if (Parent != null)
            {
                coll.AddRange(Parent.GetDependencyTargets());
            }

            coll.AddRange(from elt in _dependencyTargets select elt.LayerDefinition);
            return coll;
        }


        public IEnumerable<Project> StrictMembers
        {
            get
            {
                foreach (var project in Owner.AllProjects)
                {
                    if (project.Layer == this)
                    {
                        yield return project;
                    }
                }
            }
        }


        public IEnumerable<Project> AllMembers
        {
            get
            {
                foreach (var project in Owner.AllProjects)
                {
                    var projDescList = new List<LayerDefinition>();
                    if (project.Layer != null)
                    {
                        projDescList.AddRange(project.Layer.Descendants);
                    }
                    projDescList.Reverse();

                    var myDescList = this.Descendants.ToList();
                    myDescList.Reverse();

                    bool isIncluded = true;
                    for (int i = 0; i < myDescList.Count; i++)
                    {
                        LayerDefinition projItem = null;
                        if (i < projDescList.Count)
                        {
                            projItem = projDescList[i];
                        }
                        var layerItem = myDescList[i];
                        if (projItem != layerItem)
                        {
                            isIncluded = false;
                        }
                    }
                    if (isIncluded)
                    {
                        yield return project;
                    }
                }
            }
        }


        public IEnumerable<LayerDefinition> SubLayers
        {
            get
            {
                return _subLayers;
            }
        }


        public string Path
        {
            get
            {
                return GetPath();
            }
        }


        public override string ToString()
        {
            return Name;
        }


        private string GetPath()
        {
            var sb = new StringBuilder();
            if (Parent != null)
            {
                sb.Append(Parent.GetPath() + "/");
            }

            sb.Append(Name);

            return sb.ToString();
        }


        public static LayerDefinition CreateFromXmlNode(XmlNode cld, CodeRepository owner, IPathSyntax syntax, LayerDefinition parent, LayerRules rules)
        {
            var lName = cld.Attributes[XML_TAG_LAYER_NAME];
            if (lName != null)
            {
                var lr = new LayerDefinition(lName.Value, owner, syntax, parent, rules);
                lr.ConfiguredDependencyPolicy = ParseDependencies(cld);
                lr.ConfiguredInheritance = ParseInheritancePolicies(cld);

                return lr;
            }

            return null;
        }


        private static LayerDependencyPolicies ParseDependencies(XmlNode cld)
        {
            var strict = cld.Attributes[XmlTags.Layers.XT_DEPENDENCIES_KEY];
            if (strict != null)
            {
                if (strict.Value == XmlTags.Layers.XT_DEPENDENCIES_VAL_EXPLICITONLY)
                {
                    return LayerDependencyPolicies.TargetsMustBeDefined;
                }
                else if (strict.Value == XmlTags.Layers.XT_DEPENDENCIES_VAL_UNRESTRICTED)
                {
                    return LayerDependencyPolicies.Unrestricted;
                }
            }

            return LayerDependencyPolicies.Unrestricted;
        }


        private static LayerDefinitionInheritance ParseInheritancePolicies(XmlNode cld)
        {
            var strict = cld.Attributes[XmlTags.Layers.XT_INHERITPOLICY_KEY];
            if (strict != null)
            {
                if (strict.Value == XmlTags.Layers.XT_INHERITPOLICY_VAL_INHERITED)
                {
                    return LayerDefinitionInheritance.Inherited;
                }
                else if (strict.Value == XmlTags.Layers.XT_INHERITPOLICY_VAL_INHERITEDLOCKED)
                {
                    return LayerDefinitionInheritance.InheritedLocked;
                }
            }

            return LayerDefinitionInheritance.Local;
        }


        public void PopulateSubLayers(XmlNode root, Dictionary<string, LayerDefinition> dict)
        {
            foreach (XmlNode node in root.ChildNodes)
            {
                if ((node.Name == XML_TAG_LAYERSCOLL))
                {
                    foreach (XmlNode cld in node.ChildNodes)
                    {
                        if ((cld.Name == XML_TAG_LAYER))
                        {
                            var lDef = LayerDefinition.CreateFromXmlNode(cld, this.Owner, PathSyntax, this, this.Rules);
                            if (lDef != null)
                            {
                                var key = lDef.Path.Replace("/", ".");
                                if (!dict.ContainsKey(key))
                                {
                                    _subLayers.Add(lDef);
                                    lDef.PopulateSubLayers(cld, dict);

                                    dict.Add(key, lDef);
                                }
                            }
                        }
                    }
                }
            }
        }


        public LayerDefinition FindLayer(string projectFileName, IUri root)
        {
            // --- Find an override: Ie should we look upwards? 
            //     [$/ ... /Code/Shared] should start from [$/ ... /Code]
            var rules = this.Rules.BasePath;

            var res = FindLayer(projectFileName, root, 0);
            //if (res != null)
            //{
            //    int u = 9;
            //}
            return res;
        }



        private LayerDefinition FindLayer(string projectFileName, IUri root, int level)
        {
            //if (projectFileName == @"C:\Develop\EIN\ProductSrc\Main\Code\Shared\AppServices\Logging.Windows\Shared.AppServices.Logging.Windows.csproj")
            //{
            //    int u = 9;
            //}

            var pathElem = PathSyntax.GetLayerInPath(level, projectFileName, root);
            if (this.Name == pathElem)
            {
                foreach (var sub in SubLayers)
                {
                    var found = sub.FindLayer(projectFileName, root, level + 1);
                    if (found != null)
                    {
                        return found;
                    }
                }

                return this;
            }

            return null;
        }



        private static LayerDependencyPolicies GetEffectivePolicy(IList<LayerDefinition> descs)
        {
            LayerDependencyPolicies current = LayerDependencyPolicies.Unrestricted;
            foreach (var item in descs)
            {
                // Continue until we find a locked node
                if (item.ConfiguredInheritance == LayerDefinitionInheritance.Inherited)
                {
                    current = item.ConfiguredDependencyPolicy;
                }
                else if (item.ConfiguredInheritance == LayerDefinitionInheritance.InheritedLocked)
                {
                    current = item.ConfiguredDependencyPolicy;
                    break;
                }
            }


            return current;
        }


        private IEnumerable<ILayer> GetTargets()
        {
            var res = new List<ILayer>();

            foreach (var targ in _dependencyTargets)
            {
                if (targ.DependencyImpacts == LayerDependencyImpacts.Single)
                {
                    res.Add(targ.LayerDefinition);
                }
                else if (targ.DependencyImpacts == LayerDependencyImpacts.SubTree)
                {
                    res.AddRange(targ.LayerDefinition.Children);
                    res.Add(targ.LayerDefinition);
                }
                else if (targ.DependencyImpacts == LayerDependencyImpacts.LeavesOnly)
                {
                    res.AddRange(targ.LayerDefinition.GetLeaves());
                }
            }

            return res;
        }




        private static IEnumerable<ILayer> GetPossibleTargets(IList<LayerDefinition> descs)
        {
            var res = new List<ILayer>();

            foreach (var item in descs)
            {
                res.AddRange(item.GetTargets());
            }

            // TODO: Make unique
            return res;
        }



        private IEnumerable<ILayer> GetLeaves()
        {
            var res = new List<ILayer>();
            if (_subLayers.Count == 0)
            {
                res.Add(this);
            }
            else
            {
                foreach (var item in _subLayers)
                {
                    res.AddRange(item.GetLeaves());
                }
            }

            return res;
        }



        public bool IsAllowedToDependOn(ILayer target)
        {
            if (target == null)
            {
                return true;
            }

            var thisName = this.Path.ToString();
            var thatName = target.Path.ToString();

            var descs = new List<LayerDefinition>();
            descs.AddRange(Descendants);
            descs.Reverse();

            // Determine the policy. Is layer rules required for instance, or can we allow anything?
            var pol = GetEffectivePolicy(descs);
            if (pol == LayerDependencyPolicies.Unrestricted)
            {
                return true;
            }

            // Which targets are included?
            var targets = GetPossibleTargets(descs);
            foreach (var targ in targets)
            {
                if (targ == target)
                {
                    return true;
                }
            }

            return false;
        }


        public IEnumerable<ILayer> AllowedDependencies
        {
            get
            {
                return GetAllowedDependencies();
            }
        }


        public IEnumerable<ILayer> Children
        {
            get
            {
                return GetChildren();
            }
        }


        // Returns the condensed list of all nodes that we are allwoed to go to from this node.
        private IEnumerable<ILayer> GetAllowedDependencies()
        {
            yield break;
        }


        private IEnumerable<ILayer> GetChildren()
        {
            var res = new List<ILayer>();
            foreach (var item in _subLayers)
            {
                res.Add(item);
                res.AddRange(item.GetChildren());
            }

            return res;
        }
    }
}

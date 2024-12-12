using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Odl.Tools.VisualStudio.Formatting
{
    public class CompileInclusionSegment : XmlSegment
    {
        public string Include { get; private set; }


        private CompileInclusionSegment(XmlNode node, string include)
            : base(node)
        {
            Include = include;
        }


        public static CompileInclusionSegment ParseFromXml(XmlNode sub)
        {
            CompileInclusionSegment result = null;

            var attrib = sub.Attributes["Include"];
            if (attrib != null)
            {
                result = new CompileInclusionSegment(sub, attrib.Value);
            }

            return result;
        }


        public override string ToString()
        {
            return Include;
        }

    }
}

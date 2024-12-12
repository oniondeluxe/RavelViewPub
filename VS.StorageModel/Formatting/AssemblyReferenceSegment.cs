using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Odl.Tools.VisualStudio.Formatting
{
    public class AssemblyReferenceSegment : XmlSegment
    {
        private AssemblyReferenceSegment(XmlNode node)
            : base(node)
        {

        }


        public override string ToString()
        {
            var s = this.IncludePath;
            if (!string.IsNullOrEmpty(s))
            {
                var elems = s.Split(",".ToCharArray());
                if ((elems != null) && (elems.Length > 0))
                {
                    return elems[0];
                }
            }

            return base.ToString();
        }


        public string HintPath
        {
            get
            {
                return GetNodeValue("HintPath");
            }
            set
            {
                SetNodeValue("HintPath", value);
            }
        }


        public string IncludePath
        {
            get
            {
                return GetAttribValue("Include");
            }
            set
            {
                SetAttribValue("Include", value);
            }
        }


        public string VersionString
        {
            get
            {
                if (IncludePath != null)
                {
                    var segs = IncludePath.Split(", ".ToCharArray());
                    foreach (var seg in segs)
                    {
                        if (seg.StartsWith("Version"))
                        {
                            var parts = seg.Split("=".ToCharArray());
                            if((parts != null) && (parts.Length > 1))
                            {
                                return parts[1];
                            }
                        }
                    }
                }

                return string.Empty;
            }
        }



        public static AssemblyReferenceSegment ParseFromXml(XmlNode cld)
        {
            if (cld.ChildNodes.Count > 0)
            {
                return new AssemblyReferenceSegment(cld);
            }

            return null;
        }
    }
}

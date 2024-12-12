using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Odl.Tools.VisualStudio.Formatting
{
    public class PropertyGroupSegment : XmlSegment
    {
        //XmlDocument _doc;

        private PropertyGroupSegment(XmlNode node) //, XmlDocument doc)
            : base(node)
        {
            //  _doc = doc;
        }             


        public string RootNamespace
        {
            get
            {
                return GetNodeValue("RootNamespace");               
            }
            set
            {
                SetNodeValue("RootNamespace", value);
            }
        }


        public string AssemblyName
        {
            get
            {
                return GetNodeValue("AssemblyName");
            }
            set
            {
                SetNodeValue("AssemblyName", value);
            }
        }

        
        public string OutputType
        {
            get
            {
                return GetNodeValue("OutputType");
            }
        }


        public Guid ProjectGuid
        {
            get
            {
                var s = GetNodeValue("ProjectGuid");
                if (!string.IsNullOrEmpty(s))
                {
                    return Guid.Parse(s);
                }
                else
                {
                    return Guid.Empty;
                }
            }
            set
            {
                System.Diagnostics.Debug.Assert(false);
            }
        }


        public static PropertyGroupSegment ParseFromXml(XmlNode cld) //, XmlDocument doc)
        {
            if (cld.Attributes.Count == 0)
            {               
                var seg = new PropertyGroupSegment(cld);
                //System.Diagnostics.Debug.WriteLine(seg.AssemblyName);
                //seg.AssemblyName = "KALLE";
                return seg;
            }
            else
            {
                var attr = cld.Attributes["Label"];
                if(attr != null)
                {
                    if (attr.Value == "Globals")
                    {
                        var seg = new PropertyGroupSegment(cld);
                        return seg;
                    }
                }

                return null; // new XmlSegment(cld);
            }
        }
    }
}

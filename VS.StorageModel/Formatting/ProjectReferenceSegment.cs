using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Odl.Tools.VisualStudio.Formatting
{
    public class ProjectReferenceSegment : XmlSegment
    {
        private ProjectReferenceSegment(XmlNode node)
            : base(node)
        {

        }


        public override string ToString()
        {
            return ProjectName;
        }


        public Guid ProjectGuid
        {
            get
            {
                var s = GetNodeValue("Project");
                if(Guid.TryParse(s, out Guid value))
                {
                    return value;
                }

                return Guid.Empty;
            }
            set
            {
                SetNodeValue("Project", value.ToString());
            }
        }


        public string ProjectName
        {
            get
            {
                var name = GetNodeValue("Name");
                if(string.IsNullOrEmpty(name))
                {
                    var p = System.IO.Path.GetFileNameWithoutExtension(IncludePath);
                    //var p = System.IO.Path.GetFileName(IncludePath);
                    name = p;
                }

                return name;
            }
            set
            {
                SetNodeValue("Name", value);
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



        public static ProjectReferenceSegment ParseFromXml(XmlNode cld)
        {
            if (cld.ChildNodes.Count > 0)
            {
                return new ProjectReferenceSegment(cld);
            }

            return null;
        }
    }
   
}

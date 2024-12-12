using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Odl.Tools.VisualStudio.Formatting
{
    public class XmlSegment : FileSegment
    {
        public XmlNode XmlNode { get; private set; }

        public XmlSegment(XmlNode node)
        {
            XmlNode = node;
        }


        public override void WriteData(TextWriter dest)
        {
            
        }


        protected void SetNodeValue(string nodeName, string value)
        {
            var node = XmlNode[nodeName];
            if (node != null)
            {
                node.InnerText = value;
            }
        }


        protected string GetNodeValue(string val)
        {
            var node = XmlNode[val];
            if (node != null)
            {
                return node.InnerText;
            }
            else
            {
                return string.Empty;
            }

            //var nsm = new XmlNamespaceManager(_doc.NameTable);
            //nsm.AddNamespace("blaa", XmlNode.NamespaceURI);

            //var allList = XmlNode.SelectNodes("*");
            //var nodeList = XmlNode.SelectNodes("blaa:AssemblyName", nsm);

            //return XmlNode.SelectSingleNode("//AssemblyName").Name;
        }


        protected string GetAttribValue(string key)
        {
            var a = XmlNode.Attributes[key];
            if(a != null)
            {
                return a.Value;
            }
            else
            {
                return string.Empty;
            }
        }



        protected void SetAttribValue(string key, string value)
        {
            var a = XmlNode.Attributes[key];
            if (a != null)
            {
                a.Value = value;
            }            
        }
    }
}

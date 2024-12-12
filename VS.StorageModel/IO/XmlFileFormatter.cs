using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Odl.Tools.VisualStudio.IO
{
    public class XmlFileFormatter<T> : FileFormatter<T>
    {
        Action<XmlDocument> _onProcess;

        public XmlFileFormatter(Action<XmlDocument> onProcess)
        {
            _onProcess = onProcess;
        }


        public override void ProcessInput(Stream str)
        {
            MemoryStream mst = new MemoryStream();
            str.CopyTo(mst);
            mst.Position = 0;

            var document = new XmlDocument();
            document.Load(mst);
            _onProcess(document);
        }
    }

}

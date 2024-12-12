using Odl.Tools.VisualStudio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.Presentation
{
    public class StdOutLogDevice : ILogDevice
    {

        public StdOutLogDevice()
        {

        }


        public void Close()
        {

        }


        public void WriteLine(string data)
        {
            Console.WriteLine(data);
        }
    }


    class OutFileLogDevice : ILogDevice
    {
        private System.IO.StreamWriter _file;

        public OutFileLogDevice(string path)
        {
            try
            {
                _file = new System.IO.StreamWriter(path, false);
            }
            catch
            {
                _file = null;
            }
        }


        public void Close()
        {
            if (_file != null)
            {
                _file.Flush();
                _file.Close();
            }
        }


        public void WriteLine(string data)
        {
            if (_file != null)
            {
                _file.WriteLine(data);
                _file.Flush();
            }
        }
    }
}

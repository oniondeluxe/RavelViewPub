using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Odl.Tools.VisualStudio.IO
{
    public abstract class FileFormatter
    {
        public abstract void ProcessInput(Stream str);
    }


    public class FileFormatter<T> : FileFormatter
    {
        public T Data { get; protected set; }

        public virtual void PrepareInput() { }

        public virtual void FinishInput() { }

        //    public virtual void RunInputLine(string line) { }


        public virtual void RunInputLine(string line)
        {
            OnRunInputLine(line, Data);
        }


        public virtual void OnRunInputLine(string line, T data)
        {

        }


        public override void ProcessInput(Stream str)
        {
            PrepareInput();

            try
            {
                MemoryStream mst = new MemoryStream();
                str.CopyTo(mst);
                mst.Position = 0;
                var sr = new StreamReader(mst);
                var p = sr.Peek();
                while (sr.Peek() >= 0)
                {
                    var line = sr.ReadLine();
                    this.RunInputLine(line);
                    //Console.WriteLine(sr.ReadLine());
                }
            }
            finally
            {
                FinishInput();
            }

            //byte[] content = mst.ToArray();

            ////var us = System.Text.Encoding.Unicode.GetString(content);
            //var ds = System.Text.Encoding.Default.GetString(content);
        }
    }







}

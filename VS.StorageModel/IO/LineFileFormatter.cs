using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.IO
{
    public class LineFileFormatter<T> : FileFormatter<T>
    {
        Action<string, T> _onEachLine;
        Func<T> _onPrepare;
        Action<T> _onFinish;

        public LineFileFormatter(Func<T> onPrepare, Action<string, T> onEachLine, Action<T> onFinish)
        {
            _onEachLine = onEachLine;
            _onPrepare = onPrepare;
            _onFinish = onFinish;
        }


        public override void OnRunInputLine(string line, T data)
        {
            _onEachLine(line, data);
        }


        public override void PrepareInput()
        {
            Data = _onPrepare();
        }


        public override void FinishInput()
        {
            _onFinish(Data);
        }
    }
}

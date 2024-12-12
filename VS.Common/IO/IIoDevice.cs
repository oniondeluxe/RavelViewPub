using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.IO
{
    public sealed class IoArgument
    {
        public string ProjName { get; set; }
        public string FullName { get; set; }
        public string DirectoryName { get; set; }

        public long Revision { get; set; }
        public DateTime RevisionDate { get; set; }
        public string Author { get; set; }

        public IList<string> ChangedPaths { get; set; }

        public int NumExternalItems { get; set; }
    }


    public sealed class IoOptions
    {
        public string[] Patterns { get; set; }
        public string[] ExcludePatterns { get; set; }
        public string[] ExcludeDirectories { get; set; }
        public bool IncludeExecutables { get; set; }
    }



    public interface IIoDevice
    {
        string Title { get; }

        bool IsWritable { get; }

        void Search(IUri path, IoOptions opts, Action<IoArgument> onItemRetrieve);

        void GetHistory(IUri path, Action<IoArgument> onItemRetrieve, TimeSpan diff, int? transactionId);

        Stream LoadReadStream(string path);

        StreamWriter CreateStreamWriter(string path);
    }
}



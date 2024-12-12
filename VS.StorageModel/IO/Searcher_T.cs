using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Odl.Tools.VisualStudio.IO
{
    public abstract class Searcher<Result> : Searcher //<TDeviceType>
        where Result : VSFileInfo, new()
    //   where TDeviceType : IIoDevice
    {
        public event Action<Result> InfoFound;

        public IUri Path { get; private set; }

        public ProjectTypeRegistry ProjectTypes { get; private set; }

        public IIoDevice IoDevice { get; private set; }


        public Searcher(IUri path, IIoDevice device, ProjectTypeRegistry projectTypes)
        {
            ProjectTypes = projectTypes;
            Path = path;
            IoDevice = device;
        }


        public void Search(bool includeExecutables)
        {
            Search(null, null, includeExecutables);
        }


        public void Search(string[] excludeDirectories)
        {
            Search(null, excludeDirectories, true);
        }


        public void Search(string[] excludeDirectories, bool includeExecutables)
        {
            Search(null, excludeDirectories, includeExecutables);
        }


        public void Search(string[] excludePatterns, string[] excludeDirectories, bool includeExecutables)
        {
            var args = new IoOptions
            {
                Patterns = this.Patterns,
                ExcludeDirectories = excludeDirectories,
                ExcludePatterns = excludePatterns,
                IncludeExecutables = includeExecutables
            };

            IoDevice.Search(Path, args, (item) =>
                {
                    if (InfoFound != null)
                    {
                        if (!PathContainsIgnoreParts(item.DirectoryName))
                        {
                            var pInfo = new Result();
                            pInfo.ProjectName = item.ProjName;
                            pInfo.FileName = item.FullName;
                            pInfo.RelativeDirectory = SeparateRelativePath(item.FullName, Path.ToString());
                            pInfo.RootPath = Path.ToString();

                            // Emit result
                            InfoFound(pInfo);
                        }
                    }
                });
        }


        public void GetHistory(TimeSpan diff, int? transactionId)
        {
            IoDevice.GetHistory(Path, (item) =>
            {
                if (InfoFound != null)
                {
                    var args = new Result();
                    args.Author = item.Author;
                    args.Revision = item.Revision;
                    args.RevisionDate = item.RevisionDate;
                    args.Elements = item.ChangedPaths;
                    args.NumExternalItems = item.NumExternalItems;
                    args.RootPath = Path.ToString();

                    InfoFound(args);
                }
            }, diff, transactionId);
        }


        private bool PathContainsIgnoreParts(string path)
        {
            var p = System.IO.Path.GetPathRoot(path);
            p = path.TrimStart(p.ToCharArray());
            foreach (var item in p.Split(System.IO.Path.DirectorySeparatorChar))
            {
                foreach (var igp in this.DirectoryIgnorePatterns)
                {
                    // --- TODO: Improve
                    var testPat = igp.TrimStart("*".ToCharArray());
                    if (item.EndsWith(testPat))
                    {
                        return true;
                    }
                }
            }

            return false;
        }


        protected void EmitInfoFound(Result res)
        {
            if (InfoFound != null)
            {
                InfoFound(res);
            }
        }


        protected abstract string[] Patterns
        {
            get;
        }


        protected static string GetRightPartOfPath(string path, string startAfterPart)
        {
            // use the correct separator for the environment
            var pathParts = path.Split(System.IO.Path.DirectorySeparatorChar);

            // this assumes a case sensitive check. If you don't want this, you may want to loop through the pathParts looking
            // for your "startAfterPath" with a StringComparison.OrdinalIgnoreCase check instead
            int startAfter = Array.IndexOf(pathParts, startAfterPart);

            if (startAfter == -1)
            {
                // path path not found
                return null;
            }

            // try and work out if last part was a directory - if not, drop the last part as we don't want the filename
            var lastPartWasDirectory = pathParts[pathParts.Length - 1].EndsWith(System.IO.Path.DirectorySeparatorChar.ToString());
            return string.Join(
                System.IO.Path.DirectorySeparatorChar.ToString(),
                pathParts, startAfter,
                pathParts.Length - startAfter - (lastPartWasDirectory ? 0 : 1));
        }


        protected bool IsSkipThisDirectory(string dir, string fullPath)
        {
            var localPath = System.IO.Path.Combine(Path.ToString(), dir);
            if (localPath.Length > fullPath.Length)
            {
                return false;
            }

            var compareThese = fullPath.Substring(0, localPath.Length);
            if (compareThese.Equals(localPath, StringComparison.InvariantCultureIgnoreCase))
            {
                return true;
            }

            return false;
        }

    }
}

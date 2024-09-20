using System.Linq;

namespace Utils
{
    public static class DirectoryUtils
    {
        public static void GrantDirectoryExistence(string dirPath)
        {
            if (Directory.Exists(dirPath))
                return;
            
            var pathSplit = dirPath.Split(Path.DirectorySeparatorChar, StringSplitOptions.None);

            //var parentDirPath = string.Join(Path.DirectorySeparatorChar, pathSplit.Where((v, i) => i != pathSplit.Length - 1));
            
            var parentDirPath = pathSplit.Where((v, i) => i != pathSplit.Length - 1)
                .Aggregate(string.Empty, Path.Combine);

            GrantDirectoryExistence(parentDirPath);

            Directory.CreateDirectory(dirPath);
        }
    }
}

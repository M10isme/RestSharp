using System.Reflection;

namespace Test.Core.Utils
{
    public static class FileUtils
    {
        public static string GetAbsolutePath(this string relativePath)
        {
            string? assemblyLocation = Assembly.GetExecutingAssembly().Location;
            string? directoryName = Path.GetDirectoryName(assemblyLocation);
            string directoryPath = Path.Combine(directoryName ?? string.Empty, relativePath);
            if (File.Exists(directoryPath))
            {
                return directoryPath;
            }
            return string.Empty;
        }

        public static string GetTextFromJsonFile(this string filePath)
        {
            string pathFile = filePath.GetAbsolutePath();
            return File.ReadAllText(pathFile);
        }
    }
}
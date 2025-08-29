using Newtonsoft.Json;

namespace Test.Core.Utils
{
    public static class JsonUtils
    {
        public static Dictionary<string, T> ReadJsonFile<T>(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"The file {filePath} was not found.");
            }
            var json = File.ReadAllText(filePath);
            var data = JsonConvert.DeserializeObject<Dictionary<string, T>>(json);
            return data ?? new Dictionary<string, T>();
        }

        public static string ReadJsonFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"The file {filePath} was not found.");
            }
            return File.ReadAllText(filePath);
        }
    }
}
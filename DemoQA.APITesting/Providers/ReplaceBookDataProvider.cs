using DemoQA.APITesting.Constants;
using DemoQA.Services.DTOs.RequestDTO;
using Test.Core.Utils;

namespace DemoQA.APITesting.Providers
{
    public static class ReplaceBookDataProvider
    {
        public static Dictionary<string, ReplaceBookFullRequestDTO> _replaceBookData = new Dictionary<string, ReplaceBookFullRequestDTO>();

        public static Dictionary<string, ReplaceBookFullRequestDTO> LoadReplaceBookData()
        {
            if (_replaceBookData.Count == 0)
            {
                string filePath = FileConstant.ReplaceBookDataFilePath.GetAbsolutePath();
                var jsonData = JsonUtils.ReadJsonFile<ReplaceBookFullRequestDTO>(filePath);
                _replaceBookData = jsonData;
            }
            return _replaceBookData;
        }

        public static void EnsureLoaded()
        {
            if (_replaceBookData == null || !_replaceBookData.Any())
                LoadReplaceBookData();
        }

        public static IEnumerable<ReplaceBookFullRequestDTO> GetReplaceBookData(string bookKey)
        {
            EnsureLoaded();
            foreach (var book in _replaceBookData)
            {
                if (book.Key.Equals(bookKey, StringComparison.OrdinalIgnoreCase))
                {
                    yield return book.Value;
                }
            }
        }

        public static IEnumerable<ReplaceBookFullRequestDTO> GetReplaceBook => GetReplaceBookData("ReplaceBookInCollection");
    }
}
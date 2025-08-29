using DemoQA.APITesting.Constants;
using DemoQA.Services.DTOs.RequestDTO;
using Test.Core.Utils;

namespace DemoQA.APITesting.Providers
{
    public static class DeleteBookDataProvider
    {
        public static Dictionary<string, DeleteBookRequestDTO> _deleteBookData = new Dictionary<string, DeleteBookRequestDTO>();

        public static Dictionary<string, DeleteBookRequestDTO> LoadDeleteBookData()
        {
            if (_deleteBookData.Count == 0)
            {
                string filePath = FileConstant.DeleteBookDataFilePath.GetAbsolutePath();
                var jsonData = JsonUtils.ReadJsonFile<DeleteBookRequestDTO>(filePath);
                _deleteBookData = jsonData;
            }
            return _deleteBookData;
        }

        public static void EnsureLoaded()
        {
            if (_deleteBookData == null || !_deleteBookData.Any())
                LoadDeleteBookData();
        }

        public static IEnumerable<DeleteBookRequestDTO> GetDeleteBookData(string bookKey)
        {
            EnsureLoaded();
            foreach (var book in _deleteBookData)
            {
                if (book.Key.Equals(bookKey, StringComparison.OrdinalIgnoreCase))
                {
                    yield return book.Value;
                }
            }
        }

        public static IEnumerable<DeleteBookRequestDTO> GetDeleteBook => GetDeleteBookData("DeleteBookFromCollection");
    }
}
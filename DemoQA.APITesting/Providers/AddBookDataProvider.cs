using DemoQA.APITesting.Constants;
using DemoQA.Services.DTOs.RequestDTO;
using Test.Core.Utils;

namespace DemoQA.APITesting.Providers
{
    public static class AddBookDataProvider
    {
        private static Dictionary<string, AddBookRequestDTO> _addBookData = new Dictionary<string, AddBookRequestDTO>();

        public static Dictionary<string, AddBookRequestDTO> LoadAddBookData()
        {
            if (_addBookData == null || !_addBookData.Any())
            {
                _addBookData = JsonUtils.ReadJsonFile<AddBookRequestDTO>(FileConstant.AddBookDataFilePath.GetAbsolutePath());
            }
            return _addBookData;
        }

        private static void EnsureLoaded()
        {
            if (_addBookData == null || !_addBookData.Any())
                LoadAddBookData();
        }

        public static IEnumerable<AddBookRequestDTO> GetAddBookData(string bookKey)
        {
            EnsureLoaded();
            foreach (var data in _addBookData)
            {
                if (data.Key.Equals(bookKey, StringComparison.OrdinalIgnoreCase))
                {
                    yield return data.Value;
                }
            }
        }

        public static IEnumerable<AddBookRequestDTO> GetAddBook => GetAddBookData("AddBookToCollection");
        // public static Dictionary<string, AddBookRequestDTO> _addBook = new Dictionary<string, AddBookRequestDTO>();
        // public static Dictionary<string, AddBookRequestDTO> LoadAddBookData()
        // {
        //     if (_addBook == null || !_addBook.Any())
        //         _addBook = JsonUtils.ReadJsonFile<AddBookRequestDTO>(FileConstant.AddBookDataFilePath.GetAbsolutePath());

        //     return _addBook;
        // }

        // public static IEnumerable<AddBookRequestDTO> GetAddBookDataByScenario(string scenario)
        // {
        //     foreach (var data in _addBook)
        //     {
        //         if (data.Key.Equals(scenario, StringComparison.OrdinalIgnoreCase))
        //         {
        //             yield return data.Value;
        //         }
        //     }
        // }
        // public static IEnumerable<AddBookRequestDTO> GetAddBook => GetAddBookDataByScenario("AddBookToCollection");
        // public static IEnumerable<TestCaseData> GetAddBookTest()
        // {
        //     yield return new TestCaseData(GetAddBookData("AddBookToCollection").First()).SetName("Add Book To Collection");
        // }
    }

}
using DemoQA.APITesting.Constants;
using DemoQA.Services.DTOs.ResponseDTO;
using Test.Core.Utils;

namespace DemoQA.APITesting.Providers
{
    public static class UserDataProvider
    {
        public static Dictionary<string, UserResponseDTO> _userData = new Dictionary<string, UserResponseDTO>();

        public static Dictionary<string, UserResponseDTO> LoadUserData()
        {
            if (_userData.Count == 0)
            {
                string filePath = FileConstant.UserDataFilePath.GetAbsolutePath();
                var jsonData = JsonUtils.ReadJsonFile<UserResponseDTO>(filePath);
                _userData = jsonData;
            }
            return _userData;
        }

        public static void EnsureLoaded()
        {
            if (_userData == null || !_userData.Any())
                LoadUserData();
        }

        public static IEnumerable<UserResponseDTO> GetUserData(string userId)
        {
            EnsureLoaded();
            foreach (var user in _userData)
            {
                if (user.Key.Equals(userId, StringComparison.OrdinalIgnoreCase))
                {
                    yield return user.Value;
                }
            }
        }

        public static IEnumerable<UserResponseDTO> GetDefaultUserData => GetUserData("931edfe1-0fde-4872-86d8-7ad071ede257");
    }
}
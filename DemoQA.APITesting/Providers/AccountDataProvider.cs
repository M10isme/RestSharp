using DemoQA.APITesting.Constants;
using DemoQA.APITesting.Models;
using Test.Core.Utils;
using System.Reflection;

namespace DemoQA.APITesting.Providers
{
    public class AccountDataProvider
    {
        private static Dictionary<string, Account> _accountData = new Dictionary<string, Account>();

        public static Dictionary<string, Account> LoadAccountData()
        {
            if (_accountData == null || !_accountData.Any())
            {
                _accountData = JsonUtils.ReadJsonFile<Account>(FileConstant.AccountDataFilePath.GetAbsolutePath());
            }
            return _accountData;
        }

        public static IEnumerable<Account> GetAccountData(string accountType)
        {
            foreach (var data in _accountData)
            {
                if (data.Key.Equals(accountType, StringComparison.OrdinalIgnoreCase))
                {
                    yield return data.Value;
                }
            }
        }

        public static IEnumerable<Account> GetDefaultAccountData() => GetAccountData("defaultAccount");
    }
}
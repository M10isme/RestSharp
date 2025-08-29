using AventStack.ExtentReports;
using DemoQA.APITesting.Constants;
using DemoQA.APITesting.Models;
using DemoQA.APITesting.Providers;
using DemoQA.Services.DTOs.RequestDTO;
using DemoQA.Services.Services;
using FluentAssertions;
using Test.Core.Shared;
using Test.Core.Utils;

namespace DemoQA.APITesting.Tests
{

    [TestFixture]
    public class ReplaceBookTest : BaseTest
    {
        [Test, TestCaseSource(typeof(ReplaceBookDataProvider), nameof(ReplaceBookDataProvider.GetReplaceBook))]
        public async Task ReplaceBookInCollectionSuccessfully(ReplaceBookFullRequestDTO replaceBookFullRequest)
        {
            Account account = AccountDataProvider.GetAccountData("defaultAccount").First();
            string userId = account.UserId;
            replaceBookFullRequest.UserId = userId;
            string newIsbn = replaceBookFullRequest.NewIsbn;
            string oldIsbn = replaceBookFullRequest.OldIsbn;
            string token = await GetToken(account);

            ReplaceBookRequestDTO replaceBookRequest = new ReplaceBookRequestDTO
            {
                UserId = userId,
                NewIsbn = newIsbn
            };

            await SetupReplaceBook(userId, oldIsbn, newIsbn, token);
            var response = await BookService.ReplaceBookInCollection(replaceBookRequest, oldIsbn, token);
            ExtentReportUtils.LogTestStep("Replace book in collection", Status.Info);

            response.VerifyStatusCodeOK();
            ExtentReportUtils.LogTestStep("Verify status code", Status.Info);

            response.Data!.Books.Should().NotBeNull().And.ContainSingle(book => book.Isbn == newIsbn);
            ExtentReportUtils.LogTestStep("Verify response data", Status.Info);
        }

        [Test, TestCaseSource(typeof(ReplaceBookDataProvider), nameof(ReplaceBookDataProvider.GetReplaceBook))]
        public async Task ReplaceBookWithInvalidUserId(ReplaceBookFullRequestDTO replaceBookFullRequest)
        {
            Account account = AccountDataProvider.GetAccountData("defaultAccount").First();
            string invalidUserId = "invalid-user-id";
            string oldIsbn = replaceBookFullRequest.OldIsbn;
            string newIsbn = replaceBookFullRequest.NewIsbn;
            string token = await GetToken(account);

            ReplaceBookRequestDTO replaceBookRequest = new ReplaceBookRequestDTO
            {
                UserId = invalidUserId,
                NewIsbn = newIsbn
            };

            var response = await BookService.ReplaceBookError(replaceBookRequest, oldIsbn, token);
            ExtentReportUtils.LogTestStep("Replace book in collection with invalid userId", Status.Info);

            response.VerifyStatusCodeUnauthorized();
            ExtentReportUtils.LogTestStep("Verify status code", Status.Info);

            response.Data!.Message.Should().Be(ErrorConstant.UserIdNotFoundMessage);
            ExtentReportUtils.LogTestStep("Verify error message", Status.Info);
        }

        [Test, TestCaseSource(typeof(ReplaceBookDataProvider), nameof(ReplaceBookDataProvider.GetReplaceBook))]
        public async Task ReplaceBookWithInvalidToken(ReplaceBookFullRequestDTO replaceBookFullRequest)
        {
            Account account = AccountDataProvider.GetAccountData("defaultAccount").First();
            string userId = account.UserId;
            string oldIsbn = replaceBookFullRequest.OldIsbn;
            string newIsbn = replaceBookFullRequest.NewIsbn;
            string token = "invalid-token";

            ReplaceBookRequestDTO replaceBookRequest = new ReplaceBookRequestDTO
            {
                UserId = userId,
                NewIsbn = newIsbn
            };

            var response = await BookService.ReplaceBookError(replaceBookRequest, oldIsbn, token);
            ExtentReportUtils.LogTestStep("Replace book in collection with invalid token", Status.Info);

            response.VerifyStatusCodeUnauthorized();
            ExtentReportUtils.LogTestStep("Verify status code", Status.Info);

            response.Data!.Message.Should().Be(ErrorConstant.UserUnauthorizedMessage);
            ExtentReportUtils.LogTestStep("Verify error message", Status.Info);
        }

        [TearDown]
        public async Task CleanUp()
        {
            await BookService.DeleteAvailableBook();
            ExtentReportUtils.LogTestStep("Clean up replace book test", Status.Info);
        }

        public async Task SetupReplaceBook(string userId, string oldIsbn, string newIsbn, string token)
        {
            ExtentReportUtils.LogTestStep("Add This Book To Collection", Status.Info);
            await BookService.AddBookToCollection(new AddBookRequestDTO
            {
                UserId = userId,
                CollectionOfIsbns = new List<CollectionOfIsbns>
                {
                    new CollectionOfIsbns { Isbn = oldIsbn }
                }

            }, token);
            BookService.StoreBookData(userId, newIsbn, token);

            ExtentReportUtils.LogTestStep("Delete New Book From Collection", Status.Info);
            await BookService.DeleteBookFromCollection(new DeleteBookRequestDTO
            {
                UserId = userId,
                Isbn = newIsbn
            }, token);
        }
    }
}
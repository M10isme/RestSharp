using AventStack.ExtentReports;
using DemoQA.APITesting.Constants;
using DemoQA.APITesting.Models;
using DemoQA.APITesting.Providers;
using DemoQA.Services.DTOs.RequestDTO;
using FluentAssertions;
using Test.Core.Utils;

namespace DemoQA.APITesting.Tests
{
    [TestFixture]
    public class DeleteBookTest : BaseTest
    {
        [Test, TestCaseSource(typeof(DeleteBookDataProvider), nameof(DeleteBookDataProvider.GetDeleteBook))]
        public async Task DeleteBookFromCollectionSuccessfully(DeleteBookRequestDTO deleteBookRequest)
        {
            Account account = AccountDataProvider.GetAccountData("defaultAccount").First();
            string userId = account.UserId;
            deleteBookRequest.UserId = userId;
            string isbn = deleteBookRequest.Isbn;
            string token = await GetToken(account);

            await BookService.AddBookToCollection(new AddBookRequestDTO
            {
                UserId = userId,
                CollectionOfIsbns = new List<CollectionOfIsbns>
                {
                    new CollectionOfIsbns { Isbn = isbn }
                }
            }, token);
            ExtentReportUtils.LogTestStep("Add book to collection if it does not exist");

            var response = await BookService.DeleteBookFromCollection(deleteBookRequest, token);
            ExtentReportUtils.LogTestStep("Delete book from collection", Status.Info);

            response.VerifyStatusCodeNoContent();
            ExtentReportUtils.LogTestStep("Verify status code", Status.Info);
        }

        [Test, TestCaseSource(typeof(DeleteBookDataProvider), nameof(DeleteBookDataProvider.GetDeleteBook))]
        public async Task DeleteBookWithInvalidUserId(DeleteBookRequestDTO deleteBookRequest)
        {
            string invalidUserId = "invalid-user-id";
            deleteBookRequest.UserId = invalidUserId;
            Account account = AccountDataProvider.GetAccountData("defaultAccount").First();
            string token = await GetToken(account);

            var response = await BookService.DeleteBookError(deleteBookRequest, token);
            ExtentReportUtils.LogTestStep("Delete book from collection with invalid userId", Status.Info);

            response.VerifyStatusCodeUnauthorized();
            ExtentReportUtils.LogTestStep("Verify status code", Status.Info);

            response.Data!.Message.Should().Be(ErrorConstant.UserIdNotFoundMessage);
            ExtentReportUtils.LogTestStep("Verify error message", Status.Info);
        }

        [Test, TestCaseSource(typeof(DeleteBookDataProvider), nameof(DeleteBookDataProvider.GetDeleteBook))]
        public async Task DeleteUnavailableBook(DeleteBookRequestDTO deleteBookRequest)
        {
            Account account = AccountDataProvider.GetAccountData("defaultAccount").First();
            string userId = account.UserId;
            string isbn = deleteBookRequest.Isbn;
            deleteBookRequest.UserId = userId;
            string token = await GetToken(account);

            var addBookRequest = new AddBookRequestDTO
            {
                UserId = userId,
                CollectionOfIsbns = new List<CollectionOfIsbns>
                {
                    new CollectionOfIsbns { Isbn = isbn }
                }
            };
            ExtentReportUtils.LogTestStep("Add book to collection if it does not exist");

            var firstResponse = await BookService.DeleteBookFromCollection(deleteBookRequest, token);
            ExtentReportUtils.LogTestStep("Delete book from collection", Status.Info);

            var secondResponse = await BookService.DeleteBookError(deleteBookRequest, token);
            ExtentReportUtils.LogTestStep("Delete unavailable book from collection", Status.Info);

            secondResponse.VerifyStatusCodeBadRequest();
            ExtentReportUtils.LogTestStep("Verify status code", Status.Info);

            secondResponse.Data!.Message.Should().Be(ErrorConstant.IsbnNotFoundMessage);
            ExtentReportUtils.LogTestStep("Verify error message", Status.Info);
        }

        [Test, TestCaseSource(typeof(DeleteBookDataProvider), nameof(DeleteBookDataProvider.GetDeleteBook))]
        public async Task DeleteBookWithInvalidToken(DeleteBookRequestDTO deleteBookRequest)
        {
            Account account = AccountDataProvider.GetAccountData("defaultAccount").First();
            string userId = account.UserId;
            string isbn = deleteBookRequest.Isbn;
            deleteBookRequest.UserId = userId;
            string invalidToken = "invalid-token";

            var response = await BookService.DeleteBookError(deleteBookRequest, invalidToken);
            ExtentReportUtils.LogTestStep("Delete book from collection with invalid token", Status.Info);

            response.VerifyStatusCodeUnauthorized();
            ExtentReportUtils.LogTestStep("Verify status code", Status.Info);

            response.Data!.Message.Should().Be(ErrorConstant.UserUnauthorizedMessage);
            ExtentReportUtils.LogTestStep("Verify error message", Status.Info);
        }
    }
}
using AventStack.ExtentReports;
using DemoQA.APITesting.Constants;
using DemoQA.APITesting.Models;
using DemoQA.APITesting.Providers;
using DemoQA.Services.DTOs.RequestDTO;
using DemoQA.Services.Services;
using FluentAssertions;
using Test.Core.Utils;

namespace DemoQA.APITesting.Tests
{
    [TestFixture]
    public class AddBookTest : BaseTest
    {
        [Test, TestCaseSource(typeof(AddBookDataProvider), nameof(AddBookDataProvider.GetAddBook))]
        public async Task AddBookToCollectionSuccessfully(AddBookRequestDTO addBookRequest)
        {
            Account account = AccountDataProvider.GetAccountData("defaultAccount").First();
            string userId = account.UserId;
            string isbn = addBookRequest.CollectionOfIsbns?.FirstOrDefault()?.Isbn ?? string.Empty;
            addBookRequest.UserId = userId;
            string token = await GetToken(account);

            await BookService.DeleteBookFromCollection(new DeleteBookRequestDTO
            {
                UserId = userId,
                Isbn = isbn
            }, token);
            ExtentReportUtils.LogTestStep("Delete book from collection if it exists");

            var response = await BookService.AddBookToCollection(addBookRequest, token);
            BookService.StoreBookData(userId, isbn, token);
            ExtentReportUtils.LogTestStep("Add book to collection", Status.Info);

            response.VerifyStatusCodeCreated();
            ExtentReportUtils.LogTestStep("Verify status code is 201", Status.Info);

            await response.VerifySchema(FileConstant.AddBookSchemaFilePath.GetAbsolutePath());
            ExtentReportUtils.LogTestStep("Verify response schema", Status.Info);

            response.Data!.Books.Should().NotBeNull().And.ContainSingle(CollectionOfIsbns => CollectionOfIsbns.Isbn == isbn);
            ExtentReportUtils.LogTestStep("Verify response data", Status.Info);
        }

        [Test, TestCaseSource(typeof(AddBookDataProvider), nameof(AddBookDataProvider.GetAddBook))]
        public async Task AddBookWithInvalidUserId(AddBookRequestDTO addBookRequest)
        {
            string invalidUserId = "invalid-user-id";
            string isbn = addBookRequest.CollectionOfIsbns?.FirstOrDefault()?.Isbn ?? string.Empty;
            addBookRequest.UserId = invalidUserId;
            Account account = AccountDataProvider.GetAccountData("defaultAccount").First();
            string token = await GetToken(account);

            var response = await BookService.AddBookError(addBookRequest, token);
            ExtentReportUtils.LogTestStep("Add book to collection with invalid userId", Status.Info);

            response.VerifyStatusCodeUnauthorized();
            ExtentReportUtils.LogTestStep("Verify status code", Status.Info);

            response.Data!.Message.Should().Be(ErrorConstant.UserIdNotFoundMessage);
            ExtentReportUtils.LogTestStep("Verify error message", Status.Info);
        }

        [Test, TestCaseSource(typeof(AddBookDataProvider), nameof(AddBookDataProvider.GetAddBook))]
        public async Task AddDuplicateBookToCollection(AddBookRequestDTO addBookRequest)
        {
            Account account = AccountDataProvider.GetAccountData("defaultAccount").First();
            string userId = account.UserId;
            string isbn = addBookRequest.CollectionOfIsbns?.FirstOrDefault()?.Isbn ?? string.Empty;
            addBookRequest.UserId = userId;
            string token = await GetToken(account);

            await BookService.DeleteBookFromCollection(new DeleteBookRequestDTO
            {
                UserId = userId,
                Isbn = isbn
            }, token);
            ExtentReportUtils.LogTestStep("Delete book from collection if it exists");

            var firstResponse = await BookService.AddBookToCollection(addBookRequest, token);
            BookService.StoreBookData(userId, isbn, token);
            firstResponse.VerifyStatusCodeCreated();
            ExtentReportUtils.LogTestStep("Add book to collection", Status.Info);

            var duplicateResponse = await BookService.AddBookError(addBookRequest, token);
            ExtentReportUtils.LogTestStep("Add duplicate book to collection", Status.Info);

            duplicateResponse.VerifyStatusCodeBadRequest();
            ExtentReportUtils.LogTestStep("Verify status code", Status.Info);

            duplicateResponse.Data!.Message.Should().Be(ErrorConstant.IsbnDuplicateMessage);
            ExtentReportUtils.LogTestStep("Verify error message", Status.Info);
        }

        [Test, TestCaseSource(typeof(AddBookDataProvider), nameof(AddBookDataProvider.GetAddBook))]
        public async Task AddBookWithInvalidToken(AddBookRequestDTO addBookRequest)
        {
            Account account = AccountDataProvider.GetAccountData("defaultAccount").First();
            string userId = account.UserId;
            string isbn = addBookRequest.CollectionOfIsbns?.FirstOrDefault()?.Isbn ?? string.Empty;
            addBookRequest.UserId = userId;
            string invalidToken = "invalid-token";

            var response = await BookService.AddBookError(addBookRequest, invalidToken);
            ExtentReportUtils.LogTestStep("Add book to collection with invalid token", Status.Info);

            response.VerifyStatusCodeUnauthorized();
            ExtentReportUtils.LogTestStep("Verify status code", Status.Info);

            response.Data!.Message.Should().Be(ErrorConstant.UserUnauthorizedMessage);
            ExtentReportUtils.LogTestStep("Verify error message", Status.Info);
        }

        [TearDown]
        public async Task AfterTest()
        {
            ExtentReportUtils.LogTestStep("Tear down: Clean up added book if exists", Status.Info);
            await BookService.DeleteAvailableBook();
        }
    }
}
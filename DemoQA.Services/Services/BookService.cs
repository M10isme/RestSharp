using DemoQA.Services.Constants;
using DemoQA.Services.DTOs.RequestDTO;
using DemoQA.Services.DTOs.ResponseDTO;
using RestSharp;
using Test.Core.API;
using Test.Core.Shared;

namespace DemoQA.Services.Services
{
    public class BookService
    {
        private readonly APIClient _apiClient;
        public BookService(APIClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<RestResponse<AddBookResponseDTO>> AddBookToCollection(AddBookRequestDTO addBookRequestDTO, string token)
        {
            return await _apiClient.CreateRequest(EndpointConstants.AddBookToCollection)
                        .AddHeader("Content-Type", "application/json")
                        .AddHeader("Accept", "application/json")
                        .AddAuthorizationHeader(token)
                        .AddBody(addBookRequestDTO)
                        .ExecutePostAsync<AddBookResponseDTO>();
        }

        public async Task<RestResponse<ErrorResponseDTO>> AddBookError(AddBookRequestDTO addBookRequestDTO, string token)
        {
            return await _apiClient.CreateRequest(EndpointConstants.AddBookToCollection)
                        .AddHeader("Content-Type", "application/json")
                        .AddHeader("Accept", "application/json")
                        .AddAuthorizationHeader(token)
                        .AddBody(addBookRequestDTO)
                        .ExecutePostAsync<ErrorResponseDTO>();
        }

        public async Task<RestResponse<DeleteBookResponseDTO>> DeleteBookFromCollection(DeleteBookRequestDTO deleteBookRequestDTO, string token)
        {
            return await _apiClient.CreateRequest(EndpointConstants.DeleteBookFromCollection)
                        .AddHeader("Content-Type", "application/json")
                        .AddHeader("Accept", "application/json")
                        .AddAuthorizationHeader(token)
                        .AddBody(deleteBookRequestDTO)
                        .ExecuteDeleteAsync<DeleteBookResponseDTO>();
        }

        public async Task<RestResponse<ErrorResponseDTO>> DeleteBookError(DeleteBookRequestDTO deleteBookRequestDTO, string token)
        {
            return await _apiClient.CreateRequest(EndpointConstants.DeleteBookFromCollection)
                        .AddHeader("Content-Type", "application/json")
                        .AddHeader("Accept", "application/json")
                        .AddAuthorizationHeader(token)
                        .AddBody(deleteBookRequestDTO)
                        .ExecuteDeleteAsync<ErrorResponseDTO>();
        }

        public async Task<RestResponse<UserResponseDTO>> ReplaceBookInCollection(ReplaceBookRequestDTO replaceBookRequest, string oldIsbn, string token)
        {
            return await _apiClient.CreateRequest(EndpointConstants.ReplaceBookInCollection.Replace("{ISBN}", oldIsbn))
                        .AddHeader("Content-Type", "application/json")
                        .AddHeader("Accept", "application/json")
                        .AddAuthorizationHeader(token)
                        .AddBody(replaceBookRequest)
                        .ExecutePutAsync<UserResponseDTO>();
        }

        public async Task<RestResponse<ErrorResponseDTO>> ReplaceBookError(ReplaceBookRequestDTO replaceBookRequest, string oldIsbn, string token)
        {
            return await _apiClient.CreateRequest(EndpointConstants.ReplaceBookInCollection.Replace("{ISBN}", oldIsbn))
                        .AddHeader("Content-Type", "application/json")
                        .AddHeader("Accept", "application/json")
                        .AddAuthorizationHeader(token)
                        .AddBody(replaceBookRequest)
                        .ExecutePutAsync<ErrorResponseDTO>();
        }

        public static void StoreBookData(string userId, string isbn, string token)
        {
            DataStorage.SetData("availableBook", true);
            DataStorage.SetData("userId", userId);
            DataStorage.SetData("isbn", isbn);
            DataStorage.SetData("token", token);
        }

        public async Task DeleteAvailableBook()
        {
            var availableBook = DataStorage.GetData("availableBook");
            if (availableBook != null && (bool)availableBook)
            {
                var userId = DataStorage.GetData("userId")?.ToString() ?? string.Empty;
                var isbn = DataStorage.GetData("isbn")?.ToString() ?? string.Empty;
                var token = DataStorage.GetData("token")?.ToString() ?? string.Empty;

                var deleteBookRequestDTO = new DeleteBookRequestDTO
                {
                    UserId = userId,
                    Isbn = isbn
                };

                var response = await DeleteBookFromCollection(deleteBookRequestDTO, token);
                if (response.IsSuccessful)
                {
                    DataStorage.SetData("availableBook", false);
                }
            }
        }
    }
}
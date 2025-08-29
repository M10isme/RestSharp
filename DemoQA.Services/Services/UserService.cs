using DemoQA.Services.Constants;
using DemoQA.Services.DTOs.RequestDTO;
using DemoQA.Services.DTOs.ResponseDTO;
using RestSharp;
using Test.Core.API;

namespace DemoQA.Services.Services
{
    public class UserService
    {
        private readonly APIClient _apiClient;
        public UserService(APIClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<RestResponse<TokenResponseDTO>> GenerateToken(AccountRequestDTO accountRequestDTO)
        {
            return await _apiClient.CreateRequest(EndpointConstants.GenerateToken)
                        .AddHeader("Content-Type", "application/json")
                        .AddHeader("Accept", "application/json")
                        .AddBody(accountRequestDTO)
                        .ExecutePostAsync<TokenResponseDTO>();
        }

        public async Task<RestResponse> RetryGenerateTokenAsync(AccountRequestDTO accountRequestDTO, int maxRetries = 3)
        {
            int attempt = 0;
            var response = new RestResponse();
            while (attempt < maxRetries)
            {
                response = await GenerateToken(accountRequestDTO);
                if (response.IsSuccessful)
                {
                    return response;
                }
                attempt++;
                await Task.Delay(1000); // Wait before retrying
            }
            throw new Exception($"Failed to generate token after {maxRetries} attempts.");
        }

        public async Task<RestResponse<UserResponseDTO>> GetUserDetails(string userId, string token)
        {
            return await _apiClient.CreateRequest(EndpointConstants.GetUserDetails.Replace("{UUID}", userId))
                        .AddHeader("Content-Type", "application/json")
                        .AddHeader("Accept", "application/json")
                        .AddAuthorizationHeader(token)
                        .ExecuteGetAsync<UserResponseDTO>();
        }

        public async Task<RestResponse<ErrorResponseDTO>> GetUserError(string userId, string token)
        {
            return await _apiClient.CreateRequest(EndpointConstants.GetUserDetails.Replace("{UUID}", userId))
                        .AddHeader("Content-Type", "application/json")
                        .AddHeader("Accept", "application/json")
                        .AddAuthorizationHeader(token)
                        .ExecuteGetAsync<ErrorResponseDTO>();
        }
    }
}
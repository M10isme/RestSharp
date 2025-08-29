using Newtonsoft.Json;

namespace DemoQA.Services.DTOs.ResponseDTO
{
    public class ErrorResponseDTO
    {
        [JsonProperty("code")]
        public string Code { get; set; } = string.Empty;
        [JsonProperty("message")]
        public string Message { get; set; } = string.Empty;
    }
}
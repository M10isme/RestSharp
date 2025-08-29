using Newtonsoft.Json;

namespace DemoQA.Services.DTOs.ResponseDTO
{
    public class DeleteBookResponseDTO
    {
        [JsonProperty("userId")]
        public string UserId { get; set; } = string.Empty;
        [JsonProperty("isbn")]
        public string Isbn { get; set; } = string.Empty;
        [JsonProperty("message")]
        public string Message { get; set; } = string.Empty;
    }
}
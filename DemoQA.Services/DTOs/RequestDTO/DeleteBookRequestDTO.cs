using Newtonsoft.Json;

namespace DemoQA.Services.DTOs.RequestDTO
{
    public class DeleteBookRequestDTO
    {
        [JsonProperty("userId")]
        public string UserId { get; set; } = string.Empty;
        [JsonProperty("isbn")]
        public string Isbn { get; set; } = string.Empty;
    }
}
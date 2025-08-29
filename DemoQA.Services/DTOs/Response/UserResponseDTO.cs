using Newtonsoft.Json;

namespace DemoQA.Services.DTOs.ResponseDTO
{
    public class UserResponseDTO
    {
        [JsonProperty("userId")]
        public string UserId { get; set; } = string.Empty;
        [JsonProperty("username")]
        public string UserName { get; set; } = string.Empty;
        [JsonProperty("books")]
        public List<BookResponseDTO> Books { get; set; } = new List<BookResponseDTO>();
    }
}
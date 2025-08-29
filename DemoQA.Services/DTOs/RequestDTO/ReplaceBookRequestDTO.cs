using Newtonsoft.Json;

namespace DemoQA.Services.DTOs.RequestDTO
{
    public class ReplaceBookRequestDTO
    {
        [JsonProperty("userId")]
        public string UserId { get; set; } = string.Empty;
        [JsonProperty("isbn")]
        public string NewIsbn { get; set; } = string.Empty;
    }

    public class ReplaceBookFullRequestDTO : ReplaceBookRequestDTO
    {
        [JsonProperty("oldIsbn")]
        public string OldIsbn { get; set; } = string.Empty;
    }
}
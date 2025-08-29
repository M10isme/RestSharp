using Newtonsoft.Json;

namespace DemoQA.Services.DTOs.ResponseDTO
{
    public class BookResponseDTO
    {
        [JsonProperty("isbn")]
        public string Isbn { get; set; } = string.Empty;
        [JsonProperty("title")]
        public string Title { get; set; } = string.Empty;
        [JsonProperty("subTitle")]
        public string SubTitle { get; set; } = string.Empty;
        [JsonProperty("author")]
        public string Author { get; set; } = string.Empty;
        [JsonProperty("publish_date")]
        public string PublishDate { get; set; } = string.Empty;
        [JsonProperty("publisher")]
        public string Publisher { get; set; } = string.Empty;
        [JsonProperty("pages")]
        public int Pages { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; } = string.Empty;
        [JsonProperty("website")]
        public string Website { get; set; } = string.Empty;
    }
}
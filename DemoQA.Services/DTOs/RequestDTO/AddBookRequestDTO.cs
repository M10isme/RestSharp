using Newtonsoft.Json;

namespace DemoQA.Services.DTOs.RequestDTO
{

    public class CollectionOfIsbns
    {
        [JsonProperty("isbn")]
        public string Isbn { get; set; } = string.Empty;
    }

    public class AddBookRequestDTO
    {
        [JsonProperty("userId")]
        public string UserId { get; set; } = string.Empty;
        [JsonProperty("collectionOfIsbns")]
        public List<CollectionOfIsbns> CollectionOfIsbns { get; set; } = new List<CollectionOfIsbns>();
    }
}
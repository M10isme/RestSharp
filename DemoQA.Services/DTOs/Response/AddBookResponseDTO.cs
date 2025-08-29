using DemoQA.Services.DTOs.RequestDTO;
using Newtonsoft.Json;

namespace DemoQA.Services.DTOs.ResponseDTO
{
    public class AddBookResponseDTO
    {
        [JsonProperty("books")]
        public List<CollectionOfIsbns> Books { get; set; } = new List<CollectionOfIsbns>();
    }
}
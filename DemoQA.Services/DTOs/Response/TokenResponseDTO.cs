using Newtonsoft.Json;

namespace DemoQA.Services.DTOs.ResponseDTO
{
    public class TokenResponseDTO
    {
        [JsonProperty("token")]
        public string Token { get; set; } = string.Empty;
        [JsonProperty("expires")]
        public string Expires { get; set; } = string.Empty;
        [JsonProperty("status")]
        public string Status { get; set; } = string.Empty;
        [JsonProperty("result")]
        public string Result { get; set; } = string.Empty;
    }
}
using Newtonsoft.Json;

namespace DemoQA.Services.DTOs.RequestDTO
{
    public class AccountRequestDTO
    {
        [JsonProperty("userName")]
        public string UserName { get; set; } = string.Empty;
        [JsonProperty("password")]
        public string Password { get; set; } = string.Empty;
    }
}
using Newtonsoft.Json;

namespace DemoQA.APITesting.Models
{
    public class Account
    {
        [JsonProperty("username")]
        public string UserName { get; set; } = string.Empty;
        [JsonProperty("password")]
        public string Password { get; set; } = string.Empty;
        [JsonProperty("userId")]
        public string UserId { get; set; } = string.Empty;
    }
}
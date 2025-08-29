using RestSharp;
using Newtonsoft.Json;
using RestSharp.Serializers.NewtonsoftJson;
using RestSharp.Authenticators;
using RestSharp.Authenticators.OAuth;
using RestSharp.Authenticators.OAuth2;

namespace Test.Core.API
{

    public class APIClient
    {
        private readonly RestClient _client;
        public RestRequest Request;
        private readonly string _baseUrl = string.Empty;
        public APIClient(RestClient client)
        {
            _client = client;
            Request = new RestRequest();
        }

        public APIClient(string url)
        {
            _baseUrl = url;
            RestClientOptions options = new RestClientOptions(url);
            _client = new RestClient(options, configureSerialization: s => s.UseNewtonsoftJson());
            Request = new RestRequest();
        }

        private APIClient(RestClientOptions options)
        {
            _client = new RestClient(options, configureSerialization: s => s.UseNewtonsoftJson());
            Request = new RestRequest();
        }

        public APIClient SetBasicAuthentication(string username, string password)
        {
            var options = new RestClientOptions(_baseUrl);
            options.Authenticator = new HttpBasicAuthenticator(username, password);
            return new APIClient(options);
        }

        public APIClient SetRequestTokenAuthentication(string consumerKey, string consumerSecret)
        {
            var options = new RestClientOptions(_baseUrl);
            options.Authenticator = OAuth1Authenticator.ForRequestToken(consumerKey, consumerSecret);
            return new APIClient(options);
        }

        public APIClient SetAccessTokenAuthentication(string consumerKey, string consumerSecret, string accessToken, string accessTokenSecret)
        {
            var options = new RestClientOptions(_baseUrl);
            options.Authenticator = OAuth1Authenticator.ForAccessToken(consumerKey, consumerSecret, accessToken, accessTokenSecret);
            return new APIClient(options);
        }

        public APIClient SetRequestHeaderAuthentication(string token, string authType = "Bearer")
        {
            var options = new RestClientOptions(_baseUrl);
            options.Authenticator = new OAuth2AuthorizationRequestHeaderAuthenticator(token, authType);
            return new APIClient(options);
        }

        public APIClient SetJwtAuthentication(string token)
        {
            var options = new RestClientOptions(_baseUrl);
            options.Authenticator = new JwtAuthenticator(token);
            return new APIClient(options);
        }

        public APIClient ClearAuthentication()
        {
            var options = new RestClientOptions(_baseUrl);
            return new APIClient(options);
        }

        public APIClient AddDefaultHeader(Dictionary<string, string> headers)
        {
            _client.AddDefaultHeaders(headers);
            return this;
        }

        public APIClient CreateRequest(string endpoint = "", Method method = Method.Get)
        {
            Request = new RestRequest(endpoint, method);
            return this;
        }

        public APIClient AddHeader(string key, string value)
        {
            Request.AddHeader(key, value);
            return this;
        }

        public APIClient AddQueryParameter(string key, string value)
        {
            Request.AddQueryParameter(key, value);
            return this;
        }

        public APIClient AddAuthorizationHeader(string value)
        {
            Request.AddHeader("Authorization", value);
            return this;
        }

        public APIClient AddContentTypeHeader(string value)
        {
            Request.AddHeader("Content-Type", value);
            return this;
        }

        public APIClient AddParameter(string key, string value)
        {
            Request.AddParameter(key, value);
            return this;
        }

        public APIClient AddBody(object body, string? contentType = null)
        {
            string jsonBody = JsonConvert.SerializeObject(body);
            Request.AddStringBody(jsonBody, contentType ?? ContentType.Json);
            return this;
        }

        public async Task<RestResponse> ExecuteAsync()
        {
            var response = await _client.ExecuteAsync(Request);
            return response;
        }

        public async Task<RestResponse<T>> ExecuteAsync<T>()
        {
            var response = await _client.ExecuteAsync<T>(Request);
            return response;
        }

        public async Task<RestResponse> ExecuteGetAsync()
        {
            var response = await _client.ExecuteGetAsync(Request);
            return response;
        }

        public async Task<RestResponse<T>> ExecuteGetAsync<T>()
        {
            var response = await _client.ExecuteGetAsync<T>(Request);
            return response;
        }

        public async Task<RestResponse> ExecutePostAsync()
        {
            var response = await _client.ExecutePostAsync(Request);
            return response;
        }

        public async Task<RestResponse<T>> ExecutePostAsync<T>()
        {
            var response = await _client.ExecutePostAsync<T>(Request);
            return response;
        }

        public async Task<RestResponse> ExecutePutAsync()
        {
            var response = await _client.ExecutePutAsync(Request);
            return response;
        }

        public async Task<RestResponse<T>> ExecutePutAsync<T>()
        {
            var response = await _client.ExecutePutAsync<T>(Request);
            return response;
        }

        public async Task<RestResponse> ExecuteDeleteAsync()
        {
            var response = await _client.ExecuteDeleteAsync(Request);
            return response;
        }

        public async Task<RestResponse<T>> ExecuteDeleteAsync<T>()
        {
            var response = await _client.ExecuteDeleteAsync<T>(Request);
            return response;
        }
    }
}
using RestSharp;
using FluentAssertions;
using Newtonsoft.Json.Linq;
using NJsonSchema;
using Newtonsoft.Json;
using System.Net;

namespace Test.Core.Utils
{
    public static class RestUtils
    {
        public static async Task<RestResponse> VerifySchema(this RestResponse response, string schemaPath)
        {
            var schemaJson = File.ReadAllText(schemaPath);
            var schema = await JsonSchema.FromJsonAsync(schemaJson);
            response.Content.Should().NotBeNull("Response content is null.");
            var json = JObject.Parse(response.Content!);
            var errors = schema.Validate(json);
            errors.Should().BeEmpty("Response schema does not match the expected schema.");
            return response;
        }

        public static dynamic ConvertToDynamicObject(this RestResponse response)
        {
            var result = JsonConvert.DeserializeObject(response.Content ?? string.Empty);
            return result != null ? (dynamic)result : new { };
        }

        public static RestResponse VerifyStatusCodeOK(this RestResponse response)
        {
            response.StatusCode.Should().Be(HttpStatusCode.OK, "Status code is not OK (200).");
            return response;
        }

        public static RestResponse VerifyStatusCodeCreated(this RestResponse response)
        {
            response.StatusCode.Should().Be(HttpStatusCode.Created, "Status code is not Created (201).");
            return response;
        }

        public static RestResponse VerifyStatusCodeNoContent(this RestResponse response)
        {
            response.StatusCode.Should().Be(HttpStatusCode.NoContent, "Status code is not No Content (204).");
            return response;
        }

        public static RestResponse VerifyStatusCodeBadRequest(this RestResponse response)
        {
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest, "Status code is not Bad Request (400).");
            return response;
        }

        public static RestResponse VerifyStatusCodeUnauthorized(this RestResponse response)
        {
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized, "Status code is not Unauthorized (401).");
            return response;
        }

        public static RestResponse VerifyStatusCodeForbidden(this RestResponse response)
        {
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden, "Status code is not Forbidden (403).");
            return response;
        }

        public static RestResponse VerifyStatusCodeNotFound(this RestResponse response)
        {
            response.StatusCode.Should().Be(HttpStatusCode.NotFound, "Status code is not Not Found (404).");
            return response;
        }

        public static RestResponse VerifyStatusCodeInternalServerError(this RestResponse response)
        {
            response.StatusCode.Should().Be(HttpStatusCode.InternalServerError, "Status code is not Internal Server Error (500).");
            return response;
        }
    }
}
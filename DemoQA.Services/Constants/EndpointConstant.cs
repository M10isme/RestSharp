namespace DemoQA.Services.Constants
{
    public static class EndpointConstants
    {
        public const string GenerateToken = "/Account/v1/GenerateToken";
        public const string GetUserDetails = "/Account/v1/User/{UUID}";
        public const string AddBookToCollection = "/BookStore/v1/Books";
        public const string DeleteBookFromCollection = "/BookStore/v1/Book";
        public const string ReplaceBookInCollection = "/BookStore/v1/Books/{ISBN}";
    }
}
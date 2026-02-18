namespace Webapi_CoreApis.Models
{
    public class LoginResponse
    {
        public bool Status { get; set; }
        public string Message { get; set; }

        // ✅ JWT Token
        public string Token { get; set; }
    }
}

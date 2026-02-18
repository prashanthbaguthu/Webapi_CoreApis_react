namespace Webapi_CoreApis.Models
{
    public class AccountLoginRequest
    {
        public int Id { get; set; }
        public string? Username { get; set; } 
        public string? Password { get; set; }
    }

    public class AccountLoginResponse
    {
        public bool IsSuccess { get; set; }  
        public string? Message { get; set; }  
    }
    public class SuceessMessage
    {
        public string? Message { get; set; }
        public bool Status { get; set; }
        public bool IsSuccess { get; set; }
    }
    public class AccountLogin_Request
    {
        public int UserId { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
    }

}

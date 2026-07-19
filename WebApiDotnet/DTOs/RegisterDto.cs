namespace WebApiDotnet.DTOs
{
    /// <summary>
    /// Payload to register a new user account.
    /// </summary>
    public class RegisterDto
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        // optional, default will be "User"
        public string Role { get; set; }
    }
}

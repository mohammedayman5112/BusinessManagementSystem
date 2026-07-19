namespace WebApiDotnet.DTOs
{
    /// <summary>
    /// Login credentials payload (username or email and password).
    /// </summary>
    public class LoginDto
    {
        public string UserNameOrEmail { get; set; }
        public string Password { get; set; }
    }
}

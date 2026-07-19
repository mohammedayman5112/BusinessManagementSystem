namespace WebApiDotnet.DTOs.Auth
{
    /// <summary>
    /// Payload to reset a user's password using a token and a new password.
    /// </summary>
    public class ResetPasswordDto
    {
        public string Token { get; set; }
        public string NewPassword { get; set; }
    }
}

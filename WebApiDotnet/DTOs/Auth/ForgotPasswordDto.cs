namespace WebApiDotnet.DTOs.Auth
{
    /// <summary>
    /// Payload to request a password reset for a user by email.
    /// </summary>
    public class ForgotPasswordDto
    {
        public string Email { get; set; }
    }
}

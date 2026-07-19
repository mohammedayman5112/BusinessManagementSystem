namespace WebApiDotnet.DTOs.Auth
{
    /// <summary>
    /// Payload to confirm a user's email address using a confirmation token.
    /// </summary>
    public class ConfirmEmailDto
    {
        public string Token { get; set; }
    }
}

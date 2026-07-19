namespace WebApiDotnet.DTOs.Auth
{
    /// <summary>
    /// Request payload to refresh an access token using a refresh token.
    /// </summary>
    public class RefreshRequestDto
    {
        public string RefreshToken { get; set; }
    }
}

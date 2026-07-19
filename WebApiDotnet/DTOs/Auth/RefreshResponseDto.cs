namespace WebApiDotnet.DTOs.Auth
{
    /// <summary>
    /// Response payload returned after a successful token refresh.
    /// </summary>
    public class RefreshResponseDto
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
    }
}

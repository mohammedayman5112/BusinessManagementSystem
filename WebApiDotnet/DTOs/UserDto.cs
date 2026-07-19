namespace WebApiDotnet.DTOs
{
    /// <summary>
    /// Public user data returned after authentication.
    /// </summary>
    public class UserDto
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
    }
}

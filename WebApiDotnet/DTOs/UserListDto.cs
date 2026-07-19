namespace WebApiDotnet.DTOs
{
    /// <summary>
    /// Lightweight user DTO for lists and admin views.
    /// </summary>
    public class UserListDto
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
    }
}

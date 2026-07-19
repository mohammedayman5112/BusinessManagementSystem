namespace WebApiDotnet.Models
{
    public class User : BaseEntity
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        // store hashed password
        public string PasswordHash { get; set; }
        // role for simple role-based authorization (e.g., "Admin", "User")
        public string Role { get; set; } = "User";

        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}

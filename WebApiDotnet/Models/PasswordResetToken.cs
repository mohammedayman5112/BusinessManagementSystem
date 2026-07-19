using System;

namespace WebApiDotnet.Models
{
    public class PasswordResetToken : BaseEntity
    {
        public string Token { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
    }
}

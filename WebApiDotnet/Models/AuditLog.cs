using System;

namespace WebApiDotnet.Models
{
    public class AuditLog : BaseEntity
    {
        public string Action { get; set; }
        public string EntityName { get; set; }
        public int EntityId { get; set; }
        public string? Changes { get; set; }
        public string? PerformedBy { get; set; }
        public DateTime PerformedAt { get; set; } = DateTime.UtcNow;
    }
}

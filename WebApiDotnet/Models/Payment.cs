using System;

namespace WebApiDotnet.Models
{
    public class Payment : BaseEntity
    {
        public int InvoiceId { get; set; }
        public Invoice Invoice { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; } = DateTime.UtcNow;
        public string? Method { get; set; }
    }
}

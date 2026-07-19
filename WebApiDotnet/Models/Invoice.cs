using System;

namespace WebApiDotnet.Models
{
    public class Invoice : BaseEntity
    {
        public string InvoiceNumber { get; set; }
        public int SalesOrderId { get; set; }
        public SalesOrder SalesOrder { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsPaid { get; set; }
    }
}

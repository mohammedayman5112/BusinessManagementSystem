using System.Collections.Generic;

namespace WebApiDotnet.Models
{
    public class SalesOrder : BaseEntity
    {
        public string OrderNumber { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public decimal TotalAmount { get; set; }
        public ICollection<SalesOrderItem> Items { get; set; } = new List<SalesOrderItem>();
    }
}

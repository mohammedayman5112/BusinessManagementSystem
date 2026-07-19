using System.Collections.Generic;

namespace WebApiDotnet.Models
{
    public class PurchaseOrder : BaseEntity
    {
        public string OrderNumber { get; set; }
        public int SupplierId { get; set; }
        public Supplier Supplier { get; set; }
        public decimal TotalAmount { get; set; }
        public ICollection<PurchaseOrderItem> Items { get; set; } = new List<PurchaseOrderItem>();
    }
}

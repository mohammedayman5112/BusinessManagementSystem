namespace WebApiDotnet.Models
{
    public class InventoryItem : BaseEntity
    {
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public string? Location { get; set; }
    }
}

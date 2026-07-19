namespace WebApiDotnet.DTOs
{
    public class InventoryItemDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public int Quantity { get; set; }
        public string? Location { get; set; }
    }
}

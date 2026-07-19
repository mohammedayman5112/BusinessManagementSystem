namespace WebApiDotnet.DTOs
{
    public class CreateInventoryItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public string? Location { get; set; }
    }
}

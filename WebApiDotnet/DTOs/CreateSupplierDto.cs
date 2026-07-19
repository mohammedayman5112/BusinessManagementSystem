namespace WebApiDotnet.DTOs
{
    public class CreateSupplierDto
    {
        public string Name { get; set; }
        public string? ContactName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
    }
}

namespace WebApiDotnet.Models
{
    public class Supplier : BaseEntity
    {
        public string Name { get; set; }
        public string? ContactName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
    }
}

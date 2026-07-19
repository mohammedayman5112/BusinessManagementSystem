namespace WebApiDotnet.DTOs
{
    /// <summary>
    /// Payload to create or update a category.
    /// </summary>
    public class CreateCategoryDto
    {
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}

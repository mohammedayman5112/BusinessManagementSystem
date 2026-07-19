namespace WebApiDotnet.DTOs
{
    /// <summary>
    /// Payload to create or update a permission.
    /// </summary>
    public class CreatePermissionDto
    {
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}


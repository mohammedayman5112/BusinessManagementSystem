namespace WebApiDotnet.DTOs
{
    /// <summary>
    /// Permission DTO used for responses.
    /// </summary>
    public class PermissionDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}


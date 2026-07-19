namespace WebApiDotnet.DTOs
{
    /// <summary>
    /// Role data transfer object returned by APIs.
    /// </summary>
    public class RoleDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}

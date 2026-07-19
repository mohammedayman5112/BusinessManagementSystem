namespace WebApiDotnet.DTOs
{
    /// <summary>
    /// Payload to create or update a role.
    /// </summary>
    public class CreateRoleDto
    {
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}

namespace WebApiDotnet.Models
{
    public class Department : BaseEntity
    {
        public string? name { get; set; }
        public string? ManagerName { get; set; }
        public List<Employee>? Emps { get; set; }
    }
}

using System.ComponentModel.DataAnnotations.Schema;

namespace WebApiDotnet.Models
{
    public class Employee : BaseEntity
    {
        public string Name { get; set; }
        public string? Address { get; set; }
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
    }
}

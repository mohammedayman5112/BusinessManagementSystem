using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebApiDotnet.Models.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<global::WebApiDotnet.Models.Employee>
    {
        public void Configure(EntityTypeBuilder<global::WebApiDotnet.Models.Employee> builder)
        {
            builder.ToTable("Employees");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
            builder.HasOne(e => e.Department).WithMany(d => d.Emps).HasForeignKey(e => e.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

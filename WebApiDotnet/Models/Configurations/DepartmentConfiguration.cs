using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebApiDotnet.Models.Configurations
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<global::WebApiDotnet.Models.Department>
    {
        public void Configure(EntityTypeBuilder<global::WebApiDotnet.Models.Department> builder)
        {
            builder.ToTable("Departments");
            builder.HasKey(d => d.Id);
            builder.Property(d => d.name).HasMaxLength(200);
            builder.Property(d => d.ManagerName).HasMaxLength(200);

            var seedDate = new System.DateTime(2026, 7, 18, 0, 0, 0, System.DateTimeKind.Utc);
            builder.HasData(
                new global::WebApiDotnet.Models.Department { Id = 1, name = "IT", ManagerName = "Alice", CreatedAt = seedDate },
                new global::WebApiDotnet.Models.Department { Id = 2, name = "Sales", ManagerName = "Bob", CreatedAt = seedDate }
            );
        }
    }
}

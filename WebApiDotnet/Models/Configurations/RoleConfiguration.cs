using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebApiDotnet.Models.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<global::WebApiDotnet.Models.Role>
    {
        public void Configure(EntityTypeBuilder<global::WebApiDotnet.Models.Role> builder)
        {
            builder.ToTable("Roles");
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Name).IsRequired().HasMaxLength(100);
            builder.Property(r => r.Description).HasMaxLength(500);

            // Seed roles (use fixed DateTime values to avoid model changes between builds)
            var seedDate = new System.DateTime(2026, 7, 18, 0, 0, 0, System.DateTimeKind.Utc);
            builder.HasData(
                new global::WebApiDotnet.Models.Role { Id = 1, Name = "Admin", Description = "Administrator role", CreatedAt = seedDate },
                new global::WebApiDotnet.Models.Role { Id = 2, Name = "Employee", Description = "Employee role", CreatedAt = seedDate },
                new global::WebApiDotnet.Models.Role { Id = 3, Name = "Manager", Description = "Manager role", CreatedAt = seedDate }
            );
        }
    }
}

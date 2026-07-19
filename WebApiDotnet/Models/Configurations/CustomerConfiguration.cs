using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebApiDotnet.Models.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<global::WebApiDotnet.Models.Customer>
    {
        public void Configure(EntityTypeBuilder<global::WebApiDotnet.Models.Customer> builder)
        {
            builder.ToTable("Customers");
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(200);

            var seedDate = new System.DateTime(2026, 7, 18, 0, 0, 0, System.DateTimeKind.Utc);
            builder.HasData(
                new global::WebApiDotnet.Models.Customer { Id = 1, Name = "John Doe", Email = "john@example.com", Phone = "555-0100", CreatedAt = seedDate },
                new global::WebApiDotnet.Models.Customer { Id = 2, Name = "Jane Smith", Email = "jane@example.com", Phone = "555-0200", CreatedAt = seedDate }
            );
        }
    }
}

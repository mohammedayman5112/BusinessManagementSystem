using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebApiDotnet.Models.Configurations
{
    public class SupplierConfiguration : IEntityTypeConfiguration<global::WebApiDotnet.Models.Supplier>
    {
        public void Configure(EntityTypeBuilder<global::WebApiDotnet.Models.Supplier> builder)
        {
            builder.ToTable("Suppliers");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Name).IsRequired().HasMaxLength(200);

            var seedDate = new System.DateTime(2026, 7, 18, 0, 0, 0, System.DateTimeKind.Utc);
            builder.HasData(
                new global::WebApiDotnet.Models.Supplier { Id = 1, Name = "Acme Co", ContactName = "Supplier A", Phone = "123456", Email = "supplierA@example.com", CreatedAt = seedDate }
            );
        }
    }
}

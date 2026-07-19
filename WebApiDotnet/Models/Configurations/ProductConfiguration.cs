using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebApiDotnet.Models.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<global::WebApiDotnet.Models.Product>
    {
        public void Configure(EntityTypeBuilder<global::WebApiDotnet.Models.Product> builder)
        {
            builder.ToTable("Products");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
            builder.Property(p => p.Price).HasColumnType("decimal(18,2)");

            builder.HasOne(p => p.Category).WithMany().HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Supplier).WithMany().HasForeignKey(p => p.SupplierId).OnDelete(DeleteBehavior.Restrict);

            var seedDate = new System.DateTime(2026, 7, 18, 0, 0, 0, System.DateTimeKind.Utc);
            builder.HasData(
                new global::WebApiDotnet.Models.Product { Id = 1, Name = "Laptop", Description = "Sample laptop", Price = 1200.00M, CategoryId = 1, SupplierId = 1, CreatedAt = seedDate },
                new global::WebApiDotnet.Models.Product { Id = 2, Name = "Desk Chair", Description = "Comfortable chair", Price = 150.00M, CategoryId = 2, SupplierId = 1, CreatedAt = seedDate }
            );
        }
    }
}

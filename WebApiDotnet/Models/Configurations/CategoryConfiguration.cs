using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebApiDotnet.Models.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<global::WebApiDotnet.Models.Category>
    {
        public void Configure(EntityTypeBuilder<global::WebApiDotnet.Models.Category> builder)
        {
            builder.ToTable("Categories");
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(200);

            var seedDate = new System.DateTime(2026, 7, 18, 0, 0, 0, System.DateTimeKind.Utc);
            builder.HasData(
                new global::WebApiDotnet.Models.Category { Id = 1, Name = "Electronics", Description = "Electronic devices", CreatedAt = seedDate },
                new global::WebApiDotnet.Models.Category { Id = 2, Name = "Office", Description = "Office supplies", CreatedAt = seedDate }
            );
        }
    }
}

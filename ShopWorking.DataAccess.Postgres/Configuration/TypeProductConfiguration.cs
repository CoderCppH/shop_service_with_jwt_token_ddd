using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopWorking.DataAccess.Postgres.Models;

namespace ShopWorking.DataAccess.Postgres.Configuration
{
    public class TypeProductConfiguration : IEntityTypeConfiguration<TypeProductEntity>
    {
        public void Configure(EntityTypeBuilder<TypeProductEntity> builder)
        {
            builder.HasKey(t => t.Id);

            builder
                .HasMany(t => t.Products)
                .WithOne(p => p.TypeProduct)
                .HasForeignKey(p => p.IdTypePorduct)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

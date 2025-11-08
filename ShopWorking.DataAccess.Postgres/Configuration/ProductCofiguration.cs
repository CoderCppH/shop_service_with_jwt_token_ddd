
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopWorking.DataAccess.Postgres.Models;

namespace ShopWorking.DataAccess.Postgres.Configuration
{
    public class ProductCofiguration : IEntityTypeConfiguration<ProductEntity>
    {
        public void Configure(EntityTypeBuilder<ProductEntity> builder)
        {
            builder.HasKey(p => p.Id);

            builder
                .HasOne(p => p.Person)
                .WithMany(p => p.Products)
                .HasForeignKey(p => p.IdPerson)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopWorking.DataAccess.Postgres.Models;

namespace ShopWorking.DataAccess.Postgres.Configuration
{
    public class RatingConfiguration : IEntityTypeConfiguration<RatingProductEntity>
    {
        public void Configure(EntityTypeBuilder<RatingProductEntity> builder)
        {
            builder.HasKey(r => r.Id);

            builder
                .HasOne(r => r.Person)
                .WithMany(p => p.Ratings)
                .HasForeignKey(r => r.IdPerson)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

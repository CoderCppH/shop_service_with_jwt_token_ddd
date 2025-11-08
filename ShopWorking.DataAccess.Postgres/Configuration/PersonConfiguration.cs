using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopWorking.DataAccess.Postgres.Models;

namespace ShopWorking.DataAccess.Postgres.Configuration
{
    class PersonConfiguration : IEntityTypeConfiguration<PersonEntity>
    {
        public void Configure(EntityTypeBuilder<PersonEntity> builder)
        {
            builder.HasKey(p => p.Id);

            builder
                .HasOne(p => p.Role)
                .WithMany(r => r.Persons)
                .HasForeignKey(p => p.IdRole)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

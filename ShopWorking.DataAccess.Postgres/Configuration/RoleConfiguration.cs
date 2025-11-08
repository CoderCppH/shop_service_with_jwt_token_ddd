using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopWorking.DataAccess.Postgres.Models;
namespace ShopWorking.DataAccess.Postgres.Configuration
{
    public class RoleConfiguration : IEntityTypeConfiguration<RoleEntity>
    {
        public void Configure(EntityTypeBuilder<RoleEntity> builder)
        {
            builder.HasKey(r => r.Id);

            builder
                .HasMany( r => r.Persons)
                .WithOne(p => p.Role)
                .HasForeignKey(p => p.IdRole)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasData(RoleEntity.Create("Admin"));
            
            builder
                .HasData(RoleEntity.Create("Customer"));
            
            builder
                .HasData(RoleEntity.Create("Seller"));

        }
    }
}

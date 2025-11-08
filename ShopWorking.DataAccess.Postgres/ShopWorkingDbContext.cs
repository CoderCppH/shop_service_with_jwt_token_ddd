using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ShopWorking.DataAccess.Postgres.Configuration;
using ShopWorking.DataAccess.Postgres.Models;

namespace ShopWorking.DataAccess.Postgres
{
    public class ShopWorkingDbContext : DbContext
    {
        public ShopWorkingDbContext(
            DbContextOptions options) : base(options)
        {
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new PersonConfiguration());
            modelBuilder.ApplyConfiguration(new ProductCofiguration());
            modelBuilder.ApplyConfiguration(new RatingConfiguration());
            modelBuilder.ApplyConfiguration(new RoleConfiguration());
            modelBuilder.ApplyConfiguration(new TypeProductConfiguration());
        }

        public DbSet<PersonEntity> Persons { get; set; }
        public DbSet<RoleEntity> Roles { get; set; }
        public DbSet<RatingProductEntity> Ratings { get; set; }
        public DbSet<TypeProductEntity> TypeProducts { get; set; }
        public DbSet<ProductEntity> Products { get; set; }

    }
}


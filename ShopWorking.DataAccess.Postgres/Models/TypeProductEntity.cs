namespace ShopWorking.DataAccess.Postgres.Models
{
    public class TypeProductEntity
    {
        public Guid Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public ICollection<ProductEntity>? Products { get; set; }
    }
}

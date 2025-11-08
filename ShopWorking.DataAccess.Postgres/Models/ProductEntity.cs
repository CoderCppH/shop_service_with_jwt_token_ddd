
namespace ShopWorking.DataAccess.Postgres.Models
{
    public class ProductEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Specifications { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public DateTime AtCreated { get; set; } = DateTime.UtcNow;
        public DateTime AtEdited { get; set; }
        public Guid IdPerson { get; set; }
        public PersonEntity? Person { get; set; }
        public Guid IdRating { get; set; }
        public RatingProductEntity? Rating { get; set; }
        public Guid IdTypePorduct { get; set; }
        public TypeProductEntity? TypeProduct { get; set; }
    }
}

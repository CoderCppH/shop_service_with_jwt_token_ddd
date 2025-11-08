namespace ShopWorking.DataAccess.Postgres.Models
{
    public class RatingProductEntity
    {
        public Guid Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime AtCreated { get; set; } = DateTime.UtcNow;
        public Guid IdPerson { get; set; }
        public PersonEntity? Person { get; set; }
        public ICollection<ProductEntity>? Products { get; set; } 

    }
}

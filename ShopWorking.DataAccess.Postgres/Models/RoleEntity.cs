using ShopWorking.Domain.ExceptionValueObject;

namespace ShopWorking.DataAccess.Postgres.Models
{
    public class RoleEntity
    {
        private RoleEntity(
            string role)
        {
            Id = Guid.NewGuid();
            Role = role;
        }
        public Guid Id { get; set; }
        public string Role { get; set; } = string.Empty;
        public ICollection<PersonEntity>? Persons { get; set; }
        public static RoleEntity Create(
            string role) 
        {
            StringException.ExceptionArgument(nameof(role), role);
            return new RoleEntity(
                role); 
            
        }
    }
}

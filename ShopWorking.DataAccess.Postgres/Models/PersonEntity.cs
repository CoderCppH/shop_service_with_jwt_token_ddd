using ShopWorking.Domain.ExceptionValueObject;

namespace ShopWorking.DataAccess.Postgres.Models
{
    public class PersonEntity
    {
        private PersonEntity(
            string login,
            string email,
            string passwordHash,
            Guid idRole)
        {
            Id = Guid.NewGuid();
            Login = login;
            Email = email;
            PasswordHash = passwordHash;
            AtCreated = DateTime.UtcNow;
            AtEdited = DateTime.UtcNow;
            IdRole = idRole;
        }
        public Guid Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime AtCreated { get; set; }
        public DateTime AtEdited { get; set; }
        public Guid IdRole { get; set; }
        public RoleEntity? Role { get; set; }
        public ICollection<RatingProductEntity>? Ratings { get; set; }
        public ICollection<ProductEntity>? Products { get; set; }
        public static PersonEntity Create(
            string login,
            string email,
            string passwordHash,
            Guid idRole)
        {
            StringException.ExceptionArgument(nameof(login), login);
            StringException.ExceptionArgument(nameof(email), email);
            StringException.ExceptionArgument(nameof(passwordHash), passwordHash);
            GuidException.ExceptionArgument(nameof(idRole), idRole);
            return new PersonEntity(
                login,
                email,
                passwordHash,
                idRole
                );
        }
    }
}

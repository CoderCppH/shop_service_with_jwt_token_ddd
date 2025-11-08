namespace ShopWorking.Api.Models
{
    public class CreatePerson
    {
        public string Login { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public Guid IdRole { get; set; }
    }
}

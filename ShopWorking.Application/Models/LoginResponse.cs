namespace ShopWorking.Api.Models
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public DateTime Expires { get; set; }
        public string Login { get; set; } = string.Empty;
    }
}

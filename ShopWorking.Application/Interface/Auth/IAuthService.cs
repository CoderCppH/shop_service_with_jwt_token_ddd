using ShopWorking.Api.Models;

namespace ShopWorking.Domain.Repository
{
    public interface IAuthService
    {
        Task<LoginResponse> AuthenticateAsync(LoginRequest request);
    }
}

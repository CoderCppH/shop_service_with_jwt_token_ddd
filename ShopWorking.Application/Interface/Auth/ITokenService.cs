using ShopWorking.DataAccess.Postgres.Models;
using System.Security.Claims;

namespace ShopWorking.Application.Interface.Auth
{
    public interface ITokenService
    {
        string GenerateToken(PersonEntity person);
        bool ValidateToken(string token);
        string GetPersonInfoFromToken(string token, string claimType);
    }
}

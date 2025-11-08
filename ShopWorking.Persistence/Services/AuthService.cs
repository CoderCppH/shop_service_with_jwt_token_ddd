using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ShopWorking.Api.Models;
using ShopWorking.Application.Interface.Auth;
using ShopWorking.DataAccess.Postgres.Repository;
using ShopWorking.Domain.Repository;

namespace ShopWorking.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly ITokenService _tokenService;
        private readonly IPersonsRepository _personsRepository;
        private readonly IPasswordHasher _passwordHasher;
        public AuthService(
            ITokenService tokenService,
            IPersonsRepository personsRepository,
            IPasswordHasher passwordHasher) 
        {
            _tokenService = tokenService;
            _personsRepository = personsRepository;
            _passwordHasher = passwordHasher;
        }
        public async Task<LoginResponse> AuthenticateAsync(LoginRequest request)
        {
            string token = _tokenService.GenerateToken(await _personsRepository.GetByLogin(request.Login));
            var foundPerson = await _personsRepository.GetByLogin(request.Login);
            if (foundPerson is not null) {
                if (_passwordHasher.Verify(request.Password, foundPerson.PasswordHash)) {
                    return new LoginResponse {
                        Login = request.Login,
                        Expires = DateTime.UtcNow.AddHours(2),
                        Token = token
                    };
                }
            }
            return null;
        }
    }
}

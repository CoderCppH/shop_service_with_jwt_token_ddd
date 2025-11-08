using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ShopWorking.Api.Models;
using ShopWorking.Application.Interface.Auth;
using ShopWorking.Domain.Repository;

namespace ShopWorking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(
            IAuthService authService) 
        {
            _authService = authService;
        }

        [HttpPost]
        public async Task<IActionResult> Auth([FromBody] LoginRequest login) 
        {
            var response = await _authService.AuthenticateAsync(login);
            if (response == null) {
                return BadRequest(new 
                { 
                    Message = "Password or login is not correct"
                });
            }
            return Ok(response);
        } 
    }
}

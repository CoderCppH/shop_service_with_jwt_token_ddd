using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ShopWorking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        [HttpGet("get_customer")]
        [Authorize(Roles = "Customer")]
        public IActionResult Get()
        {

            return Ok("Secret data for customer");
        }

    }
}

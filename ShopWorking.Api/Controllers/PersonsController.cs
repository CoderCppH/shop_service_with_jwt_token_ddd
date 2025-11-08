using Microsoft.AspNetCore.Mvc;
using ShopWorking.Api.Meddiator;
using ShopWorking.Api.Models;
using ShopWorking.DataAccess.Postgres.Repository;
using System;

namespace ShopWorking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonsController : ControllerBase
    {
        private readonly ILogger<PersonsController> _logger;
        private readonly IPersonsRepository _servicePerson;
        public PersonsController(
            ILogger<PersonsController> logger,
            IPersonsRepository servicePerson) 
        {
            _logger = logger;
            _servicePerson = servicePerson;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var person = await _servicePerson.Get(id);
            if(person is null)
            {
                return NotFound($"not found {nameof(person)}");
            }

            return Ok(new {
                Id = person.Id,
                Login = person.Login,
                Email = person.Email,
                AtCreated = person.AtCreated,
                AtEdited = person.AtEdited,
                Role = person.Role.Role
            });
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var list = await _servicePerson.Get();
            if (list is null)
            {
                return NotFound($"not found {nameof(list)}");
            }

            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreatePerson person) 
        {
            return Ok( await _servicePerson.Add(person.ToPersonEntity()));
        }
    }
}

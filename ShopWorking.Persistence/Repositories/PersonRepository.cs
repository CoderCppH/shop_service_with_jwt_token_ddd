using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ShopWorking.Application.Interface.Auth;
using ShopWorking.DataAccess.Postgres;
using ShopWorking.DataAccess.Postgres.Models;
using ShopWorking.DataAccess.Postgres.Repository;
using System.Threading.Tasks;

namespace ShopWorking.Infrastructure.Repositories
{
    public class PersonRepository : IPersonsRepository
    {
        private readonly IPasswordHasher _password;
        private readonly ShopWorkingDbContext _dbContext;
        private readonly ILogger<PersonRepository> _logger;
        public PersonRepository(
            IPasswordHasher password,
            ShopWorkingDbContext dbContext,
            ILogger<PersonRepository> logger)
        {
            _password = password;
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<Guid> Add(PersonEntity person)
        {
            _logger.LogInformation($"add person: {person.Email}: {person.Id}");

            bool isPersonFound = _dbContext.Persons.Any(p => p.Email == person.Email);
            if (!isPersonFound)
            {
                person.IdRole = _dbContext.Roles
                    .AsNoTracking()
                    .FirstOrDefault(r => r.Role == "Customer").Id;
                person.PasswordHash = _password.Generate(person.PasswordHash);
                _logger.LogInformation(person.PasswordHash);
                await _dbContext.Persons.AddAsync(person);
                _dbContext.SaveChanges();
                return person.Id;
            }
            return Guid.Empty;
        }
        
        public Task<bool> Update(PersonEntity person)
        {
            _logger.LogInformation($"updated person: {person.Email}: {person.Id}");
            try
            {
                _dbContext.Persons
                    .Where(p => p.Id == person.Id)
                    .ExecuteUpdateAsync(p => p
                    .SetProperty(p => p.Login, person.Login)
                    .SetProperty(p => p.Email, person.Email)
                    .SetProperty(p => p.PasswordHash, person.PasswordHash)
                    .SetProperty(p => p.IdRole, person.IdRole)
                    .SetProperty(p => p.AtEdited, DateTime.UtcNow));
                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return Task.FromResult(false);
            }
        }
        public async Task<List<PersonEntity>> Get()
        {
            _logger.LogInformation("get all persons");
            return await _dbContext.Persons
                .Include(p => p.Role)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<PersonEntity?> Get(Guid id)
        {
            _logger.LogInformation("get one by id persons");
            return await _dbContext.Persons
                .Include(p => p.Role)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task Delete(Guid id)
        {
            _logger.LogInformation($"delete one person: {id}");
            await _dbContext.Persons
                .Where(p => p.Id == id)
                .ExecuteDeleteAsync();

            await _dbContext.SaveChangesAsync();
        }

        public Task<PersonEntity?> GetByLogin(string Login)
        {
            return _dbContext.Persons
                .Include(p => p.Role)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Login == Login);
        }
    }
}


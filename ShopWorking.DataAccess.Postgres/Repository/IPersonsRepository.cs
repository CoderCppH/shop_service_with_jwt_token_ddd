using Microsoft.EntityFrameworkCore;
using ShopWorking.DataAccess.Postgres.Models;

namespace ShopWorking.DataAccess.Postgres.Repository
{
    public interface IPersonsRepository
    {
        Task<PersonEntity?> GetByLogin(string Login);
        Task<Guid> Add(PersonEntity person);
        Task<bool> Update(PersonEntity person);
        Task Delete (Guid id);
        Task<List<PersonEntity>> Get();
        Task<PersonEntity?> Get(Guid id);
    }
}

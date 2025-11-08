using ShopWorking.Api.Models;
using ShopWorking.DataAccess.Postgres.Models;

namespace ShopWorking.Api.Meddiator
{
    public static class Meddiator
    {
        public static PersonEntity ToPersonEntity(this CreatePerson person)
        {
            return PersonEntity
                .Create(
                person.Login,
                person.Email,
                person.PasswordHash,
                person.IdRole);
        }
    }
}

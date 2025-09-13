using AlnaseejErp.Shared.UnitOfWork;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.MainSystem
{
   public class CountryRepository : Repository<Country>, ICountryRepository
   {
       public CountryRepository(DbContext context) : base(context)
       {
       }
    }
}

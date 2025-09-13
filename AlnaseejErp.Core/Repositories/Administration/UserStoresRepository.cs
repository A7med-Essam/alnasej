
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.Administration
{
   public class UserStoresRepository : Repository<UserStore>, IUserStoresRepository
   {
       public UserStoresRepository(DbContext context) : base(context)
       {
       }


   }
}

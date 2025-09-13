using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
    public class UserRepository : Repository<Tbluser>, IUserRepository
    {
        public UserRepository(DbContext context) : base(context)
        {

        }
    }
}

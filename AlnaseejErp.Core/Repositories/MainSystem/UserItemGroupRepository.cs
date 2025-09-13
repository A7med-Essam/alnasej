using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.MainSystem
{
    public class UserItemGroupRepository : Repository<Useritemgroup>, IUserItemGroupRepository
    {
        public UserItemGroupRepository(DbContext context) : base(context)
        {
        }
    }
}

using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.Administration
{
    public class UserGroupsRepository : Repository<Tblgrouphdr>, IUserGroupsRepository
    {
        public UserGroupsRepository(DbContext context) : base(context)
        {
        }
    }
}

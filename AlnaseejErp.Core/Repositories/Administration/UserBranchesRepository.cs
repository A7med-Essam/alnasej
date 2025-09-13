
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.Administration
{
    public class UserBranchesRepository : Repository<UserBranch>, IUserBranchesRepository
    {
        public UserBranchesRepository(DbContext context) : base(context)
        {
        }
    }
}

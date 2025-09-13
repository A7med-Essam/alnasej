
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.Administration
{
    public class BranchesRepository : Repository<TblBranch>, IBranchesRepository
    {
        public BranchesRepository(DbContext context) : base(context)
        {
        }
    }
}

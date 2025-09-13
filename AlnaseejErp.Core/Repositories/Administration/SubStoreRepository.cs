using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.Administration
{
    public class SubStoreRepository : Repository<TblSubStore>, ISubStoreRepository
    {
        public SubStoreRepository(DbContext context) : base(context)
        {
        }
    }
}

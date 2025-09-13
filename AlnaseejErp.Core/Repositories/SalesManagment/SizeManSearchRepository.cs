using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
     public class SizeManSearchRepository : Repository<TblTransOutHdr>, ISizeManSearchRepository
    {
        public SizeManSearchRepository(DbContext context) : base(context)
        {

        }
    }
}

using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
     public class SizeManSearchDtlRepository : Repository<TblTransOutDtl>, ISizeManSearchDtlRepository
    {
        public SizeManSearchDtlRepository(DbContext context) : base(context)
        {

        }
    }
}

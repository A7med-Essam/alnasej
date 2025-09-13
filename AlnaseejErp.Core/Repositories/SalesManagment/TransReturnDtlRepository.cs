using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
    public class TransReturnDtlRepository : Repository<TblTransReturnDtl> , ITransReturnDtlRepository
    {
        public TransReturnDtlRepository(DbContext context) : base(context)
        {
            
        }
    }
}

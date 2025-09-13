using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
    public class TransReturnHDRRepository : Repository<TblTransReturnHdr> , ITransReturnHDRRepository
    {
        public TransReturnHDRRepository(DbContext context) : base(context)
        {
            
        }
    }
}

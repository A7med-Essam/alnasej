using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
    public class CashRepository : Repository<TblCash> , ICashRepository
    {
        public CashRepository(DbContext context) : base(context)
        {
            
        }
    }
}

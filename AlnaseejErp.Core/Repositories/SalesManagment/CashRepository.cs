using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
    public class CashTransRepository : Repository<TblCashTran> , ICashTransRepository
    {
        public CashTransRepository(DbContext context) : base(context)
        {
            
        }
    }
}

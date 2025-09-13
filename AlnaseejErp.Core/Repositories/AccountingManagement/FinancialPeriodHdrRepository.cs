using AlnaseejErp.Domain.Abstraction.AccountingManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.AccountingManagement
{

    public class FinancialPeriodHdrRepository : Repository<FinancialPeriodHdr>, IFinancialPeriodHdrRepository
    {
        public FinancialPeriodHdrRepository(DbContext context) : base(context)
        {

        }
    }
}

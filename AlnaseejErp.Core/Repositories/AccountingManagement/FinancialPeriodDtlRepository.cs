using AlnaseejErp.Domain.Abstraction.AccountingManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.AccountingManagement
{
    public class FinancialPeriodDtlRepository : Repository<FinancialPeriodDtl>, IFinancialPeriodDtlRepository
    {
        public FinancialPeriodDtlRepository(DbContext context) : base(context)
        {

        }
    }
}

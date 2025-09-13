using AlnaseejErp.Domain.Abstraction.AccountingManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.AccountingManagement
{
    public class TblJournalDtlCostingCenterRepository : Repository<TblJournalDtlCostingCenter>, ITblJournalDtlCostingCenterRepository
    {
        public TblJournalDtlCostingCenterRepository(DbContext context) : base(context)
        {

        }
    }
}

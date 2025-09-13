using AlnaseejErp.Domain.Abstraction.AccountingManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.AccountingManagement
{
    public class TblJournalDtlRepository : Repository<TblJournalDtl>, ITblJournalDtlRepository
    {
        public TblJournalDtlRepository(DbContext context) : base(context)
        {

        }
    }
}

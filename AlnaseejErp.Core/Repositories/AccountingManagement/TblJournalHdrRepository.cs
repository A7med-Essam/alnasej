using AlnaseejErp.Domain.Abstraction.AccountingManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.AccountingManagement
{
    public class TblJournalHdrRepository : Repository<TblJournalHdr>, ITblJournalHdrRepository
    {
        public TblJournalHdrRepository(DbContext context) : base(context)
        {

        }
    }
}

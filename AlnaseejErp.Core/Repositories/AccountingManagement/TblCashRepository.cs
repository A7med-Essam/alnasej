using AlnaseejErp.Domain.Abstraction.AccountingManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.AccountingManagement
{
    public class TblCashRepository : Repository<TblCash>, ITblCashRepository
    {
        public TblCashRepository(DbContext context) : base(context)
        {

        }

    }
}

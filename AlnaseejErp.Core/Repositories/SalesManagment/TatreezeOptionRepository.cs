using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
    public class TatreezeOptionRepository : Repository<TblTatreezOption>, ITatreezeOptionsRepository
    {
        public TatreezeOptionRepository(DbContext context) : base(context)
        {

        }
    }
}

using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
    public class ThobeModelOptionsRepository : Repository<ThobeModelOption>, IThobeModelOptionsRepository
    {
        public ThobeModelOptionsRepository(DbContext context) : base(context)
        {

        }
    }
}

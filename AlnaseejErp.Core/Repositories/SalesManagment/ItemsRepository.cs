using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
    public class ItemsRepository : Repository<TblItem>, IItemsRepository
    {
        public ItemsRepository(DbContext context) : base(context)
        {

        }
    }
}

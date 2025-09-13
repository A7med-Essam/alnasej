using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
    public  class ItemsStoresRepository : Repository<TblItemsStore>, IItemsStoresRepository
    {
        public ItemsStoresRepository(DbContext context):base(context)
        {

        }
    }
}

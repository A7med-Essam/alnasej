using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
 
        public class ItemOptionsRepository : Repository<TblItem>, IItemRepository
    {
            public ItemOptionsRepository(DbContext context) : base(context)
            {
           

             }
      

        }

}


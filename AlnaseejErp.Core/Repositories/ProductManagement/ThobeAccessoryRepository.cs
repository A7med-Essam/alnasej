using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
 
        public class ThobeAccessoryRepository : Repository<ThobeAccessory>, IThobeAccessoryRepository
    {
            public ThobeAccessoryRepository(DbContext context) : base(context)
            {

            }
        }

}


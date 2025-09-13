using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
 
        public class ProductionOperationsTypeRepository : Repository<ProductionOperationsType>, IProductionOperationsTypeRepository
    {
            public ProductionOperationsTypeRepository(DbContext context) : base(context)
            {

            }
        }

}


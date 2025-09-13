using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
 
        public class ProductionOperationRepository : Repository<ProductionOperation>, IProductionOperationRepository
    {
            public ProductionOperationRepository(DbContext context) : base(context)
            {

            }
        }

}


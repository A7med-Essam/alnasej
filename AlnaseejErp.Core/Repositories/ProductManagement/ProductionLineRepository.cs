using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
 
        public class ProductionLineRepository : Repository<ProductionLine>, IProductionLineRepository
    {
            public ProductionLineRepository(DbContext context) : base(context)
            {
             
            }
        }

}


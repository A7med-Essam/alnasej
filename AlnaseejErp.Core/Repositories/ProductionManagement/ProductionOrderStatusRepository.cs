using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductionManagement
{
    public class ProductionOrderStatusRepository : Repository<ProductionOrderStatus>, IProductionOrderStatusRepository
    {
        public ProductionOrderStatusRepository(DbContext context) : base(context)
        {
        }
    }
}

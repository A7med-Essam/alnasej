using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductionManagement
{
    public class ProductionWorkersOrderRepository : Repository<ProductionWorkersOrder>, IProductionWorkersOrderRepository
    {
        public ProductionWorkersOrderRepository(DbContext context) : base(context)
        {
        }
    }
}

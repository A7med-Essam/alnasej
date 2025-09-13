using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{

    public class ProductionWorkerRepository : Repository<ProductionWorker>, IProductionWorkerRepository
    {
        public ProductionWorkerRepository(DbContext context) : base(context)
        {

        }
    }
}


using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{

    public class ProductionOperationWorkerRepository : Repository<ProductionOperationWorker>, IProductionOperationWorkerRepository
    {
        public ProductionOperationWorkerRepository(DbContext context) : base(context)
        {

        }
    }
}


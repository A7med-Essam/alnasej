using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.Abstraction.ProductManagement
{
    public interface IProductionOperationWorkerRepository : IRepository<ProductionOperationWorker>
    {
    }
}

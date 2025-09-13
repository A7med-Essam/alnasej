using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductionManagement
{
    public class ManItemForProductionDtlRepository : Repository<ManItemForProductionDtl>, IManItemForProductionDtlRepository
    {
        public ManItemForProductionDtlRepository(DbContext context) : base(context)
        {
        }
    }
}

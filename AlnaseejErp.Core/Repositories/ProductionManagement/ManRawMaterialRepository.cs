using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductionManagement
{
    public class ManRawMaterialRepository : Repository<ManRawMaterial>, IManRawMaterialRepository
    {
        public ManRawMaterialRepository(DbContext context) : base(context)
        {
        }
    }
}

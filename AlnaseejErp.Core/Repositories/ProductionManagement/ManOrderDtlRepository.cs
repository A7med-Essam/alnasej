using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductionManagement
{
    public class ManOrderDtlRepository : Repository<ManOrderDtl>, IManOrderDtlRepository
    {
        public ManOrderDtlRepository(DbContext context) : base(context)
        {
        }
    }
}

using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductionManagement
{
    public class ManOrderHdrRepository : Repository<ManOrderHdr>, IManOrderHdrRepository
    {
        public ManOrderHdrRepository(DbContext context) : base(context)
        {
        }
    }
}

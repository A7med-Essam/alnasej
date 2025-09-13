using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductionManagement
{
    public class TransOutBomRepository : Repository<TblTransOutBom>, ITransOutBomRepository
    {
        public TransOutBomRepository(DbContext context) : base(context)
        {
        }
    }
}

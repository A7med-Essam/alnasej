using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Shared.UnitOfWork;
using AlnaseejErp.Domain.Entities;

namespace AlnaseejErp.Core.Repositories.MainSystem
{
    public class CostingTypeRepository : Repository<TblCostingType>, ICostingTypeRepository
    {
        public CostingTypeRepository(DbContext dbContext) : base(dbContext)
        {

        }
    }
}

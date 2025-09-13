using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Shared.UnitOfWork;
using AlnaseejErp.Domain.Entities;

namespace AlnaseejErp.Core.Repositories.MainSystem
{
    public class SubAccountSystemRepository : Repository<TblSubAccSystem>, ISubAccountSystemRepository
    {
        public SubAccountSystemRepository(DbContext dbContext) : base(dbContext)
        {

        }
    }
}

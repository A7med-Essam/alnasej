using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Shared.UnitOfWork;
using AlnaseejErp.Domain.Entities;

namespace AlnaseejErp.Core.Repositories.MainSystem
{
    public class NationalityRepository : Repository<Nationality>, INationalityRepository
    {
        public NationalityRepository(DbContext dbContext) : base(dbContext)
        {

        }
    }
}

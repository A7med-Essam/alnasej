using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.Administration
{
    public class UserCashRepository : Repository<UserCash>, IUserCashRepository
    {
        public UserCashRepository(DbContext context) : base(context)
        {
        }
    }
}

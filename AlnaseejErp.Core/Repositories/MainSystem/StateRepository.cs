using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.MainSystem
{
    public class StateRepository : Repository<State>, IStateRepository
    {
        public StateRepository(DbContext context) : base(context)
        {
        }
    }
}

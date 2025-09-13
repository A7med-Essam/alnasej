using AlnaseejErp.Shared.UnitOfWork;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.MainSystem
{
    public class NominationTypeRepository : Repository<NominationType>, INominationTypeRepository
    {
        public NominationTypeRepository(DbContext context) : base(context)
        {
        }
    }
}

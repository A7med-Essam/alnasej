using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.MainSystem
{
    public class SocialStatusRepository : Repository<SocialStatus>, ISocialStatusRepository
    {
        public SocialStatusRepository(DbContext context) : base(context)
        {
        }
    }
}

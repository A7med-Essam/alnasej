using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;
namespace AlnaseejErp.Core.Repositories.MainSystem
{
    public class SectionRepository : Repository<HrSection>, ISectionRepository
    {
        public SectionRepository(DbContext context) : base(context)
        {
        }
    }
}

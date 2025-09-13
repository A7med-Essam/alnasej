using AlnaseejErp.Shared.UnitOfWork;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace AlnaseejErp.Core.Repositories.MainSystem
{
    public class LocationRepository : Repository<TblSubStore>, ILocationRepository
    {
        public LocationRepository(DbContext context) : base(context)
        {
        }
    }
}

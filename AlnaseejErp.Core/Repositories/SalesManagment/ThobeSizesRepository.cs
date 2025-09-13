using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
     public class ThobeSizesRepository : Repository<ThobeSize>, IThobeSizesRepository
    {
        public ThobeSizesRepository(DbContext context) : base(context)
        {

        }
    }
}

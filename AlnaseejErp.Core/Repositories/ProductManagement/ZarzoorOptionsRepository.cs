using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
 
        public class ZarzoorOptionsRepository : Repository<TblZarzoorOption>, IZarzoorOptionRepository
    { 
            public ZarzoorOptionsRepository(DbContext context) : base(context)
            {

            }
        }

}


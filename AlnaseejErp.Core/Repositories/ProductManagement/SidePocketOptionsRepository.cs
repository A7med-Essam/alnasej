using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
 
        public class SidePocketOptionsRepository : Repository<SidePocketOption>, ISidePocketOptionsRepository
    {
            public SidePocketOptionsRepository(DbContext context) : base(context)
            {

            }
        }

}


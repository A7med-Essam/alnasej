using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
 
        public class CollaroptionsRepository : Repository<TblCollarOption>, ICollaroptionsRepository
    {
            public CollaroptionsRepository(DbContext context) : base(context)
            {

            }
        }

}


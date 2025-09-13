using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
 
        public class HashwaoptionsRepository : Repository<TblHashwaOption>, IHashwaoptionsRepository
    {
            public HashwaoptionsRepository(DbContext context) : base(context)
            {

            }
        }

}


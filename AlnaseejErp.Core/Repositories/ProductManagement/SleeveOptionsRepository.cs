using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
 
        public class SleeveOptionsRepository : Repository<TblSleeveOption>, ISleeveOptionsRepository
    { 
            public SleeveOptionsRepository (DbContext context) : base(context)
            {

            }
    }
}




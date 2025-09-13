using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
 
        public class TatreezeOptionsRepository : Repository<TblTatreezOption>, ITatreezOptionsRepository
    {
            public TatreezeOptionsRepository(DbContext context) : base(context)
            {

            }
        }

}


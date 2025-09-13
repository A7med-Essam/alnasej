using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
 
        public class TaktakOptionsRepository : Repository<TaktakOption>, ITaktakOptionRepository
    {
            public TaktakOptionsRepository(DbContext context) : base(context)
            {

            }
        }

}


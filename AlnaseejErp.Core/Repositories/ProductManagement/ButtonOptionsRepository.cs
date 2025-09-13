using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
 
        public class ButtonOptionsRepository : Repository<ButtonOption>, IButtonOptionsRepository
    {
            public ButtonOptionsRepository(DbContext context) : base(context)
            {

            }
        }

}


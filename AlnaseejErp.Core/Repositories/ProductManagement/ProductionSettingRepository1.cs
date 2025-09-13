using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
 
        public class ProductionSettingRepository : Repository<ProductionSetting>, IProductionSettingRepository
    {
            public ProductionSettingRepository(DbContext context) : base(context)
            {

            }
        }

}


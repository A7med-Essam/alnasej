
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.Administration
{
  public  class ModelPriceSettingRepository : Repository<ModelPriceSetting>, IModelPriceSettingRepository
    {
        public ModelPriceSettingRepository(DbContext context) : base(context)
        {
        }
    }
}

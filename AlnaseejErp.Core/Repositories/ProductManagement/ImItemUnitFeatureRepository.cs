using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductManagement
{
    public  class ImItemUnitFeatureRepository : Repository<ImItemUnitFeature>, IImItemUnitFeatureRepository
    {
        public ImItemUnitFeatureRepository(DbContext context):base(context)
        {

        }
    }
}

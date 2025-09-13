using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
    public class FabricTypeRepository : Repository<FabricType>, IFabricTypeRepository
    {
        public FabricTypeRepository(DbContext context) : base(context)
        {

        }
    }
}

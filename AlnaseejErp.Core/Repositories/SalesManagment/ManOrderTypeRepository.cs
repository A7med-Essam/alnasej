using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
    public class ManOrderTypeRepository : Repository<ManOrderType>, IManOrderTypeRepository
    {
        public ManOrderTypeRepository(DbContext context) : base(context)
        {

        }
    }
}

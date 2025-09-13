using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
     public class SalesOrderTypesRepository : Repository<ManOrderType>, ISalesOrderTypesRepository
    {
        public SalesOrderTypesRepository(DbContext context) : base(context)
        {

        }
    }
}

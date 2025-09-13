using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
    public class SalesOrdersReadyDtlRepository : Repository<TblSalesOrderDtlgl> , ISalesOrdersReadyDtlRepository
    { 
        public SalesOrdersReadyDtlRepository(DbContext context) : base(context)
        {
            
        }
    }
}

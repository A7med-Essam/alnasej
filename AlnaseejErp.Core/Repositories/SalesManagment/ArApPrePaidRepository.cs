using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
    public class ArApPrePaidRepository : Repository<ArApPrePaid> , IArApPrePaidRepository
    { 
        public ArApPrePaidRepository(DbContext context) : base(context)
        {
            
        }
    }
}

using AlnaseejErp.Shared.UnitOfWork;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.MainSystem
{
   public class SupplierRepository : Repository<TblSupplier>, ISupplierRepository
   {
       public SupplierRepository(DbContext context) : base(context)
       {
       }
    }
}

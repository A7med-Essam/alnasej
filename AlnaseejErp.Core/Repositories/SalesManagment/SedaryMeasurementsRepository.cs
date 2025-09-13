using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
     public class ManItemPropertyRepository : Repository<ManItemProperty>, IManItemPropertyRepository
    {
        public ManItemPropertyRepository(DbContext context) : base(context)
        {

        }
    }
}

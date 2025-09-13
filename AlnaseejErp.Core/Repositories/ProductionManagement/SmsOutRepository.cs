using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.ProductionManagement
{
    public class SmsOutRepository : Repository<SmsOut>, ISmsOutRepository
    {
        public SmsOutRepository(DbContext context) : base(context)
        {
        }
    }
}

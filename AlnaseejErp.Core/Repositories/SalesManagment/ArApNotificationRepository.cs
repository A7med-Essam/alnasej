using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
    public class ArApNotificationRepository : Repository<ArApNotification>, IArApNotificationRepository
    {
        public ArApNotificationRepository(DbContext context) : base(context)
        {

        }
    }
}

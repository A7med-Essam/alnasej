
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.Administration
{
   public class GroupPermissionRepository : Repository<Tblgrouppermission>,IGroupPermissionRepository
    {
        public GroupPermissionRepository(DbContext context) : base(context)
        {
        }
    }
}

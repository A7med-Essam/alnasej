using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.Administration
{
   public class PermissionHeadRepository : Repository<Tblpermissionhead>, IPermissionHeadRepository
   {
       public PermissionHeadRepository(DbContext context) : base(context)
       {
       }
   }
}

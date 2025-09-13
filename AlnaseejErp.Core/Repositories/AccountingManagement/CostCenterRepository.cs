using AlnaseejErp.Domain.Abstraction.AccountingManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Repositories.AccountingManagement
{
   public class CostCenterRepository : Repository<CostCenter>, ICostCenterRepository
    {
        public CostCenterRepository(DbContext context):base(context)
        {

        }
    }
}

using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
  public  class SalesOrdersHdrRepository : Repository<TblSalesOrderHdr>, ISalesOrdersHdrRepository
    {
        public SalesOrdersHdrRepository(DbContext context) : base(context)
        {

        }
    }
}

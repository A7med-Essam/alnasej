using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Repositories.InventoryManagement
{

    public class TransInHdlRepository : Repository<TblTransInDtl>, ITransInHdlRepository
    {
        public TransInHdlRepository(DbContext context) : base(context)
        {
        }
    }
}

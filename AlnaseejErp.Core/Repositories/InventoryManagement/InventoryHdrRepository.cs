using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Shared.UnitOfWork;
using AlnaseejErp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Repositories.InventoryManagement
{
    public class InventoryHdrRepository : Repository<TblInventoryHdr>, IInventoryHdrRepository
    {
        public InventoryHdrRepository(DbContext context) : base(context)
        {

        }
    }
}

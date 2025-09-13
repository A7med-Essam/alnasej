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
    
        public class TransInHdrRepository : Repository<TblTransInHdr>, ITransInHdrRepository
        {
            public TransInHdrRepository(DbContext context) : base(context)
            {

            }
        }
    
}

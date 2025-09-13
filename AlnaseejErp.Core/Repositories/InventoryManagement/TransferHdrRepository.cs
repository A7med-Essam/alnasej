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
    
        public class TransferHdrRepository : Repository<TblTransferHdr>, ITransferHdrRepository
    {
            public TransferHdrRepository(DbContext context) : base(context)
            {

            }
        }
    
}

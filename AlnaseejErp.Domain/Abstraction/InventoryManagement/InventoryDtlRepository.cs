using AlnaseejErp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Shared.UnitOfWork;

namespace AlnaseejErp.Domain.Abstraction.InventoryManagement
{
   public interface IInventoryDtlRepository:IRepository<TblInventoryDtl>
    {
    }
}

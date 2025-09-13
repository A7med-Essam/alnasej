using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.Abstraction.ProductionManagement
{
    public interface ITransOutHdrRepository : IRepository<TblTransOutHdr>
    {
        IQueryable<ArApPrePaid> GetTranoutHdrApPrepaid(int salesOrderNo);
    }
}

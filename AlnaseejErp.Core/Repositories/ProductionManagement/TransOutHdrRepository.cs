using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Transactions;

namespace AlnaseejErp.Core.Repositories.ProductionManagement
{
    public class TransOutHdrRepository : Repository<TblTransOutHdr>, ITransOutHdrRepository
    {
        private readonly ERP_TestContext _testContext;
        public TransOutHdrRepository(DbContext context, ERP_TestContext eRP_TestContext) : base(context)
        {
            _testContext = eRP_TestContext;

        }

        public IQueryable<ArApPrePaid> GetTranoutHdrApPrepaid(int salesOrderNo)
        {
           
                var result = (from ArApPrePaid in _testContext.ArApPrePaids
                              join salesOrder in _testContext.TblSalesOrderHdrs
                              on ArApPrePaid.SalesOrderNo equals salesOrder.SalesOrderNo
                              where ArApPrePaid.SalesOrderNo  == salesOrderNo
                              select ArApPrePaid);
                return result;
            


        }


    }
}

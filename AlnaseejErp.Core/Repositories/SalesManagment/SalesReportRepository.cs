using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
   public class SalesReportRepository: ISalesReportRepository
    {
        private readonly ERP_TestContext _context;

        public SalesReportRepository()
        {
            

        }

        public PaginationObject<CashInvoiceReportDto> GetCashInvoiceReport(int groupID, int pageNum, int pageSize)
        {
            throw new NotImplementedException();
        }
    }
}

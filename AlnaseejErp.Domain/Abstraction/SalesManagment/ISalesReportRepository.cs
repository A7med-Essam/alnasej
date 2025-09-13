using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Domain.Abstraction.SalesManagment
{
  public  interface ISalesReportRepository
  {
      PaginationObject<CashInvoiceReportDto> GetCashInvoiceReport(int groupID, int pageNum, int pageSize);
  }
}

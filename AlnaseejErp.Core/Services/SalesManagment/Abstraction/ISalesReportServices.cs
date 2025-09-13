using AlnaseejErp.Domain.DTOs.SP.GroupItemsReport;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.SalesManagment;

namespace AlnaseejErp.Core.Services.SalesManagment.Abstraction
{
 public  interface ISalesReportServices
 {

     PaginationObject<CashInvoiceReportDto> GetCashInvoiceReport(FilterCashInvoiceReportDto filter, int pageNum,
         int pageSize);

     PaginationObject<CashInvoiceItemsReportDto> GetCashInvoiceItemsReport(FilterCashInvoiceReportDto filter,
         int pageNum, int pageSize);
 }
}

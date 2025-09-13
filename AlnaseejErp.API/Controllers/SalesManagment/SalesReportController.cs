using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Domain.DTOs.SP.ItemBalanceReport;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;

namespace AlnaseejErp.API.Controllers.SalesManagment
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesReportController : AlnaseejErpController
    {
        private readonly ISalesReportServices _salesReport;

        public SalesReportController( ISalesReportServices salesReport)
        {
            _salesReport = salesReport;

        }
        [HttpPost("GetCashInvoiceReport")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<CashInvoiceReportDto>>), 200)]
        public IActionResult GetCashInvoiceReport([FromBody] FilterCashInvoiceReportDto filter, int pageNum = 1, int pageSize = 10)
        {
            var result = _salesReport.GetCashInvoiceReport(filter, pageNum-1, pageSize);
            return Success(result);
        }

        [HttpPost("GetCashInvoiceItemsReport")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<CashInvoiceItemsReportDto>>), 200)]
        public IActionResult GetCashInvoiceItemsReport([FromBody] FilterCashInvoiceReportDto filter, int pageNum = 1, int pageSize = 10)
        {
            var result = _salesReport.GetCashInvoiceItemsReport(filter, pageNum - 1, pageSize);
            return Success(result);
        }
    }
}

using AlnaseejErp.Shared.DTOs;
using System;
using AlnaseejErp.Domain.DTOs.SP;

namespace AlnaseejErp.Core.Services.SalesReports.Abstraction
{
    public interface ISalesOrderInvoiceServices
    {
        PaginationObject<Sp_tblTransOutHdr_SalesOrderInvoiceDto> GetSalesOrderInvoice(DateTime DateTo, DateTime DateFrom,int pageNum, int pageSize);
       

    }
}

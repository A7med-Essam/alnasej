using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;

namespace AlnaseejErp.Core.Services.SalesReports.Abstraction
{
    public interface ISalesManSummaryServices
    {
        PaginationObject<SP_tblTransOutHDR_SalesManSummaryDto> GetSalesMansummary(DateTime DateFrom, DateTime DateTo, Boolean CustomerDelivery, int pageNum, int pageSize);
       

    }
}

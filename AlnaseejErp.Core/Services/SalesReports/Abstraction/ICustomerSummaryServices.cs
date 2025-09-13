using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;

namespace AlnaseejErp.Core.Services.SalesReports.Abstraction
{
    public interface ICustomerSummaryServices
    {
        PaginationObject<SP_tblTransOutHDR_CustomerSummaryDto> GetCustomerSummary(DateTime DateFrom, DateTime DateTo, int BranchID, bool Customer, int pageNum, int pageSize);
       

    }
}

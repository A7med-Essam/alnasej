using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;

namespace AlnaseejErp.Core.Services.SalesReports.Abstraction
{
    public interface ISalesManCommissionServices
    {
        PaginationObject<SP_tblTransOutHDR_SalesmanCommissionDto> GetSalesMancommission(DateTime DateFrom, DateTime DateTo, string BranchID, string UserID, bool CustomerDelivery, int pageNum, int pageSize);
       

    }
}

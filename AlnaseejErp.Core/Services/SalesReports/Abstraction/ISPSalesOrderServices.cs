using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;

namespace AlnaseejErp.Core.Services.SalesReports.Abstraction
{
    public interface ISPSalesOrderServices
    {
        PaginationObject<SP_tblTransOutHDR_SalesOrderDto> GetSalesOrders(int BranchId ,DateTime DateFrom, DateTime DateTo, int pageNum, int pageSize);
       
    }
}

using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;

namespace AlnaseejErp.Core.Services.SalesReports.Abstraction
{
    public interface IFabricSalesServices
    {
        PaginationObject<SP_tblTransOutHDR_FabricSalesDto> GetFabricSalesOrder(DateTime DateFrom, DateTime DateTo, Int32 BranchID, Int32 UserID, bool CustomerDelivery, int pageNum, int pageSize);
       

    }
}

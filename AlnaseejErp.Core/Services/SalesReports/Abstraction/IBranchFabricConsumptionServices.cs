using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;

namespace AlnaseejErp.Core.Services.SalesReports.Abstraction
{
    public interface IBranchFabricConsumptionServices
    {
        PaginationObject<SP_tblTransOutHDR_BranchFabricConsumptionDto> GetBranchFabricConsumption(Int32 BranchID, Int32 StoreID, DateTime DateFrom, DateTime DateTo, int pageNum, int pageSize);
       

    }
}

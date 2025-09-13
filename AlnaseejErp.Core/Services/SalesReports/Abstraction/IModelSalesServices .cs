using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;

namespace AlnaseejErp.Core.Services.SalesReports.Abstraction
{
    public interface IModelSalesServices
    {
        PaginationObject<SP_tblTransOutHDR_ModelSalesDto> GetModelSalesOrder(DateTime DateFrom, DateTime DateTo, Int32 BranchID, Int32 UserID, bool CustomerDelivery, int pageNum, int pageSize);


    }
}

using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;

namespace AlnaseejErp.Core.Services.SalesReports.Abstraction
{
    public interface IRequestChangeSizeServices
    {
        PaginationObject<SP_tblTransOutHDR_RequestedChangeSizeDto> GetRequestChangeSize(Int32 BranchID,Int32 UserId, int pageNum, int pageSize);
       

    }
}

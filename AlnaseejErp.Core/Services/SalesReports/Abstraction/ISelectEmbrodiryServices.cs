using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System;
using AlnaseejErp.Domain.DTOs.SP;

namespace AlnaseejErp.Core.Services.SalesReports.Abstraction
{
    public interface ISelectEmbrodiryServices
    {
        PaginationObject<Sp_tblTransOutDTL_SelectEmbroideryDto> GetEmbrodiry(int branchID, int UserID, DateTime DateTo, DateTime DateFrom,int pageNum, int pageSize);
       

    }
}

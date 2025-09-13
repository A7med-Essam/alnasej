using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;

namespace AlnaseejErp.Core.Services.SalesReports.Abstraction
{
    public interface ISalesStatisticsServices
    {
        PaginationObject<SP_SalesStatisticsDto> GetSalesstatistics(DateTime DateFrom, DateTime DateTo, string BranchID , int pageNum, int pageSize);
       

    }
}

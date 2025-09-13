
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;

using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;

namespace AlnaseejErp.Domain.Abstraction.SalesManagment
{
    public interface ISP_SalesStatisticsRepository
    {
        IEnumerable<SP_SalesStatisticsDto> SalesStatistics(DateTime DateFrom, DateTime DateTo, string BranchID);
        //PaginationObject<SP_SalesStatisticsDto> SalesStatistics(DateTime DateFrom, DateTime DateTo, string BranchID);


    }
}

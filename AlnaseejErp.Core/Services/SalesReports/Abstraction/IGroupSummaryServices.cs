using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using System;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder.Reports;

namespace AlnaseejErp.Core.Services.SalesReports.Abstraction
{
    public interface IGroupSummaryServices
    {
        PaginationObject<SP_tblTransOutHDR_GroupSummaryDto> GetGroupSummary(GroupSummaryReportDto groupSummaryReportDto, int pageNum, int pageSize);
    }
}

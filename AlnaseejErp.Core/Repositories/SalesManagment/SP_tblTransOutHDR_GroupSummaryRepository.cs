using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder.Reports;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
    public class SP_tblTransOutHDR_GroupSummaryRepository : ISP_tblTransOutHDR_GroupSummaryRepository
    {
        private readonly ERP_TestContext _context;
        public SP_tblTransOutHDR_GroupSummaryRepository(ERP_TestContext context)
        {
            _context = context;
        }

        public IEnumerable<SP_tblTransOutHDR_GroupSummaryDto> GroupSummary(GroupSummaryReportDto groupSummaryReportDto)
        {
            try
            {
                object[] parameters = { 
                    groupSummaryReportDto.DateFrom.ToString("yyyy-MM-dd"), 
                    groupSummaryReportDto.DateTo.ToString("yyyy-MM-dd"), 
                    groupSummaryReportDto.BranchID,
                    groupSummaryReportDto.UserId,
                    groupSummaryReportDto.CustomerDelivery 
                };

                var SpResult = "[dbo].[SP_tblTransOutHDR_GroupSummary] {0},{1},{2},{3},{4}";
                var result = _context.SP_tblTransOutHDR_GroupSummaryDtos
                                .FromSqlRaw<SP_tblTransOutHDR_GroupSummaryDto>(SpResult, parameters).ToList();

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}

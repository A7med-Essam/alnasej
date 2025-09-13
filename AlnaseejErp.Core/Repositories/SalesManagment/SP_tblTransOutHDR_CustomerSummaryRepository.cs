using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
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
    public class SP_tblTransOutHDR_CustomerSummaryRepository : ISP_tblTransOutHDR_CustomerSummaryRepository
    {
        private readonly ERP_TestContext _context;
        public SP_tblTransOutHDR_CustomerSummaryRepository(ERP_TestContext context)
        {
            _context = context;
        }

        public IEnumerable<SP_tblTransOutHDR_CustomerSummaryDto> customerSummary(DateTime DateFrom, DateTime DateTo, int BranchID, bool Customer)
        {
            try
            {
                object[] parameters = { DateFrom.ToString("yyyy-MM-dd"), DateTo.ToString("yyyy-MM-dd") ,BranchID ,Customer};

                var SpResult = "[dbo].[SP_tblTransOutHDR_CustomerSummary] {0},{1},{2},{3} ";
                var result = _context.SP_tblTransOutHDR_CustomerSummaryDtos
                                .FromSqlRaw<SP_tblTransOutHDR_CustomerSummaryDto>(SpResult, parameters).AsEnumerable().ToList();

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

       
    }
}

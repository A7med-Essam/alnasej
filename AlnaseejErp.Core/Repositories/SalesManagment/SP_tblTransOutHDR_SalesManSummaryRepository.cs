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
    public class SP_tblTransOutHDR_SalesManSummaryRepository : ISP_tblTransOutHDR_SalesManSummaryRepository
    {
        private readonly ERP_TestContext _context;
        public SP_tblTransOutHDR_SalesManSummaryRepository(ERP_TestContext context)
        {
            _context = context;

        }

        public IEnumerable<SP_tblTransOutHDR_SalesManSummaryDto> SalesmanSummary(DateTime DateFrom, DateTime DateTo, bool CustomerDelivery)
        {
            try
            {
                object[] parameters = { DateFrom.ToString("yyyy-MM-dd"), DateTo.ToString("yyyy-MM-dd"), CustomerDelivery };

                var SpResult = "[dbo].[SP_tblTransOutHDR_SalesManSummary] {0},{1} ,{2}";
                var result = _context.SP_tblTransOutHDR_SalesManSummaryDtos
                                .FromSqlRaw<SP_tblTransOutHDR_SalesManSummaryDto>(SpResult, parameters).ToList();

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
    }


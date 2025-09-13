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
    public class SP_tblTransOutHDR_ModelSalesRepository : ISP_tblTransOutHDR_ModelSalesRepository
    {
        private readonly ERP_TestContext _context;
        public SP_tblTransOutHDR_ModelSalesRepository(ERP_TestContext context)
        {
            _context = context;
        }

        public IEnumerable<SP_tblTransOutHDR_ModelSalesDto> GetSalesOrders(DateTime? DateFrom, DateTime? DateTo, Int32 BranchID, Int32 UserID, bool CustomerDelivery)
        {
            try
            {
                object[] parameters = {  DateFrom.Value.ToString("yyyy-MM-dd"), DateTo.Value.ToString("yyyy-MM-dd") , BranchID, UserID,CustomerDelivery };

                var SpResult = "[dbo].[SP_tblTransOutHDR_ModelSales] {0},{1},{2},{3} ,{4}";
                var result = _context.SP_tblTransOutHDR_ModelSalesDtos
                                .FromSqlRaw<SP_tblTransOutHDR_ModelSalesDto>(SpResult, parameters).ToList();
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}

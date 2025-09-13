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
    public class SP_tblTransOutHDR_CustomerDeliveryRepository : ISP_tblTransOutHDR_CustomerDeliveryRepository
    {
        private readonly ERP_TestContext _context;
        public SP_tblTransOutHDR_CustomerDeliveryRepository(ERP_TestContext context)
        {
            _context = context;
        }

        public IEnumerable<SP_tblTransOutHDR_CustomerDeliveryDto> SalesOrderCustomerDelivery(CustomerDeliveryReportDto customerDeliveryReportDto)
        {
            try
            {
                object[] parameters = {
                    customerDeliveryReportDto.DateFrom.ToString("yyyy-MM-dd"),
                    customerDeliveryReportDto.DateTo.ToString("yyyy-MM-dd"),
                    customerDeliveryReportDto.BranchID,
                    customerDeliveryReportDto.UserID,
                    customerDeliveryReportDto.CustomerName,
                    customerDeliveryReportDto.MobileNo 
                };

                var SpResult = "[dbo].[SP_tblTransOutHDR_CustomerDelivery] {0},{1},{2},{3},{4},{5}";
                var result = _context.SP_tblTransOutHDR_CustomerDeliveryDtos
                                .FromSqlRaw<SP_tblTransOutHDR_CustomerDeliveryDto>(SpResult, parameters).ToList();
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}

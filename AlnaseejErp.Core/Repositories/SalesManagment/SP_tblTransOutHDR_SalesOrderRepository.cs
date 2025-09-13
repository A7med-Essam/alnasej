using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
    public class SP_tblTransOutHDR_SalesOrderRepository : ISP_tblTransOutHDR_SalesOrderRepository
    {
        private readonly ERP_TestContext _context;
        public SP_tblTransOutHDR_SalesOrderRepository(ERP_TestContext context)
        {
            _context = context;

        }

        public PaginationObject<SP_tblTransOutHDR_SalesOrderDto> GetSalesOrders(int branchID, DateTime DateFrom, DateTime DateTo)
        {

            try
            {
                object[] parameters = { branchID,DateFrom.ToString("yyyy-MM-dd"), DateTo.ToString("yyyy-MM-dd") };

                var SpResult = "[dbo].[SP_tblTransOutHDR_SalesOrder] {0},{1},{2}";
                var result = _context.SP_tblTransOutHDR_SalesOrderDtos
                                .FromSqlRaw<SP_tblTransOutHDR_SalesOrderDto>(SpResult, parameters).AsEnumerable()
                                .Select(a => new SP_tblTransOutHDR_SalesOrderDto()
                                {
                                    SalesOrderNo = a.SalesOrderNo,
                                    SalesOrderDate = a.SalesOrderDate,
                                    SalesOrderStatus = a.SalesOrderStatus,
                                    CustomerID = a.CustomerID,
                                    CustomerName = a.CustomerName,
                                    fTelephone = a.fTelephone,
                                    Quantity = a.Quantity,
                                    Total = a.Total,
                                    Paid = a.Paid,
                                    Remain = a.Remain,
                                   

                                })
                                .ToList();

                return new PaginationObject<SP_tblTransOutHDR_SalesOrderDto>(result, result.Count());
            }
            catch (Exception ex)
            {
                throw new NotImplementedException(ex.ToString());
            }
        }

        

        
        }
    }


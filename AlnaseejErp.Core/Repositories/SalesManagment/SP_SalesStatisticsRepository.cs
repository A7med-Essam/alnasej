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
    public class SP_SalesStatisticsRepository : ISP_SalesStatisticsRepository
    {
        private readonly ERP_TestContext _context;
        public SP_SalesStatisticsRepository(ERP_TestContext context)
        {
            _context = context;
        }

        public IEnumerable<SP_SalesStatisticsDto> SalesStatistics(DateTime DateFrom, DateTime DateTo, string BranchID)
        {
            try
            {
                object[] parameters = { DateFrom.ToString("yyyy-MM-dd"), DateTo.ToString("yyyy-MM-dd"), BranchID };
                List<SP_SalesStatisticsDto> listSp = new List<SP_SalesStatisticsDto>();
                var SpResult = "[dbo].[SP_SalesStatistics] {0},{1},{2}";
                var result = _context.SP_SalesStatisticsDtos.FromSqlRaw(SpResult, parameters).AsEnumerable().ToList();
                foreach (var r in result)
                {

                    var resmap = new SP_SalesStatisticsDto()

                    {
                        CustomSalesDto = new CustomSalesDto()
                        {
                            OriginalValue = r.CustomSalesDto.OriginalValue,
                            TotalDiscount = r.CustomSalesDto.TotalDiscount,
                            TaxPercent = r.CustomSalesDto.TaxPercent,
                            NetValue = r.CustomSalesDto.NetValue,
                            TotalVat = r.CustomSalesDto.TotalVat,
                            TotalValue = r.CustomSalesDto.TotalValue,

                        },
                        totalSalesDto = new TotalSalesDto()
                        {
                            OriginalValue = r.totalSalesDto.OriginalValue,
                            TotalDiscount = r.totalSalesDto.TotalDiscount,
                            TaxPercent = r.totalSalesDto.TaxPercent,
                            NetValue = r.totalSalesDto.NetValue,
                            TotalVat = r.totalSalesDto.TotalVat,
                            TotalValue = r.totalSalesDto.TotalValue,

                        },
                        Total = r.Total,
                        TotalDiscount = r.TotalDiscount,
                        TotalAfterDiscount = r.TotalAfterDiscount,
                        TotalAfterVAT = r.TotalAfterVAT,
                        TotalSales = r.TotalSales,
                        VATPercent = r.VATPercent,
                        VATValue = r.VATValue,
                        //totalpaid
                        TotalPaid = r.TotalPaid,
                        TotalQuantity = r.TotalQuantity,
                        NewCustomer = r.NewCustomer,
                        OLdCustomer = r.OLdCustomer,

                    };
                    listSp.Add(resmap);
                }

            

                return listSp;
            }
            //try
            //{
            //    object[] parameters = { DateFrom.ToString("yyyy-MM-dd"), DateTo.ToString("yyyy-MM-dd"), BranchID};

            //    var SpResult = "[dbo].[SP_SalesStatistics] {0},{1},{2}";
            //    var result = _context.SP_SalesStatisticsDtos
            //                    .FromSqlRaw<SP_SalesStatisticsDto>(SpResult, parameters).ToList();

            //    return result;
            //}
            catch (Exception ex)
            {
                throw new NotImplementedException(ex.ToString());
            }
        }
    }
}

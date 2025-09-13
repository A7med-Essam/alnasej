using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
    public class SP_tblTransOutHDR_SelectSalesShiftRepository : ISP_tblTransOutHDR_SelectSalesShiftRepository
    {
        private readonly ERP_TestContext _context;
        

        public SP_tblTransOutHDR_SelectSalesShiftRepository(ERP_TestContext context)
        {
            _context = context;
        }

        public sp_shift_Dto GetSalesShift(DateTime DateFrom, DateTime DateTo, Int32 BranchID)
        {
            //try
            //{
            //    object[] parameters = {  DateFrom.ToString("yyyy-MM-dd"), DateTo.ToString("yyyy-MM-dd") , BranchID };

            //    var SpResult = "[dbo].[SP_tblTransOutHDR_SelectSalesShift] {0},{1},{2}";
            //    var result = _context.SP_tblTransOutHDR_SelectSalesShiftDtos
            //                    .FromSqlRaw<SP_tblTransOutHDR_SelectSalesShiftDto>(SpResult, parameters).ToList();

            //    return result;
            //}
            try
            {
                object[] parameters = { DateFrom.ToString("yyyy-MM-dd"), DateTo.ToString("yyyy-MM-dd"), BranchID };
                List<SP_tblTransOutHDR_SelectSalesShiftDto> listSp = new List<SP_tblTransOutHDR_SelectSalesShiftDto>();
                var SpResult = "[dbo].[SP_tblTransOutHDR_SelectSalesShift] @DateFrom,@DateTo,@BranchID";
var df=DateFrom.ToString("yyyy-MM-dd");
var dt=DateTo.ToString("yyyy-MM-dd");
                var result = _context.GetDynamicResult(SpResult, 
                    new SqlParameter("@DateFrom", df),
                    new SqlParameter("@DateTo", dt), 
                    new SqlParameter("@BranchID", BranchID));

                var connection = _context.Database.GetDbConnection();
                if(connection.State==ConnectionState.Closed)
                     connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = SpResult;
                command.CommandType = CommandType.Text;
                DateTime dtFrom = DateTime.ParseExact(DateFrom.ToString("yyyy-MM-dd"), "yyyy-MM-dd", CultureInfo.InvariantCulture);
                DateTime dtTo = DateTime.ParseExact(DateTo.ToString("yyyy-MM-dd"), "yyyy-MM-dd", CultureInfo.InvariantCulture);
                command.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DateFrom", dt));
                command.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@DateTo", df));
                command.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@BranchID", BranchID));

                var rdr = command.ExecuteReader();

                // Create a DataReader  
                //DbDataReader rdr = command.ExecuteReader();

                List<TotalSalesDto> totalSales = new List<TotalSalesDto>();

                //foreach (var r in result)
                //{

                var resmap = new sp_shift_Dto()
                {
                    TotalSales = new List<TotalSalesDto>(),
                    CanceledSales = new List<CanceledSales>(),
                    ReadySales= new List<TotalSalesDto>(),
                    CashCollection= new List<CashCollectionDto>()

                };

                while (rdr.Read())
                {

                    resmap.TotalSales.Add(new TotalSalesDto{
                        OriginalValue = rdr.GetDouble(0),
                    TotalDiscount = rdr.GetDouble(1),
                    TaxPercent = rdr.GetFloat(2),
                    NetValue = rdr.GetDouble(3),
                    TotalVat = rdr.GetDouble(4),
                    TotalValue = rdr.GetDouble(5),
               });
                }

rdr.NextResult();
                while (rdr.Read())
                {

                 
resmap.ReadySales.Add(new TotalSalesDto{
             OriginalValue = rdr.GetDouble(0),
                    TotalDiscount = rdr.GetDouble(1),
                    TaxPercent = rdr.GetFloat(2),
                    NetValue = rdr.GetDouble(3),
                    TotalVat = rdr.GetDouble(4),
                    TotalValue = rdr.GetDouble(5),
                                });




                }



                rdr.NextResult();

                while (rdr.Read())
                {

                    
                     resmap.CanceledSales.Add(new CanceledSales{
                Total=rdr.GetDouble(0),
                TotalSales=rdr.GetDouble(1),
                TotalDiscount=rdr.GetDouble(2),
                TotalAfterDiscount=rdr.GetDouble(3),
VATPercent=rdr.GetFloat(4),
VATValue=rdr.GetDouble(5),
TotalAfterVAT=rdr.GetDouble(6)
                     });


                }
                rdr.NextResult();

                while (rdr.Read())
                {

resmap.CashCollection.Add(new CashCollectionDto{
                    PaymentTypeID = rdr.GetInt32(0),
                    PaymentTypeEn = rdr.GetString(1),
                    PaymentTypeAr = rdr.GetString(2),
                    TotalValue = rdr.GetDecimal(3),
                        });
                }

                //    {
                //        CashCollectionDto = new CashCollectionDto()
                //        {
                //            PaymentTypeAr = r.CashCollectionDto.PaymentTypeAr,
                //            PaymentTypeEn = r.CashCollectionDto.PaymentTypeEn,
                //            PaymentTypeID = r.CashCollectionDto.PaymentTypeID,
                //            TotalValue = r.CashCollectionDto.TotalValue,

                //        },
                //        CustomSalesShiftDto = new CustomSalesShiftDto()
                //        {
                //            TotalValue = r.CustomSalesShiftDto.TotalValue,
                //            TotalAfterDiscount = r.CustomSalesShiftDto.TotalAfterDiscount,
                //            TotalAfterVAT = r.CustomSalesShiftDto.TotalAfterVAT,
                //            TotalDiscount = r.CustomSalesShiftDto.TotalDiscount,
                //            TotalSales = r.CustomSalesShiftDto.TotalSales,
                //            VATValue = r.CustomSalesShiftDto.VATValue,

                //        },
                //        ReadySalesShiftDto = new ReadySalesShiftDto()
                //        {
                //            TotalValue = r.ReadySalesShiftDto.TotalValue,
                //            TotalAfterDiscount = r.ReadySalesShiftDto.TotalAfterDiscount,
                //            TotalAfterVAT = r.ReadySalesShiftDto.TotalAfterVAT,
                //            TotalDiscount = r.ReadySalesShiftDto.TotalDiscount,
                //            TotalSales = r.ReadySalesShiftDto.TotalSales,
                //            VATValue = r.ReadySalesShiftDto.VATValue,


                //        },
                //        // branch
                //        FName = r.FName,
                //        FNameA = r.FNameA,
                //        //company
                //        ArabicName = r.ArabicName,
                //        EnglishName = r.EnglishName,
                //        ArabicAddress = r.ArabicAddress,
                //        EnglishAddress = r.EnglishAddress,

                //    };
                //    listSp.Add(resmap);
                //}


                //return new PaginationObject<SP_tblTransOutHDR_SelectSalesShiftDto>(listSp, listSp.Count());
                return resmap;

            }
            catch (Exception ex)
            {
                throw new NotImplementedException(ex.ToString());
            }
        }
    }
}

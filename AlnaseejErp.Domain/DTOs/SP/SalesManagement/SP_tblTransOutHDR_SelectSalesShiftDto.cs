using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.SalesManagement
{
    public class SP_tblTransOutHDR_SelectSalesShiftDto
    {  
        [Key]
        // company
        public string ArabicName { get; set; }
        public string EnglishName { get; set; }
        public string EnglishAddress { get; set; }
        public string ArabicAddress { get; set; }
        // customSales
        public CustomSalesShiftDto CustomSalesShiftDto { get; set; }

        //ReadySales
//        public ReadySalesShiftDto ReadySalesShiftDto { get; set; }

        //CashCollection

        public CashCollectionDto CashCollectionDto { get; set; }
        

        //branch
        public string FName { get; set; }
        public string FNameA { get; set; }



    }


    public class sp_shift_Dto
    {
        public List<TotalSalesDto> TotalSales { get; set; }
        public List<CanceledSales> CanceledSales { get; set; }
        public List<TotalSalesDto> ReadySales { get; set; }
        public List<CashCollectionDto> CashCollection { get; set; }

    }
    public class CanceledSales
    {
        [Key]
        //ReadySales
        public double Total { get; set; }
        public double TotalSales { get; set; }
        public double TotalDiscount { get; set; }
        public double TotalAfterDiscount { get; set; }
        public double VATPercent { get; set; }
        public double VATValue { get; set; }
        public double TotalAfterVAT { get; set; }




    }

    public class CustomSalesShiftDto
    {
        [Key]
        //CustomSales
        public decimal TotalValue { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAfterDiscount { get; set; }
        public decimal VATValue { get; set; }
        public decimal TotalAfterVAT { get; set; }




    }

    public class CashCollectionDto
    {
        [Key]
        //cashCollections
        public int PaymentTypeID { get; set; }
        public string PaymentTypeEn { get; set; }
        public string PaymentTypeAr { get; set; }
        public decimal TotalValue { get; set; }
    }
}
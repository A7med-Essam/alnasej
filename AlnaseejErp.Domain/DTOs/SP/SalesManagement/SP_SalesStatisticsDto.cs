using System.ComponentModel.DataAnnotations;


namespace AlnaseejErp.Domain.DTOs.SP.SalesManagement
{
    public class SP_SalesStatisticsDto
    {
          [Key]
       //ReadySales
        public decimal Total { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAfterDiscount { get; set; }
        public decimal VATPercent { get; set; }
        public decimal VATValue { get; set; }
        public decimal TotalAfterVAT { get; set; }
       // custom -- total 
       public CustomSalesDto CustomSalesDto { get; set; }
       public  TotalSalesDto totalSalesDto { get; set; }

        // totalpaid
        public decimal TotalQuantity { get; set; }
        public decimal TotalPaid { get; set; }

         // new - old customer
        public int   NewCustomer { get; set; }
        public int  OLdCustomer { get; set; }

    }
    public class CustomSalesDto {
        [Key]

        public decimal OriginalValue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TaxPercent { get; set; }
        public decimal NetValue { get; set; }
        public decimal TotalVat { get; set; }
        public decimal TotalValue { get; set; }
    }
    public class TotalSalesDto
    {
        [Key]

        public double OriginalValue { get; set; }
        public double TotalDiscount { get; set; }
        public float TaxPercent { get; set; }
        public double NetValue { get; set; }
        public double TotalVat { get; set; }
        public double TotalValue { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;


namespace AlnaseejErp.Domain.DTOs.SP.SalesManagement
{
    public class SP_tblTransOutHDR_CustomerSummaryDto
    {
          [Key]
       
        public int CustomerNo { get; set; }
        public string CustomerNameEn { get; set; }
        public string CustomerNameAr { get; set; }
        public int BranchID { get; set; }
        public string MobileNo { get; set; }
        public int OrderCount { get; set; } 
        public decimal OrderValues { get;set; }
        public decimal DiscountValues { get; set; }
        public int  ThobeQuantity { get; set; }
        public int  SerwalQuantity { get; set; }
        public int SederyQuantity { get; set; }

       public int DeglaQuantity { get; set; }

    }
}

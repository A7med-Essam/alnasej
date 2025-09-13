using System;
using System.ComponentModel.DataAnnotations;

namespace AlnaseejErp.Domain.DTOs.SP
{
  public  class SP_GetmanOrderHdr_SelectToDeliverDto
    {
        [Key]
        public int fID { get; set; }
        public long HdrID { get; set; }
        public long SalesOrderID { get; set; }
        public int ManualSalesOrderNo { get; set; }
        public int manordertypeid { get; set; }
        public int fCustID { get; set; }
        public int ToBranch { get; set; }
        public string fName { get; set; }
        public string fDesc { get; set; }
        public DateTime fDate { get; set; }
        public double Quantity { get; set; }
        public string BranchNameEn { get; set; }
        public string BranchNameAr { get; set; }
        public string CustomerName { get; set; } 
        public DateTime ValidUntil { get; set; }
        
    }
}

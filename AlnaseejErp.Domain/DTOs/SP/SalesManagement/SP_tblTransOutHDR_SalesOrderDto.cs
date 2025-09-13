using System;
using System.ComponentModel.DataAnnotations;


namespace AlnaseejErp.Domain.DTOs.SP.SalesManagement
{
    public class SP_tblTransOutHDR_SalesOrderDto
    {
        [Key]
        public long SalesOrderNo { get; set; }
        public DateTime SalesOrderDate { get; set; }
        public long? SalesOrderStatus { get; set; }
        public int? CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string fTelephone { get; set; }
        public decimal Quantity { get; set; }
        public decimal Total { get; set; }
        public decimal  Paid { get; set; }
        public decimal  Remain { get; set; }
    }
}

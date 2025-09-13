using System;
using System.ComponentModel.DataAnnotations;


namespace AlnaseejErp.Domain.DTOs.SP.SalesManagement
{
    public class SP_tblTransOutHDR_CustomerDeliveryDto
    {
        [Key]

        public int SalesOrderNo { get; set; }
        public DateTime SalesOrderDate { get; set; }
        public int InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public int CustomerNo { get; set; }
        public string CustomerName { get; set; }
        public double InvoiceValue { get; set; }
        public float PrepaidValue { get; set; } // float is Single
        public double PrepaidValuePercent { get; set; }
        public decimal PaidValue { get; set; }
        public double PaidValuePercent { get; set; }
    }
}
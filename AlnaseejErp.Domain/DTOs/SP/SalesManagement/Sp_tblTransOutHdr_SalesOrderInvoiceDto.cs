using System;
using System.ComponentModel.DataAnnotations;

namespace AlnaseejErp.Domain.DTOs.SP
{
   public class Sp_tblTransOutHdr_SalesOrderInvoiceDto
    { 
       [Key]
          public int InvoiceNo { get; set; }
          public int CustomerNo { get; set; }
          public string CustomerName { get; set; }
          public DateTime InvoiceDate { get; set; }
          public decimal TotalValue { get; set; }
          public float DiscountValue { get; set; }
          public float TotalAfterDiscount { get; set; }
          public float TaxValue { get; set; }
        public float TotalAfetrTax { get; set; }


    }
}

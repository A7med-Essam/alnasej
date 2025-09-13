using System;
using System.ComponentModel.DataAnnotations;

namespace AlnaseejErp.Domain.DTOs.SP
{
   public class Sp_ProductionOrderCostDto
    {
        [Key]
        public int SalesorderNo { get; set; }
        public int ProductionOrderNo { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal PriceAfterDiscount { get; set; }
        public decimal TaxValue { get; set; }
        public decimal PriceAfterTax { get; set; }
        public decimal RawMaterialCost { get; set; }
        public decimal WorkerCost { get; set; }
        

    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SP.SalesManagement
{
    public class SP_tblTransOutHDR_DetailsCostDto
    {
         [Key]
        public int SalesOrderNo { get; set; }
        public DateTime SalesOrderDate { get; set; }
        public int CustomerNo { get; set; }
        public int ItemNo { get; set; }
        public string CustomerName { get; set; }
        public string ItemNameAr { get; set; }
        public string ItemNameEn { get; set; }

        public string UnitNameEn { get; set; }
        public string UnitNameAr { get; set; }
        public decimal Quantity { get; set; }
        public decimal PriceWithVat { get; set; }
        public decimal TotalWithVat { get; set; }
        public decimal PriceWithoutVat { get; set; }
        public decimal TotalWithoutVat { get; set; }
        public decimal ItemDiscountValue { get; set; }
        public decimal ItemNetValue { get; set; }
        public decimal MaterailCost { get; set; }
        public decimal CostPercentFromTotal { get; set; }
        public decimal CostPercentFromNet { get; set; }
        public decimal GrossProfit { get; set; }
        public decimal GrossProfitPercent { get; set; }


    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder
{
    public class SalesOrderCostDto
    {
        public decimal InvoiceTotal { get; set; }
        public decimal InvoiceTotalAfterDiscount { get; set; }
        public decimal TaxValue { get; set; }
        public decimal TaxPercentage { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal UrgentValue { get; set; }

        public List<SalesOrderItemCostDto> SalesOrderItems { get; set; }
    }

    public class SalesOrderItemCostDto
    {
        public long ItemID { get; set; }
        public long FabricID { get; set; }
        public long TatreezID { get; set; }
        public int FrontSize { get; set; }
        public decimal Price { get; set; }
        public bool IsOuterFabric { get; set; }
        public decimal SewingCost { get; set; }
    }
}

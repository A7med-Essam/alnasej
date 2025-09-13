using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VwTotalSalesWithReturn
    {
        public int FCustomerId { get; set; }
        public int FInvId { get; set; }
        public DateTime? FDate { get; set; }
        public long FItemCode { get; set; }
        public float? UnitPrice { get; set; }
        public float? QntS { get; set; }
        public float? QntR { get; set; }
        public float? Discount { get; set; }
        public float? Val { get; set; }
        public int Type { get; set; }
        public int InvType { get; set; }
        public int FPathId { get; set; }
        public int? SupplierId { get; set; }
        public int? SalesMan { get; set; }
        public float? CostRate { get; set; }
        public float? TotalSales { get; set; }
        public float? TotalReturn { get; set; }
        public float? NetSales { get; set; }
        public int BranchId { get; set; }
        public float? TotalCost { get; set; }
    }
}

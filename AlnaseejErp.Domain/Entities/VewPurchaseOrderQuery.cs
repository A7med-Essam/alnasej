using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewPurchaseOrderQuery
    {
        public int OrderNumber { get; set; }
        public long ItemCode { get; set; }
        public float Quantity { get; set; }
        public float Price { get; set; }
        public int FeatureId { get; set; }
        public int UnitId { get; set; }
        public DateTime OrderDate { get; set; }
        public int SupplierCode { get; set; }
    }
}

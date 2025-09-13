using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class PurchaseOrderDtl
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public long ItemId { get; set; }
        public int UnitId { get; set; }
        public int FeatureId { get; set; }
        public float Quantity { get; set; }
        public float Price { get; set; }
        public string Description { get; set; }

        public virtual PurchaseOrderHdr Order { get; set; }
    }
}

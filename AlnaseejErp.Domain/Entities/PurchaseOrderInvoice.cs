using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class PurchaseOrderInvoice
    {
        public int PurchaseOrder { get; set; }
        public long FItemCode { get; set; }
        public int FUnitId { get; set; }
        public int FeatureId { get; set; }
        public float FQuantity { get; set; }
    }
}

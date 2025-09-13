using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewMaintinanceItemInvoice
    {
        public long FItemId { get; set; }
        public long FUnitId { get; set; }
        public long FeatureId { get; set; }
        public double? Quantity { get; set; }
        public double? Price { get; set; }
        public int OrderId { get; set; }
    }
}

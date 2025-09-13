using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VwNegativeBalance
    {
        public long ItemId { get; set; }
        public double? Quantity { get; set; }
        public int StoreId { get; set; }
        public int FeatureId { get; set; }
        public bool LastUnit { get; set; }
        public int FId { get; set; }
    }
}

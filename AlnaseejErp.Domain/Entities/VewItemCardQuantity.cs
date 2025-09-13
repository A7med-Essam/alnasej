using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewItemCardQuantity
    {
        public int StoreId { get; set; }
        public int SubStoreId { get; set; }
        public long ItemId { get; set; }
        public int FeatureId { get; set; }
        public double? Quantity { get; set; }
    }
}

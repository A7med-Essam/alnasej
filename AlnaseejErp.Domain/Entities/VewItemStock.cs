using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewItemStock
    {
        public long ItemId { get; set; }
        public int StoreId { get; set; }
        public int FSubStoreId { get; set; }
        public float? FQuantity { get; set; }
        public int FeatureId { get; set; }
        public string BatchNo { get; set; }
        public float? ItemCost { get; set; }
        public int FUnitId { get; set; }
        public float FRates { get; set; }
        public int FId { get; set; }
        public bool LastUnit { get; set; }
    }
}

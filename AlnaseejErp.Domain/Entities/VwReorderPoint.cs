using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VwReorderPoint
    {
        public int StoreId { get; set; }
        public int ItemId { get; set; }
        public int FeatureId { get; set; }
        public float ReOrderPoint { get; set; }
        public double? StoreBalance { get; set; }
    }
}

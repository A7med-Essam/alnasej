using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewStockByUnit
    {
        public long ItemId { get; set; }
        public int UnitId { get; set; }
        public float Rates { get; set; }
        public float? Quantity { get; set; }
        public int? StoreId { get; set; }
        public float? NewQ { get; set; }
        public float? CostByUnit { get; set; }
        public float? TotalCost { get; set; }
        public int UnitSerial { get; set; }
        public int FeatureId { get; set; }
        public string ExpDate { get; set; }
        public int? SubStoreId { get; set; }
    }
}

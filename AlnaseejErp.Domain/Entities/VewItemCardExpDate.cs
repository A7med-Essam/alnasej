using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewItemCardExpDate
    {
        public DateTime TransDate { get; set; }
        public int TransType { get; set; }
        public long ItemId { get; set; }
        public float? QuantityIn { get; set; }
        public float? RatePriceIn { get; set; }
        public float? QuantityOut { get; set; }
        public float? RatePriceOut { get; set; }
        public int FPosted { get; set; }
        public int TransId { get; set; }
        public int StoreId { get; set; }
        public float? LastCostIn { get; set; }
        public float? LastCostOut { get; set; }
        public int FeatureId { get; set; }
        public int SubStoreId { get; set; }
        public DateTime FExpDate { get; set; }
    }
}

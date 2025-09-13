using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewItemCardItemAnalysis
    {
        public DateTime TransDate { get; set; }
        public int TransType { get; set; }
        public long ItemId { get; set; }
        public float? QuantityIn { get; set; }
        public float? RatePriceIn { get; set; }
        public float? QuantityOut { get; set; }
        public float? RatePriceOut { get; set; }
        public bool FPosted { get; set; }
        public int TransId { get; set; }
        public int YearSerial { get; set; }
        public int StoreId { get; set; }
        public float? LastCostIn { get; set; }
        public float? LastCostOut { get; set; }
        public int FeatureId { get; set; }
        public int SubStoreId { get; set; }
        public int FId { get; set; }
        public bool LastUnit { get; set; }
        public string BatchNo { get; set; }
        public DateTime FExpDate { get; set; }
        public int CustomerId { get; set; }
        public float? Qin { get; set; }
        public float? Qout { get; set; }
        public float? Qreturn { get; set; }
        public int QopeningBalance { get; set; }
        public DateTime TransDateTime { get; set; }
    }
}

using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewTransInOut
    {
        public int FId { get; set; }
        public int FStoreOut { get; set; }
        public int FSubStoreOut { get; set; }
        public int FSubStoreIn { get; set; }
        public int FStoreIn { get; set; }
        public int FSupId { get; set; }
        public int FCustId { get; set; }
        public DateTime FDate { get; set; }
        public string FDesc { get; set; }
        public bool FPosted { get; set; }
        public int FType { get; set; }
        public long FItemId { get; set; }
        public DateTime FExpDate { get; set; }
        public float? QuantityIn { get; set; }
        public float? QuantityOut { get; set; }
        public int FUnitId { get; set; }
        public float CostRate { get; set; }
        public float? UnitRateIn { get; set; }
        public float? UnitRateOut { get; set; }
        public int CostCenter { get; set; }
        public int FeatureId { get; set; }
    }
}

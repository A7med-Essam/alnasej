using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblTransOutBom
    {
        public int Serial { get; set; }
        public long? BomSerial { get; set; }
        public long? ItemId { get; set; }
        public decimal? FQuantity { get; set; }
        public int? UnitId { get; set; }
        public int? FeatureId { get; set; }
        public float CostValue { get; set; }

        public virtual TblTransOutDtl BomSerialNavigation { get; set; }
        public virtual TblItem Item { get; set; }
    }
}

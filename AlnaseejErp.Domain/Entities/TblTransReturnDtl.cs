using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblTransReturnDtl
    {
        public int FId { get; set; }
        public int TransId { get; set; }
        public long ItemId { get; set; }
        public int UnitId { get; set; }
        public int FeatureId { get; set; }
        public float Quantity { get; set; }
        public float Price { get; set; }
        public float CostRate { get; set; }

        public virtual ImFeature Feature { get; set; }
        public virtual TblItem Item { get; set; }
        public virtual TblTransReturnHdr Trans { get; set; }
        public virtual TblSlsUnit Unit { get; set; }
    }
}

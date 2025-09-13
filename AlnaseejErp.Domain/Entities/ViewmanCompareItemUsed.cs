using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewmanCompareItemUsed
    {
        public int OrderId { get; set; }
        public long ItemId { get; set; }
        public int UnitId { get; set; }
        public int FeatureId { get; set; }
        public float? Qstandard { get; set; }
        public float? Qused { get; set; }
        public float Qadd { get; set; }
        public float Qretunred { get; set; }
        public float? Qdiff { get; set; }
    }
}

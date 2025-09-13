using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewOrderItem
    {
        public long ItemCode { get; set; }
        public int FeatureId { get; set; }
        public int FUnitId { get; set; }
        public int? FGroupId { get; set; }
    }
}

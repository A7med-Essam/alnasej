using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewmanCostofItemUsed
    {
        public int OrderId { get; set; }
        public int ItemProducedId { get; set; }
        public int ItemId { get; set; }
        public int UnitId { get; set; }
        public int FeatureId { get; set; }
        public float? Qused { get; set; }
        public float CostUsed { get; set; }
    }
}

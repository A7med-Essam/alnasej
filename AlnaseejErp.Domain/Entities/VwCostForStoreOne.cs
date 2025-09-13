using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VwCostForStoreOne
    {
        public int FInvId { get; set; }
        public long FItemCode { get; set; }
        public float? CostRateStoreOneMultiplyByLastQuantity { get; set; }
    }
}

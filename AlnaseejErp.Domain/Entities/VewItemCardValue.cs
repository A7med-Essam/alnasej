using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewItemCardValue
    {
        public long ItemId { get; set; }
        public double? QuantityIn { get; set; }
        public double? QuantityInValue { get; set; }
        public double? QuantityOut { get; set; }
        public double? QuantityOutValue { get; set; }
        public DateTime TransDate { get; set; }
    }
}

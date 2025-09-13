using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewPhysicalCountArabi
    {
        public int? FGroupId { get; set; }
        public int? FSupplierId { get; set; }
        public long ItemId { get; set; }
        public double? Quantity { get; set; }
        public float Cost { get; set; }
        public decimal Price { get; set; }
    }
}

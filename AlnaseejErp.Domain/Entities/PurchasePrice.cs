using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class PurchasePrice
    {
        public int Serial { get; set; }
        public int BranchId { get; set; }
        public long ItemId { get; set; }
        public float Price { get; set; }
        public bool FixedPrice { get; set; }
        public float Discount { get; set; }
    }
}

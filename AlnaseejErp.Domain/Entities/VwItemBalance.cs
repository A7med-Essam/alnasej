using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VwItemBalance
    {
        public int? StoreId { get; set; }
        public int GroupId { get; set; }
        public long ItemId { get; set; }
        public float? FQuantity { get; set; }
        public DateTime? FExpDate { get; set; }
    }
}

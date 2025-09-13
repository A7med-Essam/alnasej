using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class StoreSafty
    {
        public int GroupCode { get; set; }
        public string GroupNamne { get; set; }
        public long ItemCode { get; set; }
        public string ItemName { get; set; }
        public double? Balance { get; set; }
        public int? SaftyPoint { get; set; }
        public int? Reorderpoint { get; set; }
    }
}

using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewallItem
    {
        public long? FItemId { get; set; }
        public int? FStoreId { get; set; }
        public int? FSubStoreId { get; set; }
        public float? FQuantity { get; set; }
        public int? FGroupId { get; set; }
    }
}

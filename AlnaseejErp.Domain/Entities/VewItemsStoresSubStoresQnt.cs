using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewItemsStoresSubStoresQnt
    {
        public int StoreId { get; set; }
        public int? SubStoreId { get; set; }
        public long ItemId { get; set; }
        public float Quantity { get; set; }
        public int FeatureId { get; set; }
        public string BatchNo { get; set; }
    }
}

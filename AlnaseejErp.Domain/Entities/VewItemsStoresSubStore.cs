using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewItemsStoresSubStore
    {
        public int StoreId { get; set; }
        public int? SubStoreId { get; set; }
        public long ItemId { get; set; }
    }
}

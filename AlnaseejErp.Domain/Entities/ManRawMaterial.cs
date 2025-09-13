using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ManRawMaterial
    {
        public int OrderId { get; set; }
        public long ItemId { get; set; }
        public int UnitId { get; set; }
        public int FeatureId { get; set; }
        public DateTime FExpDate { get; set; }
        public float FQuantity { get; set; }
        public float FRate { get; set; }
        public int StoreId { get; set; }
        public int StoreOperationId { get; set; }
        public int LineId { get; set; }
        public int SalesOrderId { get; set; }
        public int TransferDocId { get; set; }
        public bool Posted { get; set; }
        public int SubStoreId { get; set; }
        public int SubStoreOperationId { get; set; }
        public int Serial { get; set; }
    }
}

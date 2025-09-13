using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewItemBalance
    {
        public long FItemId { get; set; }
        public int FBranchId { get; set; }
        public int FStoreId { get; set; }
        public int FSubStoreId { get; set; }
        public DateTime FExpDate { get; set; }
        public int FeatureId { get; set; }
        public string BatchNo { get; set; }
        public float FQuantity { get; set; }
    }
}

using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblItemsStore
    {
        public long FId { get; set; }
        public int? FBranchId { get; set; }
        public int? FStoreId { get; set; }
        public int? FSubStoreId { get; set; }
        public long? FItemId { get; set; }
        public float? FQuantity { get; set; }
        public decimal? FItemRate { get; set; }
        public decimal? FItemTax { get; set; }
        public decimal? FItemDisc { get; set; }
        public DateTime? FExpDate { get; set; }
        public decimal? FMinVal { get; set; }
        public decimal? FMaxVal { get; set; }
        public int? FUserId { get; set; }
        public DateTime? FRepDate { get; set; }
        public bool? FReplicated { get; set; }
        public int FeatureId { get; set; }
        public string SerialNumber { get; set; }
        public string BatchNo { get; set; }

        public virtual TblItem FItem { get; set; }
        public virtual ImFeature Feature { get; set; }
    }
}

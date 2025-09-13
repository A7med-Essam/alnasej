using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblInventoryDtl
    {
        public int InvId { get; set; }
        public long ItemId { get; set; }
        public int UnitId { get; set; }
        public int FeatureId { get; set; }
        public float StoreQuantity { get; set; }
        public float ActualQuantity { get; set; }
        public float DifferenceQuantity { get; set; }
        public float Cost { get; set; }

        public virtual TblInventoryHdr Inv { get; set; }
        public virtual TblItem Item { get; set; }
    }
}

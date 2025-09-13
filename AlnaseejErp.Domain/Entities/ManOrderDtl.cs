using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ManOrderDtl
    {
        public long HdrId { get; set; }
        public int ItemProducedId { get; set; }
        public string FDesc { get; set; }
        public float FQuantity { get; set; }
        public float FQuantityProduced { get; set; }
        public float FQuantityRejected { get; set; }
        public bool ExtraItem { get; set; }
        public int StoreIdproduced { get; set; }
        public int SubStoreIdproduced { get; set; }
        public int StoreIdrejected { get; set; }
        public int SubStoreIdrejected { get; set; }
        public float FQuantityProducedCostActual { get; set; }
        public float FQuantityProducedCostStandard { get; set; }
        public float FQuantityRejectedCostActual { get; set; }
        public float FQuantityRejectedCostStandard { get; set; }
        public float FQuantityProducedPrevious { get; set; }
        public float FQuantityProducedRemain { get; set; }
        public float FQuantityProducedCurrent { get; set; }
        public float FQuantityRejectedPrevious { get; set; }
        public float FQuantityRejectedRemain { get; set; }
        public float FQuantityRejectedCurrent { get; set; }
        public long? FRow { get; set; }
        public int LineId { get; set; }

        public virtual ManOrderHdr Hdr { get; set; }
    }
}

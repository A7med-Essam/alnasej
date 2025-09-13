using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ManOrderDtlBarcode
    {
        public int Serial { get; set; }
        public long HdrId { get; set; }
        public int ItemProducedId { get; set; }
        public string BarCode { get; set; }
        public bool Completed { get; set; }
        public bool Rejected { get; set; }
        public float CostActual { get; set; }
        public float CostStandard { get; set; }

        public virtual ManOrderHdr Hdr { get; set; }
    }
}

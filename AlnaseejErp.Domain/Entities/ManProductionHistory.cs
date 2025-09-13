using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ManProductionHistory
    {
        public int Serial { get; set; }
        public int LineId { get; set; }
        public int StepId { get; set; }
        public int OrderId { get; set; }
        public long ItemId { get; set; }
        public DateTime FromTime { get; set; }
        public DateTime ToTime { get; set; }
        public string FDesc { get; set; }
        public bool BDone { get; set; }
        public bool BDoneItemProduction { get; set; }
        public string Barcode { get; set; }
        public bool Rejected { get; set; }
        public float RawMaterialCost { get; set; }
    }
}

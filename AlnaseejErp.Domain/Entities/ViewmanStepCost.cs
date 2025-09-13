using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewmanStepCost
    {
        public string Barcode { get; set; }
        public int OrderId { get; set; }
        public int StepId { get; set; }
        public int ItemId { get; set; }
        public DateTime FromTime { get; set; }
        public DateTime ToTime { get; set; }
        public int? DiffMin { get; set; }
        public double? StepMachineCost { get; set; }
        public double? StepWorkerCost { get; set; }
        public bool BDone { get; set; }
        public bool Rejected { get; set; }
        public float RawMaterialCost { get; set; }
    }
}

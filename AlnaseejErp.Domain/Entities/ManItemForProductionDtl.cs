using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ManItemForProductionDtl
    {
        public int HdrId { get; set; }
        public long ItemId { get; set; }
        public int UnitId { get; set; }
        public int FeatureId { get; set; }
        public string FExpDate { get; set; }
        public int StepId { get; set; }
        public float FRate { get; set; }
        public string FDesc { get; set; }
        public bool FPosted { get; set; }
        public float StandardQ { get; set; }
        public float LostPercent { get; set; }
        public float? FQuantity { get; set; }
        public float? FLastQuanity { get; set; }
        public bool Selected { get; set; }
        public int Serial { get; set; }

        public virtual ManItemForProductionHdr Hdr { get; set; }
    }
}

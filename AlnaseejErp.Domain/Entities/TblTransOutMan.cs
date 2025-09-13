using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblTransOutMan
    {
        public int FId { get; set; }
        public long FTransDtlId { get; set; }
        public long FItemId { get; set; }
        public int Seq { get; set; }
        public int PropertyId { get; set; }
        public float FValue { get; set; }
        public DateTime FExpDate { get; set; }
        public int FeatureId { get; set; }
        public string FDesc { get; set; }
        public int FValueInvoice { get; set; }

        public virtual TblTransOutDtl FTransDtl { get; set; }
        public virtual ManItemProperty Property { get; set; }
    }
}

using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ManItemPropertyDtl1
    {
        public int DtlId1 { get; set; }
        public int DtlId { get; set; }
        public float FromValue { get; set; }
        public float ToValue { get; set; }
        public float FValue { get; set; }

        public virtual ManItemPropertyDtl Dtl { get; set; }
    }
}

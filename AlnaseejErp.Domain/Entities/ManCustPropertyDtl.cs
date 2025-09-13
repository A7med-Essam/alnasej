using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ManCustPropertyDtl
    {
        public int DtlId { get; set; }
        public int HdrId { get; set; }
        public int PropertyId { get; set; }
        public float FValue { get; set; }
        public bool CalcType { get; set; }
        public bool Selected { get; set; }

        public virtual ManCustPropertyHdr Hdr { get; set; }
    }
}

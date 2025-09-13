using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ManItemPropertyDtl
    {
        public ManItemPropertyDtl()
        {
            ManItemPropertyDtl1s = new HashSet<ManItemPropertyDtl1>();
        }

        public int DtlId { get; set; }
        public int HdrId { get; set; }
        public int PropertyId { get; set; }
        public bool CalcType { get; set; }
        public bool Selected { get; set; }

        public virtual ManItemPropertyHdr Hdr { get; set; }
        public virtual ICollection<ManItemPropertyDtl1> ManItemPropertyDtl1s { get; set; }
    }
}

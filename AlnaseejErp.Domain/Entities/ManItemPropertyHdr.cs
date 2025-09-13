using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ManItemPropertyHdr
    {
        public ManItemPropertyHdr()
        {
            ManItemPropertyDtls = new HashSet<ManItemPropertyDtl>();
        }

        public int HdrId { get; set; }
        public long ItemId { get; set; }
        public float FHdrValue { get; set; }

        public virtual ICollection<ManItemPropertyDtl> ManItemPropertyDtls { get; set; }
    }
}

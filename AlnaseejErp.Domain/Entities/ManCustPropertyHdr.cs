using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ManCustPropertyHdr
    {
        public ManCustPropertyHdr()
        {
            ManCustPropertyDtls = new HashSet<ManCustPropertyDtl>();
        }

        public int HdrId { get; set; }
        public int CustId { get; set; }
        public float FHdrValue { get; set; }

        public virtual ICollection<ManCustPropertyDtl> ManCustPropertyDtls { get; set; }
    }
}

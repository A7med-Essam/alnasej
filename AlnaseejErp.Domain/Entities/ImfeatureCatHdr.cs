using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ImfeatureCatHdr
    {
        public ImfeatureCatHdr()
        {
            ImfeatureCatDtls = new HashSet<ImfeatureCatDtl>();
        }

        public int FeatureHdrId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public bool IsSystem { get; set; }

        public virtual ICollection<ImfeatureCatDtl> ImfeatureCatDtls { get; set; }
    }
}

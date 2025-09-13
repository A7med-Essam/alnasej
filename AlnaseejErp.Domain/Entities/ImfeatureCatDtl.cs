using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ImfeatureCatDtl
    {
        public ImfeatureCatDtl()
        {
            ImFeature1s = new HashSet<ImFeature1>();
        }

        public int FeatureDtlId { get; set; }
        public int FeatureHdrId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public bool IsSystem { get; set; }
        public bool IsDefault { get; set; }

        public virtual ImfeatureCatHdr FeatureHdr { get; set; }
        public virtual ICollection<ImFeature1> ImFeature1s { get; set; }
    }
}

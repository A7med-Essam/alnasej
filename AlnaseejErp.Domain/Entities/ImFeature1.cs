using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ImFeature1
    {
        public int FeatureId { get; set; }
        public int FeatureHdrId { get; set; }
        public int FeatureDtlId { get; set; }
        public bool App { get; set; }
        public bool IsSystem { get; set; }

        public virtual ImFeature Feature { get; set; }
        public virtual ImfeatureCatDtl FeatureDtl { get; set; }
    }
}

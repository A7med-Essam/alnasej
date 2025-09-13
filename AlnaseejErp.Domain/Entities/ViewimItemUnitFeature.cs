using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewimItemUnitFeature
    {
        public long FItemId { get; set; }
        public int FUnitId { get; set; }
        public int FeatureId { get; set; }
        public float FRate { get; set; }
        public string FBarCode { get; set; }
    }
}

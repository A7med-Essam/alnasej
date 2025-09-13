using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VwinOutSummationQuantityArabi
    {
        public int FBranchId { get; set; }
        public long FItemId { get; set; }
        public int FUnitId { get; set; }
        public int FeatureId { get; set; }
        public int? OpiningBalnce { get; set; }
        public double? QuantityIn { get; set; }
        public double? QuantityOut { get; set; }
        public string FBarCode { get; set; }
    }
}

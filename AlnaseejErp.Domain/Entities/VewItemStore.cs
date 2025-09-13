using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewItemStore
    {
        public int? FStoreId { get; set; }
        public long? FItemId { get; set; }
        public double? Quant { get; set; }
        public decimal? FMinVal { get; set; }
        public decimal? FMaxVal { get; set; }
    }
}

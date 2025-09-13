using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewSoldItem
    {
        public long FId { get; set; }
        public int? ItemCount { get; set; }
        public int FeatureId { get; set; }
        public double ItemQnty { get; set; }
        public int FType { get; set; }
        public int FStoreId { get; set; }
        public int FSubStoreId { get; set; }
    }
}

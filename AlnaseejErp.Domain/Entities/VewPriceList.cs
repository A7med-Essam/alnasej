using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewPriceList
    {
        public int PriceType { get; set; }
        public long? ItemId { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? PackagePrice { get; set; }
    }
}

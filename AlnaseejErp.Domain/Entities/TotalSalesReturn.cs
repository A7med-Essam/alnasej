using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TotalSalesReturn
    {
        public DateTime? FDate { get; set; }
        public int FPlayer { get; set; }
        public double? Sales { get; set; }
        public float? Ret { get; set; }
        public int? Cust { get; set; }
        public double? Colect { get; set; }
    }
}

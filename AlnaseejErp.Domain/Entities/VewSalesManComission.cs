using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewSalesManComission
    {
        public DateTime FDate { get; set; }
        public int FPlayer { get; set; }
        public float? SumOfSales { get; set; }
        public double? SumOfreturn { get; set; }
        public int? Supplier { get; set; }
    }
}

using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VwGlFinalList
    {
        public long FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public decimal? SumDbefore { get; set; }
        public decimal? SumCbefore { get; set; }
        public decimal? SumDtrans { get; set; }
        public decimal? SumCtrans { get; set; }
    }
}

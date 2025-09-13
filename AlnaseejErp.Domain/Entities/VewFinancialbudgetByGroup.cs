using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewFinancialbudgetByGroup
    {
        public int TermId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public decimal? Actual { get; set; }
        public double? Expected { get; set; }
        public decimal PreviousActualYear { get; set; }
        public int? FMonth { get; set; }
        public int? FYear { get; set; }
        public int FState { get; set; }
        public long AccId { get; set; }
    }
}

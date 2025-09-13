using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewFaTotalDepSummary
    {
        public int AssetDtlId { get; set; }
        public string FNameA { get; set; }
        public double? AssetValInSatartOfPeriod { get; set; }
        public double ValueAddedInPeriod { get; set; }
        public decimal Total { get; set; }
        public float Dep { get; set; }
        public decimal DepInPeriod { get; set; }
        public float? DepPeforPeriod { get; set; }
        public int TotalDep { get; set; }
        public int Net { get; set; }
        public string FName { get; set; }
        public int FPeriodId { get; set; }
    }
}

using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewSalesMenPlan
    {
        public string FNameA { get; set; }
        public double? PlanValue { get; set; }
        public DateTime FMonthFrom { get; set; }
        public string AsType { get; set; }
    }
}

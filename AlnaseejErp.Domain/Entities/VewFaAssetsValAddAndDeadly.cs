using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewFaAssetsValAddAndDeadly
    {
        public int FPeriodId { get; set; }
        public int AssetDtlId { get; set; }
        public decimal DeptValue { get; set; }
        public double MaintenanceValue { get; set; }
        public float? BeforDep { get; set; }
    }
}

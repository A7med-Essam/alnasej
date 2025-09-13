using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewHrAccount
    {
        public int SalaryId { get; set; }
        public int EmpId { get; set; }
        public int DepartmentId { get; set; }
        public long FId { get; set; }
        public int ItemId { get; set; }
        public float? Total { get; set; }
        public int SectionId { get; set; }
        public int CostCenterId { get; set; }
    }
}

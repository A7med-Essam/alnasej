using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class CshrStatus
    {
        public int EmpId { get; set; }
        public DateTime Fdate { get; set; }
        public double? TotalCash { get; set; }
        public float? TotalCredit { get; set; }
    }
}

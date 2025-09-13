using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewVac
    {
        public int EmpId { get; set; }
        public string FNameA { get; set; }
        public string VavName { get; set; }
        public DateTime FDate1 { get; set; }
        public DateTime FDate2 { get; set; }
        public int FValue { get; set; }
        public float? Deported { get; set; }
        public int? VacCount { get; set; }
        public float? FRemain { get; set; }
    }
}

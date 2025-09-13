using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ManFixType
    {
        public int FixTypeId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string FDesc { get; set; }
        public float FValue { get; set; }
        public int DaysNumber { get; set; }
    }
}

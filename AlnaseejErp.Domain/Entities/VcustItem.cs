using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VcustItem
    {
        public int EntityId { get; set; }
        public DateTime FPayDate { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public float? FPayValue { get; set; }
        public float? LocalVal { get; set; }
        public int Type { get; set; }
    }
}

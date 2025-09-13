using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VwItemsUnit
    {
        public int FId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public long FItemId { get; set; }
        public float FRate { get; set; }
        public float FRates { get; set; }
        public bool LastUnit { get; set; }
    }
}

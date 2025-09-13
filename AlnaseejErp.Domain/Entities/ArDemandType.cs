using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ArDemandType
    {
        public int DemandTypeId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public long AccountId { get; set; }
        public string FDesc { get; set; }
    }
}

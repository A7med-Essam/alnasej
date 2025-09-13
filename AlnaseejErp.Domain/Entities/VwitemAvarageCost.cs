using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VwitemAvarageCost
    {
        public long FitemId { get; set; }
        public decimal? AverageCost { get; set; }
    }
}

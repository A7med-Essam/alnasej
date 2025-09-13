using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VwTotalCost
    {
        public int FItemId { get; set; }
        public decimal FCostRate { get; set; }
        public double? Q { get; set; }
        public double? TotalCost { get; set; }
    }
}

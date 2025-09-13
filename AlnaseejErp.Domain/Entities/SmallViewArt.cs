using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class SmallViewArt
    {
        public int FilmId { get; set; }
        public double? TotalExpense { get; set; }
        public float SharePercent { get; set; }
        public double? TotalPrePaid { get; set; }
        public double? Revenue { get; set; }
    }
}

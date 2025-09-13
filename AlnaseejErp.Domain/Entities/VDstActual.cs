using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VDstActual
    {
        public int? YearY { get; set; }
        public int? MonthM { get; set; }
        public long FItemCode { get; set; }
        public int FUnitId { get; set; }
        public float ActQntysUm { get; set; }
        public DateTime FDate { get; set; }
        public float ActPriceSum { get; set; }
        public int FTypeId { get; set; }
        public int FPlayer { get; set; }
    }
}

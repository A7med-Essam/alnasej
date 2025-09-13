using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblSlsItemUnit
    {
        public int FId { get; set; }
        public long FItemId { get; set; }
        public int FUnitId { get; set; }
        public float FRate { get; set; }
        public float FRates { get; set; }
        public bool LastUnit { get; set; }

        public virtual TblItem FItem { get; set; }
        public virtual TblSlsUnit FUnit { get; set; }
    }
}

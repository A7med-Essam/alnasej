using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewBdgExpected
    {
        public int TermId { get; set; }
        public double? BdgValueDebit { get; set; }
        public double? BdgValueCredit { get; set; }
        public int FYear { get; set; }
    }
}

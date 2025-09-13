using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewCashTran
    {
        public int BranchId { get; set; }
        public DateTime FDate { get; set; }
        public float? Val { get; set; }
    }
}

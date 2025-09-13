using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewmanSalesOrder
    {
        public int FId { get; set; }
        public DateTime FDate { get; set; }
        public int FCustId { get; set; }
        public int FBranchId { get; set; }
        public float FInvValue { get; set; }
        public float Paid { get; set; }
        public float? Remain { get; set; }
    }
}

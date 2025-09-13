using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class CompaireSalesMnSalesOverPeriodHelp
    {
        public float? ItemInvValue { get; set; }
        public int FInvId { get; set; }
        public DateTime FDate { get; set; }
        public int FPlayer { get; set; }
        public long FItemCode { get; set; }
        public bool FTransed { get; set; }
        public int FBranchId { get; set; }
        public int? FSupplierId { get; set; }
    }
}

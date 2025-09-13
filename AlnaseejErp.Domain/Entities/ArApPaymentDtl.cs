using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ArApPaymentDtl
    {
        public int Id { get; set; }
        public int? FPayCode { get; set; }
        public int? FPayInvoice { get; set; }
        public DateTime? PayInvDate { get; set; }
        public decimal? FPayAmount { get; set; }
        public bool? FDeleted { get; set; }
        public DateTime? FRepDate { get; set; }
        public int? FBranchId { get; set; }
        public bool? FReplicated { get; set; }
        public int TypeId { get; set; }
        public int PrePaidId { get; set; }

        public virtual ArApPaymentHdr FPayCodeNavigation { get; set; }
    }
}

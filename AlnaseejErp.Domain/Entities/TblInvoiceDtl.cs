using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblInvoiceDtl
    {
        public int FId { get; set; }
        public int FInvId { get; set; }
        public long FItemCode { get; set; }
        public string FItemName { get; set; }
        public string FExpDate { get; set; }
        public float FQuantity { get; set; }
        public decimal FPrice { get; set; }
        public float FDisc { get; set; }
        public decimal FNet { get; set; }
        public int FRest { get; set; }
        public int FUnitId { get; set; }
        public float FRate { get; set; }
        public float FLastQuant { get; set; }
        public int FUserId { get; set; }
        public int FeatureId { get; set; }
        public int PurchaseRequestId { get; set; }

        public virtual TblInvoice FInv { get; set; }
        public virtual TblItem FItemCodeNavigation { get; set; }
        public virtual ImFeature Feature { get; set; }
    }
}

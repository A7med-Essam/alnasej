using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblInvoice
    {
        public TblInvoice()
        {
            TblInvoiceDtls = new HashSet<TblInvoiceDtl>();
        }

        public int FInvId { get; set; }
        public string FInvDesc { get; set; }
        public DateTime? FInvDate { get; set; }
        public int? FInvSupplier { get; set; }
        public decimal FInvTotal { get; set; }
        public decimal FNet { get; set; }
        public decimal FInvValue { get; set; }
        public float FDiscPerc { get; set; }
        public decimal FDiscVal { get; set; }
        public float FTaxPerc { get; set; }
        public decimal FTaxVal { get; set; }
        public int FCurrency { get; set; }
        public decimal Rate { get; set; }
        public decimal? FLocalValue { get; set; }
        public decimal? FInvPaid { get; set; }
        public decimal? FInvRemain { get; set; }
        public bool? FInvClosed { get; set; }
        public byte? FInvType { get; set; }
        public string FPurCode { get; set; }
        public int? FDocNo { get; set; }
        public DateTime? FDueDate { get; set; }
        public float FTransport { get; set; }
        public float FExtra { get; set; }
        public bool? FDeleted { get; set; }
        public int? FGroup { get; set; }
        public string FHdr { get; set; }
        public DateTime? FRepDate { get; set; }
        public int FBranchId { get; set; }
        public bool? FReplicated { get; set; }
        public bool FPosted { get; set; }
        public int FType { get; set; }
        public int FUserId { get; set; }
        public float FInvPaidLocal { get; set; }
        public float? FInvRemainLocal { get; set; }
        public int CostCenterId { get; set; }
        public int CostCenterId2 { get; set; }
        public int ReceivePurchOrderId { get; set; }
        public string FInvNumber { get; set; }
        public int PurchOrderId { get; set; }
        public int Lcno { get; set; }
        public decimal FCommerceTax { get; set; }
        public float FCommercePerc { get; set; }
        public int PurchaseOrder { get; set; }
        public bool LomarRp { get; set; }
        public decimal? AddedTaxPercent { get; set; }
        public decimal? AddedTaxValue { get; set; }

        public virtual ICollection<TblInvoiceDtl> TblInvoiceDtls { get; set; }
    }
}

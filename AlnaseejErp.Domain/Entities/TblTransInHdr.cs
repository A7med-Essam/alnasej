using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblTransInHdr
    {
        public TblTransInHdr()
        {
            TblTransInDtls = new HashSet<TblTransInDtl>();
        }

        public int FId { get; set; }
        public int BranchId { get; set; }
        public int FStoreIn { get; set; }
        public int FSubStoreIn { get; set; }
        public int FSupId { get; set; }
        public int FCustId { get; set; }
        public int FStoreOut { get; set; }
        public int FSubStoreOut { get; set; }
        public DateTime FDate { get; set; }
        public DateTime FDuedate { get; set; }
        public string FDesc { get; set; }
        public bool FPosted { get; set; }
        public int FUserId { get; set; }
        public int FType { get; set; }
        public decimal FInvTotal { get; set; }
        public decimal FNet { get; set; }
        public decimal FInvValue { get; set; }
        public float FDiscPerc { get; set; }
        public decimal FDiscVal { get; set; }
        public float FTaxPerc { get; set; }
        public decimal FTaxVal { get; set; }
        public float FTax2Perc { get; set; }
        public decimal FTax2Val { get; set; }
        public int InvId { get; set; }
        public int Currency { get; set; }
        public decimal Rate { get; set; }
        public decimal? NetValue { get; set; }
        public decimal? NetValueLocal { get; set; }
        public bool FPostedPrice { get; set; }
        public string OrderNo { get; set; }
        public bool LabRecivePost { get; set; }
        public bool LabTestPost { get; set; }
        public int JournalId { get; set; }
        public int OrderId { get; set; }
        public int ReceivInvoiceId { get; set; }
        public bool FPostedToPrice { get; set; }
        public int CreditId { get; set; }
        public int SupplimentOrderId { get; set; }
        public float TotalExpense { get; set; }
        public DateTime TransDate { get; set; }
        public int TransferDocId { get; set; }
        public int ManOrderId { get; set; }
        public string ShippingNumber { get; set; }
        public DateTime ShippingDate { get; set; }
        public string Weight { get; set; }
        public string NumberOfPieces { get; set; }
        public bool Evaluated { get; set; }
        public bool RecivedBefore { get; set; }
        public int SalesmanId { get; set; }
        public int PostedBy { get; set; }
        public int StatusId { get; set; }
        public string SupplierReceivingNo { get; set; }
        public int CashId { get; set; }
        public string AccountNo { get; set; }
        public bool LomarRp { get; set; }
        public int DayId { get; set; }
        public int Repairmanid { get; set; }
        public int UigId { get; set; }
        public decimal? AddedTaxPercent { get; set; }
        public decimal? AddedTaxValue { get; set; }
        public long SupplierInvoiceNo { get; set; }
        public int PurcahseOrderNo { get; set; }

        public virtual ICollection<TblTransInDtl> TblTransInDtls { get; set; }
    }
}

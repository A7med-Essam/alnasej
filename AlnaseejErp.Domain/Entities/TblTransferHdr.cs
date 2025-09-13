using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblTransferHdr
    {
        public TblTransferHdr()
        {
            TblTransferDtls = new HashSet<TblTransferDtl>();
        }

        public int FId { get; set; }
        public int FStoreIn { get; set; }
        public int FSubStoreIn { get; set; }
        public int FStoreOut { get; set; }
        public int FSubStoreOut { get; set; }
        public DateTime FDate { get; set; }
        public string FDesc { get; set; }
        public bool FPosted { get; set; }
        public int FUserId { get; set; }
        public DateTime TransDate { get; set; }
        public int FromBranch { get; set; }
        public int ToBranch { get; set; }
        public int TypeId { get; set; }
        public int DocTransferId { get; set; }
        public int DocReceiveId { get; set; }
        public int StatusId { get; set; }
        public int ReasonId { get; set; }
        public int ManOrderId { get; set; }
        public int RequestNo { get; set; }
        public int SalesOrderNo { get; set; }
        public bool FReserved { get; set; }
        public int PostedBy { get; set; }
        public long PaymentAccountId { get; set; }
        public float FDiscount { get; set; }
        public float FDiscVal { get; set; }
        public float FTotal { get; set; }
        public float FTax { get; set; }
        public float FTaxVal { get; set; }
        public float FCommerceTax { get; set; }
        public float FCommercePerc { get; set; }
        public int Currency { get; set; }
        public float Rate { get; set; }
        public int CustomerId { get; set; }
        public int ContractId { get; set; }
        public int OriginalContract { get; set; }
        public int SalesmanId { get; set; }
        public string ContractNumber { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int CostingCenterId { get; set; }
        public DateTime LastInvoicedDate { get; set; }
        public float LastInvoiceValue { get; set; }
        public bool InvoicedBefore { get; set; }
        public float FInvValue { get; set; }
        public int RentStatusId { get; set; }
        public string ClosingReason { get; set; }
        public bool LomarRp { get; set; }
        public int JournalId { get; set; }
        public int Manrepid { get; set; }
        public int Transrepairstatus { get; set; }
        public int Returnid { get; set; }

        public virtual ICollection<TblTransferDtl> TblTransferDtls { get; set; }
    }
}

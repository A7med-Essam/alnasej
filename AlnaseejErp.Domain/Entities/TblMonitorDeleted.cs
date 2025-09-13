using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblMonitorDeleted
    {
        public int AutoSerial { get; set; }
        public int FInvId { get; set; }
        public int FCustomerId { get; set; }
        public int FUserId { get; set; }
        public DateTime FDate { get; set; }
        public float FDiscount { get; set; }
        public float FTax { get; set; }
        public decimal FTotal { get; set; }
        public decimal FInvValue { get; set; }
        public decimal FInvPaid { get; set; }
        public decimal FInvRemain { get; set; }
        public string FDescription { get; set; }
        public DateTime FDueDate { get; set; }
        public bool FTransed { get; set; }
        public bool FInvClosed { get; set; }
        public decimal FExtra { get; set; }
        public int FGroup { get; set; }
        public string FHdr { get; set; }
        public DateTime FRepDate { get; set; }
        public int FBranchId { get; set; }
        public bool FReplicated { get; set; }
        public bool FDeleted { get; set; }
        public float FDiscVal { get; set; }
        public float FTaxVal { get; set; }
        public int FPathId { get; set; }
        public int FPriceType { get; set; }
        public int FPlayer { get; set; }
        public bool Credit { get; set; }
        public int FType { get; set; }
        public int FStoreId { get; set; }
        public int FSubStoreId { get; set; }
        public DateTime FHour { get; set; }
        public decimal FPayed { get; set; }
        public decimal FOverplus { get; set; }
        public bool Journal { get; set; }
        public int CostCenterId { get; set; }
        public int FPhaCompanyId { get; set; }
        public bool FCompChk { get; set; }
        public decimal FDifference { get; set; }
        public int FSrvcPro { get; set; }
        public int Currency { get; set; }
        public float Rate { get; set; }
        public float FLocalValue { get; set; }
        public int CrdtCardType { get; set; }
        public float CrdtCardValue { get; set; }
        public float VoucherValue { get; set; }
        public int VoucherItem { get; set; }
        public string VoucherSerial { get; set; }
        public string CrdtCardApprovalNo { get; set; }
        public float CashPaid { get; set; }
        public float FInvPaidLocal { get; set; }
        public float FInvRemainLocal { get; set; }
        public int CostCenterId2 { get; set; }
        public bool DoneCallCare { get; set; }
        public string OrderNo { get; set; }
        public float FCommerceTax { get; set; }
        public int SalesOrderNo { get; set; }
        public int ShiftId { get; set; }
        public int JournalId { get; set; }
        public int SalesmanId { get; set; }
        public int CashId { get; set; }
        public string DeliveryTerms { get; set; }
        public string InvoiceBankName { get; set; }
        public long Serial { get; set; }
        public int CreditId { get; set; }
        public int LctaranOutDocId { get; set; }
        public bool FPostedNotToStore { get; set; }
        public int ContractId { get; set; }
        public float FInvReturned { get; set; }
        public float FInvReturnedLocal { get; set; }
        public float FCommercePerc { get; set; }
        public int SellOrder { get; set; }
        public DateTime AuditDate { get; set; }
    }
}

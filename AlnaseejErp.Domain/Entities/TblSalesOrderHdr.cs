using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblSalesOrderHdr
    {
        public TblSalesOrderHdr()
        {
            TblSalesOrderDtlgls = new HashSet<TblSalesOrderDtlgl>();
        }

        public int FInvId { get; set; }
        public int FCustomerId { get; set; }
        public int FUserId { get; set; }
        public DateTime FDate { get; set; }
        public decimal FTotal { get; set; }
        public float FDiscount { get; set; }
        public float FDiscVal { get; set; }
        public double FInvValue { get; set; }
        public float FTax { get; set; }
        public float FTaxVal { get; set; }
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
        public int FPathId { get; set; }
        public int FPriceType { get; set; }
        public int FPlayer { get; set; }
        public bool? Credit { get; set; }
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
        public double FLocalValue { get; set; }
        public int CrdtCardType { get; set; }
        public float CrdtCardValue { get; set; }
        public float VoucherValue { get; set; }
        public int VoucherItem { get; set; }
        public string VoucherSerial { get; set; }
        public string CrdtCardApprovalNo { get; set; }
        public float CashPaid { get; set; }
        public float FInvPaidLocal { get; set; }
        public double FInvRemainLocal { get; set; }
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
        public bool DeliveryDone { get; set; }
        public int DeliveryType { get; set; }
        public bool HasOffer { get; set; }
        public int YearSerial { get; set; }
        public int LomarSync { get; set; }
        public int PrePaidId { get; set; }
        public float PrePaidValue { get; set; }
        public float PrePaidUsed { get; set; }
        public float FValue { get; set; }
        public int DayId { get; set; }
        public int ReturnTypeId { get; set; }
        public bool Synced { get; set; }
        public int DemandTypeId { get; set; }
        public int LocationId { get; set; }
        public bool LomarRp { get; set; }
        public string GiftCardNumber { get; set; }
        public float GiftCardRemainValue { get; set; }
        public float GiftCardUsedValue { get; set; }
        public float GiftCardValue { get; set; }
        public DateTime TransDate { get; set; }
        public double BalanceDue { get; set; }
        public int PrintCount { get; set; }
        public int? Lomaroffer { get; set; }
        public bool? Kadirep { get; set; }
        public int? FixStatus { get; set; }
        public int? CashType { get; set; }

        public virtual TblCustomer FCustomer { get; set; }
        public virtual ICollection<TblSalesOrderDtlgl> TblSalesOrderDtlgls { get; set; }
    }
}

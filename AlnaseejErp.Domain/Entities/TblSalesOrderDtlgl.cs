using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblSalesOrderDtlgl
    {
        public int InvoiceOrder { get; set; }
        public int FInvId { get; set; }
        public long FItemCode { get; set; }
        public DateTime FExpDate { get; set; }
        public string FExpDateT { get; set; }
        public float FQuantity { get; set; }
        public decimal FPrice { get; set; }
        public float FIssuePrice { get; set; }
        public int FUnitId { get; set; }
        public decimal FRate { get; set; }
        public float? FLastQuant { get; set; }
        public string FItemName { get; set; }
        public float FDisc { get; set; }
        public decimal FDiscVal { get; set; }
        public int FDiscType { get; set; }
        public int FParentItem { get; set; }
        public int FUserId { get; set; }
        public float FRest { get; set; }
        public float Back { get; set; }
        public float CostRate { get; set; }
        public float? NewCostRate { get; set; }
        public float LastCostRate { get; set; }
        public float? LastNewCostRate { get; set; }
        public string SeialNo { get; set; }
        public int FeatureId { get; set; }
        public string SerialNumber { get; set; }
        public float FItemTax { get; set; }
        public float FItemTaxValue { get; set; }
        public float? TotalItemPrice { get; set; }
        public float? TotaQuantityPrice { get; set; }
        public int EmpId { get; set; }
        public bool Commition { get; set; }
        public float ManualQuantity { get; set; }
        public float ManualPrice { get; set; }
        public float ManualTotal { get; set; }
        public string BatchNo { get; set; }
        public int FParentUnit { get; set; }
        public bool HasOffer { get; set; }
        public int ModelId { get; set; }
        public int OfferId { get; set; }
        public string FDesc { get; set; }
        public int ParentUnitId { get; set; }
        public float ItemCommissionPerc { get; set; }
        public decimal? FNet { get; set; }

        public virtual TblSalesOrderHdr FInv { get; set; }
        public virtual TblItem FItemCodeNavigation { get; set; }
        public virtual TblSlsUnit FUnit { get; set; }
        public virtual ImFeature Feature { get; set; }
    }
}

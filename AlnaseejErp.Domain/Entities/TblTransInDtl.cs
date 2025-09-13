using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblTransInDtl
    {
        public int FTransId { get; set; }
        public long FItemId { get; set; }
        public DateTime FExpDate { get; set; }
        public float FQuantity { get; set; }
        public decimal FPrice { get; set; }
        public float FDisc { get; set; }
        public float FRest { get; set; }
        public int FUnitId { get; set; }
        public decimal FRate { get; set; }
        public decimal? FNet { get; set; }
        public float? FLastQuant { get; set; }
        public int FUserId { get; set; }
        public float CostRate { get; set; }
        public float? NewCostRate { get; set; }
        public float? Total { get; set; }
        public float LastCostRate { get; set; }
        public float? LastNewCostRate { get; set; }
        public int FeatureId { get; set; }
        public int Serial { get; set; }
        public float FDiscValue { get; set; }
        public float FLabQuantity { get; set; }
        public float? NotValid { get; set; }
        public string FReason { get; set; }
        public int RequestId { get; set; }
        public int FeatureIdinRequest { get; set; }
        public float Lcexpense { get; set; }
        public int CurrencyId { get; set; }
        public float CurrencyRate { get; set; }
        public float? LocalTotal { get; set; }
        public float? PriceWithExpense { get; set; }
        public int CreditId { get; set; }
        public float ExpenseValue { get; set; }
        public float ExpensePercent { get; set; }
        public string BatchNo { get; set; }
        public float LastIssued { get; set; }
        public float? LastRemain { get; set; }
        public float FItemTax { get; set; }
        public float? FItemTaxValue { get; set; }
        public int EvalId { get; set; }
        public string EvalDesc { get; set; }
        public int ModelId { get; set; }
        public float ActualPercent { get; set; }
        public string FDesc { get; set; }
        public int FixTypeId { get; set; }
        public int Seq { get; set; }
        public float Weight { get; set; }
        public float FreightPercent { get; set; }

        public virtual TblItem FItem { get; set; }
        public virtual TblTransInHdr FTrans { get; set; }
        public virtual TblSlsUnit FUnit { get; set; }
        public virtual ImFeature Feature { get; set; }
    }
}

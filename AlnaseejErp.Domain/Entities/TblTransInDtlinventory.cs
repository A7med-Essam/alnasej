using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblTransInDtlinventory
    {
        public int FTransId { get; set; }
        public long FItemId { get; set; }
        public DateTime FExpDate { get; set; }
        public float FQuantity { get; set; }
        public float FPrice { get; set; }
        public float FDisc { get; set; }
        public decimal? FNet { get; set; }
        public float FRest { get; set; }
        public int FUnitId { get; set; }
        public float FRate { get; set; }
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
        public int FSubStoreId { get; set; }
        public int Idauto { get; set; }
        public string Classid { get; set; }

        public virtual TblTransInHdrinventory FTrans { get; set; }
    }
}

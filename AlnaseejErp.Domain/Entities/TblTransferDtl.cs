using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblTransferDtl
    {
        public int FTransId { get; set; }
        public long FItemId { get; set; }
        public DateTime FExpDate { get; set; }
        public float FQuantity { get; set; }
        public int FUnitId { get; set; }
        public float FRate { get; set; }
        public float? FLastQuant { get; set; }
        public int FUserId { get; set; }
        public float CostRateOut { get; set; }
        public float CostRateIn { get; set; }
        public float? NewCostRateOut { get; set; }
        public float? NewCostRateIn { get; set; }
        public int FeatureId { get; set; }
        public string BatchNo { get; set; }
        public float Previous { get; set; }
        public float? Remain { get; set; }
        public float? FLastRemain { get; set; }
        public float FItemTax { get; set; }
        public float FDisc { get; set; }
        public int InvoiceOrder { get; set; }
        public float FPrice { get; set; }
        public float LastCostRateOut { get; set; }
        public float LastCostRateIn { get; set; }
        public float FPriceRent { get; set; }
        public int RentItemStatusId { get; set; }
        public float Damagepercent { get; set; }
        public string AnotherUnit { get; set; }
        public float AnotherNumber { get; set; }
        public float PreviousReturned { get; set; }
        public float? RemainReturned { get; set; }

        public virtual TblItem FItem { get; set; }
        public virtual TblTransferHdr FTrans { get; set; }
        public virtual TblSlsUnit FUnit { get; set; }
        public virtual ImFeature Feature { get; set; }
    }
}

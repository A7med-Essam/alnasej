using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewItemAnalysis
    {
        public int TransId { get; set; }
        public DateTime TransDate { get; set; }
        public int TransType { get; set; }
        public bool FPosted { get; set; }
        public int StoreId { get; set; }
        public int SubStoreId { get; set; }
        public long ItemId { get; set; }
        public int FeatureId { get; set; }
        public string BatchNo { get; set; }
        public DateTime FExpDate { get; set; }
        public int UnitId { get; set; }
        public bool LastUnit { get; set; }
        public float? Qpurchase { get; set; }
        public float? PricePurchase { get; set; }
        public float? ValuePurchase { get; set; }
        public float? Qsales { get; set; }
        public float? PriceSales { get; set; }
        public float? ValueSales { get; set; }
        public float? Qreturn { get; set; }
        public float? PriceReturn { get; set; }
        public float? ValueReturn { get; set; }
        public float? SalesCost { get; set; }
        public float? SalesProfit { get; set; }
        public float? SalesProfitPercent { get; set; }
        public int NoOfPurchase { get; set; }
        public int NoOfSales { get; set; }
        public int NoOfReturns { get; set; }
    }
}

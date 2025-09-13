using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class Glsetting
    {
        public int Id { get; set; }
        public int AccountsLevel { get; set; }
        public bool HasCostCenter { get; set; }
        public int CostCentersLevel { get; set; }
        public bool HasAccountActivity { get; set; }
        public int AccountActivitiesLevel { get; set; }
        public bool HasAccountAnalysis { get; set; }
        public int AccountsPayableLevel { get; set; }
        public int AccountsReceivableLevel { get; set; }
        public int Hrlevel { get; set; }
        public int AdminGroup { get; set; }
        public int AccountingGroup { get; set; }
        public int ProductionGroup { get; set; }
        public int PurchasingGroup { get; set; }
        public int SalesGroup { get; set; }
        public long CashBoxAccountNo { get; set; }
        public long InventoryAccountNo { get; set; }
        public decimal? Vatpercent { get; set; }
        public bool PurchasePrice { get; set; }
        public bool SellPrice { get; set; }
        public bool PricingPolicy { get; set; }
        public bool ThobeType { get; set; }
        public bool PriceThobeSize { get; set; }
        public bool AccountingPolicy { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}

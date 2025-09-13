using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.AccountingManagement
{
  public  class AccountingSettingDto
    {
        public int Id { get; set; }
        public int AccountsLevel { get; set; }
        public bool HasCostCenter { get; set; }
        public int CostCentersLevel { get; set; }
        public int AdminGroup { get; set; }
        public int AccountingGroup { get; set; }
        public int ProductionGroup { get; set; }
        public int PurchasingGroup { get; set; }
        public int SalesGroup { get; set; }
        public long CashBoxAccountNo { get; set; }
        public long InventoryAccountNo { get; set; }

        public bool PurchasePrice { get; set; }
        public bool SellPrice { get; set; }
        public bool PricingPolicy { get; set; }

    }
}

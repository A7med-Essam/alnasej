using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewAsstesDtl
    {
        public int FId { get; set; }
        public string FBarcode { get; set; }
        public int FCategory { get; set; }
        public int FGroup { get; set; }
        public int FEmp { get; set; }
        public int FLocation { get; set; }
        public int FStores { get; set; }
        public int FSupplier { get; set; }
        public string FModel { get; set; }
        public string FPo { get; set; }
        public float Price { get; set; }
        public float CurrVal { get; set; }
        public float DValue { get; set; }
        public float? DepValue { get; set; }
        public float AddValue { get; set; }
        public string FNameA { get; set; }
        public float BookValue { get; set; }
        public string FName { get; set; }
        public int FWarranty { get; set; }
        public int StateId { get; set; }
        public int PresumedAge { get; set; }
        public int ComingAge { get; set; }
        public string FNotes { get; set; }
        public string FMac { get; set; }
        public string FIp { get; set; }
        public string FPcName { get; set; }
        public int BuyAssetId { get; set; }
        public DateTime? PurchasingDate { get; set; }
        public DateTime? EndDepDate { get; set; }
    }
}

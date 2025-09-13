using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VwTransReturn
    {
        public int DocCode { get; set; }
        public string ToStore { get; set; }
        public string إلىالمخزن { get; set; }
        public string ToSubStore { get; set; }
        public string إلىالمخزنالفرعى { get; set; }
        public string FromStore { get; set; }
        public string منالمخـزن { get; set; }
        public string FromSubStore { get; set; }
        public string منالمخزنالفرعى { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public bool Posted { get; set; }
        public int RetDocCode { get; set; }
        public long ItemId { get; set; }
        public string ItemName { get; set; }
        public string اسمالصنف { get; set; }
        public DateTime ExpiryDate { get; set; }
        public float AvailabeQuantity { get; set; }
        public float Remains { get; set; }
        public float Quantity { get; set; }
        public string MeasureUnit { get; set; }
        public string وحدةالقياس { get; set; }
        public float? LastNewCostRate { get; set; }
        public float? NewCostRate { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public int FeatureId { get; set; }
        public string FIdSupplier { get; set; }
        public int FUnitId { get; set; }
        public int? FStoreIn { get; set; }
        public int? FSubStoreIn { get; set; }
        public float FItemTax { get; set; }
        public string StoreReturn { get; set; }
        public string SubStoreRetuen { get; set; }
        public string BatchNo { get; set; }
        public float FPrice { get; set; }
    }
}

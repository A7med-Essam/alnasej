using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class VewStoreTran
    {
        public int FId { get; set; }
        public decimal Price { get; set; }
        public int PurCode { get; set; }
        public DateTime? PurcDate { get; set; }
        public int DocIssueCode { get; set; }
        public int DepartmentId { get; set; }
        public int CityId { get; set; }
        public int DemandId { get; set; }
        public int FStoreOut { get; set; }
        public int FSubStoreOut { get; set; }
        public int FSubStoreIn { get; set; }
        public int FStoreIn { get; set; }
        public int FSupId { get; set; }
        public int FCustId { get; set; }
        public DateTime FDate { get; set; }
        public string FDesc { get; set; }
        public int FPosted { get; set; }
        public int FType { get; set; }
        public long FItemId { get; set; }
        public DateTime FExpDate { get; set; }
        public string BatchNo { get; set; }
        public double? FQuantity { get; set; }
        public int FUnitId { get; set; }
        public float? CostRate { get; set; }
        public float? UnitRateIn { get; set; }
        public float? UnitRateOut { get; set; }
        public int FeatureId { get; set; }
        public int CostCenter { get; set; }
        public int? TransIn { get; set; }
        public int? TransOut { get; set; }
        public int? Transfer { get; set; }
        public int LargeUnit { get; set; }
        public bool LastUnit { get; set; }
        public float? CostRateAfter { get; set; }
        public string Descriptions { get; set; }
    }
}

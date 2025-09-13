using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ManItemForProductionHdr
    {
        public ManItemForProductionHdr()
        {
            ManItemForProductionDtls = new HashSet<ManItemForProductionDtl>();
            ManItemForProductionModelTypeDtls = new HashSet<ManItemForProductionModelTypeDtl>();
            ManItemforProductionDtlCosts = new HashSet<ManItemforProductionDtlCost>();
        }

        public int HdrId { get; set; }
        public long ItemId { get; set; }
        public int UnitId { get; set; }
        public int FeatureId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string ModelDesc { get; set; }
        public string FExpDate { get; set; }
        public float FRate { get; set; }
        public string FDesc { get; set; }
        public DateTime FDate { get; set; }
        public bool FPosted { get; set; }
        public bool Selected { get; set; }
        public DateTime? FDateFrom { get; set; }
        public DateTime? FDateTo { get; set; }
        public bool? FActive { get; set; }
        public float? DiscountItem { get; set; }
        public int? UigId { get; set; }
        public float FUnitPrice { get; set; }
        public string Link { get; set; }
        public bool FDeleted { get; set; }
        public float? PieceCost { get; set; }
        public bool Saudi { get; set; }
        public int CutterItemNo { get; set; }
        public int PlotterItemNo { get; set; }
        public int LineId { get; set; }
        public int? FkFabricId { get; set; }
        public int? FkTatreezeOprionId { get; set; }

        public virtual ICollection<ManItemForProductionDtl> ManItemForProductionDtls { get; set; }
        public virtual ICollection<ManItemForProductionModelTypeDtl> ManItemForProductionModelTypeDtls { get; set; }
        public virtual ICollection<ManItemforProductionDtlCost> ManItemforProductionDtlCosts { get; set; }
    }
}

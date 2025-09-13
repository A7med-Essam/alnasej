using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ViewzeroItemHelp
    {
        public long FId { get; set; }
        public string FName { get; set; }
        public int? FSupplierId { get; set; }
        public string FWeight { get; set; }
        public string FUnitType { get; set; }
        public float? FNature { get; set; }
        public int? FGroupId { get; set; }
        public int? FOpenningBalance { get; set; }
        public int? FReOrderPoint { get; set; }
        public int? FSaftyPoint { get; set; }
        public int? FHighPoint { get; set; }
        public string FBarCode { get; set; }
        public bool? FNonCountable { get; set; }
        public string FDescription { get; set; }
        public bool? FCanDiscounted { get; set; }
        public string FIdSupplier { get; set; }
        public decimal? FDiscount { get; set; }
        public decimal? FTax { get; set; }
        public decimal? FUnitPrice { get; set; }
        public decimal? FPackagePrice { get; set; }
        public bool? FActive { get; set; }
        public bool? FDeleted { get; set; }
        public bool? FDiscPercent { get; set; }
        public bool? FDiscMoney { get; set; }
        public bool? FDiscTakeItem { get; set; }
        public bool? FDiscTakeMony { get; set; }
        public bool? FHasExpireDate { get; set; }
        public string FNameA { get; set; }
        public bool? FGrouped { get; set; }
        public decimal? FExrtaCost { get; set; }
        public bool? FTransAction { get; set; }
        public bool? FCustody { get; set; }
        public int? FMinExpDays { get; set; }
        public DateTime? FRepDate { get; set; }
        public int? FBranchId { get; set; }
        public bool? FReplicated { get; set; }
        public int FLocation { get; set; }
        public bool? FService { get; set; }
        public int FEmpId { get; set; }
        public int? FItmAlt1 { get; set; }
        public int? FItmAlt2 { get; set; }
        public int? FItmAlt3 { get; set; }
        public float FQuant { get; set; }
        public bool FTransed { get; set; }
        public int FCustomerId { get; set; }
        public int ActiveComponentId { get; set; }
        public bool Voucher { get; set; }
        public float AdditionalCost { get; set; }
        public float FMaxSales { get; set; }
        public bool HasSn { get; set; }
        public string FId2 { get; set; }
        public string ItemPicPath { get; set; }
        public int ProdTypeId { get; set; }
        public bool PriceIncludeTax { get; set; }
        public float Warranty { get; set; }
        public string PartNo { get; set; }
        public bool BatchNo { get; set; }
        public bool HasBatchNo { get; set; }
        public string Origin { get; set; }
        public string Factory { get; set; }
        public string CatalogNo { get; set; }
        public string PageNo { get; set; }
        public decimal Purchaseprice { get; set; }
        public string Size { get; set; }
        public string Sorting { get; set; }
        public int LeadTime { get; set; }
        public string Nickname { get; set; }
        public int UnifiedId { get; set; }
        public int OriginId { get; set; }
        public int FactoryId { get; set; }
        public string FImportConditions { get; set; }
        public string FConditionPhotoPath { get; set; }
        public int SectionId { get; set; }
        public string ScalarValueA { get; set; }
        public string ScalarValueE { get; set; }
        public string FImportConditions2 { get; set; }
        public string FConditionPhotoPath2 { get; set; }
        public string FImportConditions3 { get; set; }
        public string FConditionPhotoPath3 { get; set; }
    }
}

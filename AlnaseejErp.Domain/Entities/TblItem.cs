using System;
using System.Collections.Generic;

#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class TblItem
    {
        public TblItem()
        {
            ImItemUnitFeatures = new HashSet<ImItemUnitFeature>();
            TblExtraPrices = new HashSet<TblExtraPrice>();
            TblInventoryDtls = new HashSet<TblInventoryDtl>();
            TblInvoiceDtls = new HashSet<TblInvoiceDtl>();
            TblItemsStores = new HashSet<TblItemsStore>();
            TblSalesOrderDtlgls = new HashSet<TblSalesOrderDtlgl>();
            TblSlsItemUnits = new HashSet<TblSlsItemUnit>();
            TblTransInDtls = new HashSet<TblTransInDtl>();
            TblTransOutBoms = new HashSet<TblTransOutBom>();
            TblTransOutDtls = new HashSet<TblTransOutDtl>();
            TblTransReturnDtls = new HashSet<TblTransReturnDtl>();
            TblTransferDtls = new HashSet<TblTransferDtl>();
        }

        public long FId { get; set; }
        public long? FGroupId { get; set; }
        public string FName { get; set; }
        public string FNameA { get; set; }
        public string FDescription { get; set; }
        public int? Fitemtype { get; set; }
        public int? Funit { get; set; }
        public decimal? Fprice { get; set; }
        public decimal FUnitPriceXxxs { get; set; }
        public decimal FUnitPriceXxs { get; set; }
        public decimal FUnitPriceXs { get; set; }
        public decimal FUnitPrice { get; set; }
        public decimal FUnitPriceM { get; set; }
        public decimal FUnitPriceL { get; set; }
        public decimal FPackagePrice { get; set; }
        public int? FSupplierId { get; set; }
        public string FIdSupplier { get; set; }
        public float? RawYard { get; set; }
        public float? FabricWidth { get; set; }
        public float? Safety { get; set; }
        public int? FReOrderPoint { get; set; }
        public bool FNeedCare { get; set; }
        public int? UigId { get; set; }
        public bool? FService { get; set; }
        public bool GiftCard { get; set; }
        public int? FHighPoint { get; set; }
        public float? CommissionVal { get; set; }
        public bool IsReturned { get; set; }
        public int ReturnedDays { get; set; }
        public bool? FDeleted { get; set; }
        public bool? FActive { get; set; }
        public bool? FNonCountable { get; set; }
        public bool? FCanDiscounted { get; set; }
        public bool? FDiscPercent { get; set; }
        public bool? FDiscMoney { get; set; }
        public bool? FDiscTakeItem { get; set; }
        public bool? FDiscTakeMony { get; set; }
        public bool? FHasExpireDate { get; set; }
        public bool? FGrouped { get; set; }
        public bool? FReplicated { get; set; }
        public bool FTransed { get; set; }
        public bool Voucher { get; set; }
        public bool HasSn { get; set; }
        public bool PriceIncludeTax { get; set; }
        public bool BatchNo { get; set; }
        public bool HasBatchNo { get; set; }
        public bool HasNoBarcode { get; set; }
        public bool? Production { get; set; }
        public bool? Sales { get; set; }
        public bool? FTransAction { get; set; }
        public bool? FCustody { get; set; }
        public float? FNature { get; set; }
        public float FQuant { get; set; }
        public float AdditionalCost { get; set; }
        public float FMaxSales { get; set; }
        public float Warranty { get; set; }
        public float? MaxPurchaseOrderQuantity { get; set; }
        public float? GiftCardValue { get; set; }
        public float? PriceYard { get; set; }
        public int? FSaftyPoint { get; set; }
        public int? FOpenningBalance { get; set; }
        public int? FMinExpDays { get; set; }
        public int? FBranchId { get; set; }
        public int FLocation { get; set; }
        public int FEmpId { get; set; }
        public int? FItmAlt1 { get; set; }
        public int? FItmAlt2 { get; set; }
        public int? FItmAlt3 { get; set; }
        public int FCustomerId { get; set; }
        public int ActiveComponentId { get; set; }
        public int ProdTypeId { get; set; }
        public int LeadTime { get; set; }
        public int UnifiedId { get; set; }
        public int OriginId { get; set; }
        public int FactoryId { get; set; }
        public int SectionId { get; set; }
        public int FSpecialCareId { get; set; }
        public decimal? FDiscount { get; set; }
        public decimal? FTax { get; set; }
        public decimal? FExrtaCost { get; set; }
        public decimal Purchaseprice { get; set; }
        public DateTime? FRepDate { get; set; }
        public string FWeight { get; set; }
        public string FUnitType { get; set; }
        public string FBarCode { get; set; }
        public string FId2 { get; set; }
        public string ItemPicPath { get; set; }
        public string PartNo { get; set; }
        public string Origin { get; set; }
        public string Factory { get; set; }
        public string CatalogNo { get; set; }
        public string PageNo { get; set; }
        public string Size { get; set; }
        public string Sorting { get; set; }
        public string Nickname { get; set; }
        public string FImportConditions { get; set; }
        public string FConditionPhotoPath { get; set; }
        public string ScalarValueA { get; set; }
        public string ScalarValueE { get; set; }
        public string FImportConditions2 { get; set; }
        public string FConditionPhotoPath2 { get; set; }
        public string FImportConditions3 { get; set; }
        public string FConditionPhotoPath3 { get; set; }
        public string Part1 { get; set; }
        public string Part2 { get; set; }
        public string Part3 { get; set; }
        public string Part4 { get; set; }
        public string Part5 { get; set; }
        public string Part6 { get; set; }
        public string Part7 { get; set; }
        public string Part8 { get; set; }
        public string Part1A { get; set; }
        public string Part2A { get; set; }
        public string Part3A { get; set; }
        public string Part4A { get; set; }
        public string Part5A { get; set; }
        public string Part6A { get; set; }
        public string Part7A { get; set; }
        public string Part8A { get; set; }
        public string FDescription2 { get; set; }
        public string BarCodeDesc { get; set; }

        public virtual ICollection<ImItemUnitFeature> ImItemUnitFeatures { get; set; }
        public virtual ICollection<TblExtraPrice> TblExtraPrices { get; set; }
        public virtual ICollection<TblInventoryDtl> TblInventoryDtls { get; set; }
        public virtual ICollection<TblInvoiceDtl> TblInvoiceDtls { get; set; }
        public virtual ICollection<TblItemsStore> TblItemsStores { get; set; }
        public virtual ICollection<TblSalesOrderDtlgl> TblSalesOrderDtlgls { get; set; }
        public virtual ICollection<TblSlsItemUnit> TblSlsItemUnits { get; set; }
        public virtual ICollection<TblTransInDtl> TblTransInDtls { get; set; }
        public virtual ICollection<TblTransOutBom> TblTransOutBoms { get; set; }
        public virtual ICollection<TblTransOutDtl> TblTransOutDtls { get; set; }
        public virtual ICollection<TblTransReturnDtl> TblTransReturnDtls { get; set; }
        public virtual ICollection<TblTransferDtl> TblTransferDtls { get; set; }
    }
}

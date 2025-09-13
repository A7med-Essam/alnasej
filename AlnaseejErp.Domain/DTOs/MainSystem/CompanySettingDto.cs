using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.DTOs.MainSystem
{
    public class CompanySettingDto
    {
        public int Id { get; set; }
        public bool HalfMeasurements { get; set; }
        public decimal ThobeType { get; set; }
        public bool SellerDetails { get; set; }
        public bool ThobeModel { get; set; }
        public bool ThobeAccessory { get; set; }
        public bool PrinceThobeAccessory { get; set; }
        public bool Interline { get; set; }
        public bool PrinceInterline { get; set; }
        public bool Logo { get; set; }
        public bool Embroidery { get; set; }
        public bool ModelDetails { get; set; }
        public string ItemLength { get; set; }
        public bool SedaryPrice { get; set; }
        public bool SerwalPrice { get; set; }
        public bool PhotoReport { get; set; }
        public bool ManualNo { get; set; }
        public bool ManualDate { get; set; }
        public bool WeavingType { get; set; }
        public bool CompanyName { get; set; }
        public bool BranchLogo { get; set; }
        public bool BranchMobile { get; set; }
        public bool BodyMeasurements { get; set; }
        public int PlotterWidth { get; set; }
        public bool ProductionCapacity { get; set; }
        public bool AccessoryPrice { get; set; }
        public bool InterlinePrice { get; set; }
        public bool EmbroideryPrice { get; set; }
        public bool LogoPrice { get; set; }
        public bool PrinceAccessoryPrice { get; set; }
        public bool PrinceEmbroideryPrice { get; set; }
        public bool SabaAccessoryPrice { get; set; }
        public bool OutMaterial { get; set; }
        public string CountryCode { get; set; }
        public int MobileNoLength { get; set; }
        public bool MobileNoStartZero { get; set; }
        public bool OneStyle { get; set; }
        public int OneStyleChildrenLength { get; set; }
        public bool PriceFabricQuantity { get; set; }
        public bool SalesOrderReceipt { get; set; }
        public bool SalesOrderDetails { get; set; }
        public bool CheckXml { get; set; }
        public bool CheckMeasurements { get; set; }
        public bool ProductionMeasurements { get; set; }
        public bool MeeplMeasurements { get; set; }
        public bool FitTypes { get; set; }
        public bool GroupsOffers { get; set; }
        public bool ItemsOffers { get; set; }
        public bool SpecialOffers { get; set; }
        public bool SellerDiscount { get; set; }
        public bool Advertisement { get; set; }
        public bool ProductionWorkers { get; set; }
        public bool Jacket { get; set; }
        public bool Pants { get; set; }
        public bool Shirt { get; set; }
        public bool CustomersPoints { get; set; }
        public bool Active { get; set; }
        public bool IsDeleted { get; set; }
    }
}

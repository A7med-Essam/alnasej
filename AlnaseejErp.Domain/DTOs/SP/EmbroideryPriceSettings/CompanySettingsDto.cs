using System;
using System.Collections;
using System.Runtime.Serialization;

namespace AlnaseejErp.Domain.DTOs.SP
{
    [DataContract()]
    public class CompanySettingsDto
    {
      

        /// <summary>
        /// Summary description for CompanySettingsBO
        /// </summary>
        #region Private Variables
        private Int32 _ID;
        private Boolean _HalfMeasurements;
        private Boolean _NotHalfMeasurements;
        private Double _ThobeType;
        private Boolean _SellerDetails;
        private Boolean _NotSellerDetails;
        private Boolean _ThobeModel;
        private Boolean _NotThobeModel;
        private Boolean _ThobeAccessory;
        private Boolean _NotThobeAccessory;
        private Boolean _PrinceThobeAccessory;
        private Boolean _NotPrinceThobeAccessory;
        private Boolean _Interline;
        private Boolean _NotInterline;
        private Boolean _PrinceInterline;
        private Boolean _NotPrinceInterline;
        private Boolean _Logo;
        private Boolean _NotLogo;
        private Boolean _Embroidery;
        private Boolean _NotEmbroidery;
        private Boolean _ModelDetails;
        private Boolean _NotModelDetails;
        private String _ItemLength;
        private Boolean _SedaryPrice;
        private Boolean _NotSedaryPrice;
        private Boolean _SerwalPrice;
        private Boolean _NotSerwalPrice;
        private Boolean _PhotoReport;
        private Boolean _NotPhotoReport;
        private Boolean _ManualNo;
        private Boolean _NotManualNo;
        private Boolean _ManualDate;
        private Boolean _NotManualDate;
        private Boolean _WeavingType;
        private Boolean _NotWeavingType;
        private Boolean _CompanyName;
        private Boolean _NotCompanyName;
        private Boolean _BranchLogo;
        private Boolean _NotBranchLogo;
        private Boolean _BranchMobile;
        private Boolean _NotBranchMobile;
        private Boolean _BodyMeasurements;
        private Boolean _NotBodyMeasurements;
        private Int32 _PlotterWidth;
        private Boolean _ProductionCapacity;
        private Boolean _NotProductionCapacity;
        private Boolean _AccessoryPrice;
        private Boolean _NotAccessoryPrice;
        private Boolean _InterlinePrice;
        private Boolean _NotInterlinePrice;
        private Boolean _EmbroideryPrice;
        private Boolean _NotEmbroideryPrice;
        private Boolean _LogoPrice;
        private Boolean _NotLogoPrice;
        private Boolean _PrinceAccessoryPrice;
        private Boolean _NotPrinceAccessoryPrice;
        private Boolean _PrinceEmbroideryPrice;
        private Boolean _NotPrinceEmbroideryPrice;
        private Boolean _SabaAccessoryPrice;
        private Boolean _NotSabaAccessoryPrice;
        private Boolean _OutMaterial;
        private Boolean _NotOutMaterial;
        private String _CountryCode;
        private Int32 _MobileNoLength;
        private Boolean _MobileNoStartZero;
        private Boolean _NotMobileNoStartZero;
        private Boolean _OneStyle;
        private Boolean _NotOneStyle;
        private Int32 _OneStyleChildrenLength;
        private Boolean _PriceFabricQuantity;
        private Boolean _NotPriceFabricQuantity;
        private Boolean _SalesOrderReceipt;
        private Boolean _NotSalesOrderReceipt;
        private Boolean _SalesOrderDetails;
        private Boolean _NotSalesOrderDetails;
        private Boolean _CheckXml;
        private Boolean _NotCheckXml;
        private Boolean _CheckMeasurements;
        private Boolean _NotCheckMeasurements;
        private Boolean _ProductionMeasurements;
        private Boolean _NotProductionMeasurements;
        private Boolean _MeeplMeasurements;
        private Boolean _NotMeeplMeasurements;
        private Boolean _FitTypes;
        private Boolean _NotFitTypes;
        private Boolean _GroupsOffers;
        private Boolean _NotGroupsOffers;
        private Boolean _ItemsOffers;
        private Boolean _NotItemsOffers;
        private Boolean _SpecialOffers;
        private Boolean _NotSpecialOffers;
        private Boolean _SellerDiscount;
        private Boolean _NotSellerDiscount;
        private Boolean _Advertisement;
        private Boolean _NotAdvertisement;
        private Boolean _ProductionWorkers;
        private Boolean _NotProductionWorkers;
        private Boolean _Jacket;
        private Boolean _NotJacket;
        private Boolean _Pants;
        private Boolean _NotPants;
        private Boolean _Shirt;
        private Boolean _NotShirt;
        private Boolean _CustomersPoints;
        private Boolean _NotCustomersPoints;
        private Boolean _Active;
        private Boolean _NotActive;
        private Boolean _IsDeleted;
        private Boolean _NotIsDeleted;
        #endregion

        #region Public Search Variables
        public Boolean SearchID = false;
        public Boolean SearchHalfMeasurements = false;
        public Boolean SearchNotHalfMeasurements = false;
        public Boolean SearchThobeType = false;
        public Boolean SearchSellerDetails = false;
        public Boolean SearchNotSellerDetails = false;
        public Boolean SearchThobeModel = false;
        public Boolean SearchNotThobeModel = false;
        public Boolean SearchThobeAccessory = false;
        public Boolean SearchNotThobeAccessory = false;
        public Boolean SearchPrinceThobeAccessory = false;
        public Boolean SearchNotPrinceThobeAccessory = false;
        public Boolean SearchInterline = false;
        public Boolean SearchNotInterline = false;
        public Boolean SearchPrinceInterline = false;
        public Boolean SearchNotPrinceInterline = false;
        public Boolean SearchLogo = false;
        public Boolean SearchNotLogo = false;
        public Boolean SearchEmbroidery = false;
        public Boolean SearchNotEmbroidery = false;
        public Boolean SearchModelDetails = false;
        public Boolean SearchNotModelDetails = false;
        public Boolean SearchItemLength = false;
        public Boolean SearchSedaryPrice = false;
        public Boolean SearchNotSedaryPrice = false;
        public Boolean SearchSerwalPrice = false;
        public Boolean SearchNotSerwalPrice = false;
        public Boolean SearchPhotoReport = false;
        public Boolean SearchNotPhotoReport = false;
        public Boolean SearchManualNo = false;
        public Boolean SearchNotManualNo = false;
        public Boolean SearchManualDate = false;
        public Boolean SearchNotManualDate = false;
        public Boolean SearchWeavingType = false;
        public Boolean SearchNotWeavingType = false;
        public Boolean SearchCompanyName = false;
        public Boolean SearchNotCompanyName = false;
        public Boolean SearchBranchLogo = false;
        public Boolean SearchNotBranchLogo = false;
        public Boolean SearchBranchMobile = false;
        public Boolean SearchNotBranchMobile = false;
        public Boolean SearchBodyMeasurements = false;
        public Boolean SearchNotBodyMeasurements = false;
        public Boolean SearchPlotterWidth = false;
        public Boolean SearchProductionCapacity = false;
        public Boolean SearchNotProductionCapacity = false;
        public Boolean SearchAccessoryPrice = false;
        public Boolean SearchNotAccessoryPrice = false;
        public Boolean SearchInterlinePrice = false;
        public Boolean SearchNotInterlinePrice = false;
        public Boolean SearchEmbroideryPrice = false;
        public Boolean SearchNotEmbroideryPrice = false;
        public Boolean SearchLogoPrice = false;
        public Boolean SearchNotLogoPrice = false;
        public Boolean SearchPrinceAccessoryPrice = false;
        public Boolean SearchNotPrinceAccessoryPrice = false;
        public Boolean SearchPrinceEmbroideryPrice = false;
        public Boolean SearchNotPrinceEmbroideryPrice = false;
        public Boolean SearchSabaAccessoryPrice = false;
        public Boolean SearchNotSabaAccessoryPrice = false;
        public Boolean SearchOutMaterial = false;
        public Boolean SearchNotOutMaterial = false;
        public Boolean SearchCountryCode = false;
        public Boolean SearchMobileNoLength = false;
        public Boolean SearchMobileNoStartZero = false;
        public Boolean SearchNotMobileNoStartZero = false;
        public Boolean SearchOneStyle = false;
        public Boolean SearchNotOneStyle = false;
        public Boolean SearchOneStyleChildrenLength = false;
        public Boolean SearchPriceFabricQuantity = false;
        public Boolean SearchNotPriceFabricQuantity = false;
        public Boolean SearchSalesOrderReceipt = false;
        public Boolean SearchNotSalesOrderReceipt = false;
        public Boolean SearchSalesOrderDetails = false;
        public Boolean SearchNotSalesOrderDetails = false;
        public Boolean SearchCheckXml = false;
        public Boolean SearchNotCheckXml = false;
        public Boolean SearchCheckMeasurements = false;
        public Boolean SearchNotCheckMeasurements = false;
        public Boolean SearchProductionMeasurements = false;
        public Boolean SearchNotProductionMeasurements = false;
        public Boolean SearchMeeplMeasurements = false;
        public Boolean SearchNotMeeplMeasurements = false;
        public Boolean SearchFitTypes = false;
        public Boolean SearchNotFitTypes = false;
        public Boolean SearchGroupsOffers = false;
        public Boolean SearchNotGroupsOffers = false;
        public Boolean SearchItemsOffers = false;
        public Boolean SearchNotItemsOffers = false;
        public Boolean SearchSpecialOffers = false;
        public Boolean SearchNotSpecialOffers = false;
        public Boolean SearchSellerDiscount = false;
        public Boolean SearchNotSellerDiscount = false;
        public Boolean SearchAdvertisement = false;
        public Boolean SearchNotAdvertisement = false;
        public Boolean SearchProductionWorkers = false;
        public Boolean SearchNotProductionWorkers = false;
        public Boolean SearchJacket = false;
        public Boolean SearchNotJacket = false;
        public Boolean SearchPants = false;
        public Boolean SearchNotPants = false;
        public Boolean SearchShirt = false;
        public Boolean SearchNotShirt = false;
        public Boolean SearchCustomersPoints = false;
        public Boolean SearchNotCustomersPoints = false;
        public Boolean SearchActive = false;
        public Boolean SearchNotActive = false;
        public Boolean SearchIsDeleted = false;
        public Boolean SearchNotIsDeleted = false;
        public Int32 SearchTopX = 0;
        #endregion

        #region Public Properties
        [DataMember(Name = "ID")]
        public Int32 ID
        {
            get
            {
                return _ID;
            }
            set
            {
                _ID = value;
            }
        }
        [DataMember(Name = "HalfMeasurements")]
        public Boolean HalfMeasurements
        {
            get
            {
                return _HalfMeasurements;
            }
            set
            {
                _HalfMeasurements = value;
            }
        }
        public Boolean NotHalfMeasurements
        {
            get
            {
                return _NotHalfMeasurements;
            }
            set
            {
                _NotHalfMeasurements = value;
            }
        }
        [DataMember(Name = "ThobeType")]
        public Double ThobeType
        {
            get
            {
                return _ThobeType;
            }
            set
            {
                _ThobeType = value;
            }
        }
        [DataMember(Name = "SellerDetails")]
        public Boolean SellerDetails
        {
            get
            {
                return _SellerDetails;
            }
            set
            {
                _SellerDetails = value;
            }
        }
        public Boolean NotSellerDetails
        {
            get
            {
                return _NotSellerDetails;
            }
            set
            {
                _NotSellerDetails = value;
            }
        }
        [DataMember(Name = "ThobeModel")]
        public Boolean ThobeModel
        {
            get
            {
                return _ThobeModel;
            }
            set
            {
                _ThobeModel = value;
            }
        }
        public Boolean NotThobeModel
        {
            get
            {
                return _NotThobeModel;
            }
            set
            {
                _NotThobeModel = value;
            }
        }
        [DataMember(Name = "ThobeAccessory")]
        public Boolean ThobeAccessory
        {
            get
            {
                return _ThobeAccessory;
            }
            set
            {
                _ThobeAccessory = value;
            }
        }
        public Boolean NotThobeAccessory
        {
            get
            {
                return _NotThobeAccessory;
            }
            set
            {
                _NotThobeAccessory = value;
            }
        }
        [DataMember(Name = "PrinceThobeAccessory")]
        public Boolean PrinceThobeAccessory
        {
            get
            {
                return _PrinceThobeAccessory;
            }
            set
            {
                _PrinceThobeAccessory = value;
            }
        }
        public Boolean NotPrinceThobeAccessory
        {
            get
            {
                return _NotPrinceThobeAccessory;
            }
            set
            {
                _NotPrinceThobeAccessory = value;
            }
        }
        [DataMember(Name = "Interline")]
        public Boolean Interline
        {
            get
            {
                return _Interline;
            }
            set
            {
                _Interline = value;
            }
        }
        public Boolean NotInterline
        {
            get
            {
                return _NotInterline;
            }
            set
            {
                _NotInterline = value;
            }
        }
        [DataMember(Name = "PrinceInterline")]
        public Boolean PrinceInterline
        {
            get
            {
                return _PrinceInterline;
            }
            set
            {
                _PrinceInterline = value;
            }
        }
        public Boolean NotPrinceInterline
        {
            get
            {
                return _NotPrinceInterline;
            }
            set
            {
                _NotPrinceInterline = value;
            }
        }
        [DataMember(Name = "Logo")]
        public Boolean Logo
        {
            get
            {
                return _Logo;
            }
            set
            {
                _Logo = value;
            }
        }
        public Boolean NotLogo
        {
            get
            {
                return _NotLogo;
            }
            set
            {
                _NotLogo = value;
            }
        }
        [DataMember(Name = "Embroidery")]
        public Boolean Embroidery
        {
            get
            {
                return _Embroidery;
            }
            set
            {
                _Embroidery = value;
            }
        }
        public Boolean NotEmbroidery
        {
            get
            {
                return _NotEmbroidery;
            }
            set
            {
                _NotEmbroidery = value;
            }
        }
        [DataMember(Name = "ModelDetails")]
        public Boolean ModelDetails
        {
            get
            {
                return _ModelDetails;
            }
            set
            {
                _ModelDetails = value;
            }
        }
        public Boolean NotModelDetails
        {
            get
            {
                return _NotModelDetails;
            }
            set
            {
                _NotModelDetails = value;
            }
        }
        [DataMember(Name = "ItemLength")]
        public String ItemLength
        {
            get
            {
                return _ItemLength;
            }
            set
            {
                _ItemLength = value;
            }
        }
        [DataMember(Name = "SedaryPrice")]
        public Boolean SedaryPrice
        {
            get
            {
                return _SedaryPrice;
            }
            set
            {
                _SedaryPrice = value;
            }
        }
        public Boolean NotSedaryPrice
        {
            get
            {
                return _NotSedaryPrice;
            }
            set
            {
                _NotSedaryPrice = value;
            }
        }
        [DataMember(Name = "SerwalPrice")]
        public Boolean SerwalPrice
        {
            get
            {
                return _SerwalPrice;
            }
            set
            {
                _SerwalPrice = value;
            }
        }
        public Boolean NotSerwalPrice
        {
            get
            {
                return _NotSerwalPrice;
            }
            set
            {
                _NotSerwalPrice = value;
            }
        }
        [DataMember(Name = "PhotoReport")]
        public Boolean PhotoReport
        {
            get
            {
                return _PhotoReport;
            }
            set
            {
                _PhotoReport = value;
            }
        }
        public Boolean NotPhotoReport
        {
            get
            {
                return _NotPhotoReport;
            }
            set
            {
                _NotPhotoReport = value;
            }
        }
        [DataMember(Name = "ManualNo")]
        public Boolean ManualNo
        {
            get
            {
                return _ManualNo;
            }
            set
            {
                _ManualNo = value;
            }
        }
        public Boolean NotManualNo
        {
            get
            {
                return _NotManualNo;
            }
            set
            {
                _NotManualNo = value;
            }
        }
        [DataMember(Name = "ManualDate")]
        public Boolean ManualDate
        {
            get
            {
                return _ManualDate;
            }
            set
            {
                _ManualDate = value;
            }
        }
        public Boolean NotManualDate
        {
            get
            {
                return _NotManualDate;
            }
            set
            {
                _NotManualDate = value;
            }
        }
        [DataMember(Name = "WeavingType")]
        public Boolean WeavingType
        {
            get
            {
                return _WeavingType;
            }
            set
            {
                _WeavingType = value;
            }
        }
        public Boolean NotWeavingType
        {
            get
            {
                return _NotWeavingType;
            }
            set
            {
                _NotWeavingType = value;
            }
        }
        [DataMember(Name = "CompanyName")]
        public Boolean CompanyName
        {
            get
            {
                return _CompanyName;
            }
            set
            {
                _CompanyName = value;
            }
        }
        public Boolean NotCompanyName
        {
            get
            {
                return _NotCompanyName;
            }
            set
            {
                _NotCompanyName = value;
            }
        }
        [DataMember(Name = "BranchLogo")]
        public Boolean BranchLogo
        {
            get
            {
                return _BranchLogo;
            }
            set
            {
                _BranchLogo = value;
            }
        }
        public Boolean NotBranchLogo
        {
            get
            {
                return _NotBranchLogo;
            }
            set
            {
                _NotBranchLogo = value;
            }
        }
        [DataMember(Name = "BranchMobile")]
        public Boolean BranchMobile
        {
            get
            {
                return _BranchMobile;
            }
            set
            {
                _BranchMobile = value;
            }
        }
        public Boolean NotBranchMobile
        {
            get
            {
                return _NotBranchMobile;
            }
            set
            {
                _NotBranchMobile = value;
            }
        }
        [DataMember(Name = "BodyMeasurements")]
        public Boolean BodyMeasurements
        {
            get
            {
                return _BodyMeasurements;
            }
            set
            {
                _BodyMeasurements = value;
            }
        }
        public Boolean NotBodyMeasurements
        {
            get
            {
                return _NotBodyMeasurements;
            }
            set
            {
                _NotBodyMeasurements = value;
            }
        }
        [DataMember(Name = "PlotterWidth")]
        public Int32 PlotterWidth
        {
            get
            {
                return _PlotterWidth;
            }
            set
            {
                _PlotterWidth = value;
            }
        }
        [DataMember(Name = "ProductionCapacity")]
        public Boolean ProductionCapacity
        {
            get
            {
                return _ProductionCapacity;
            }
            set
            {
                _ProductionCapacity = value;
            }
        }
        public Boolean NotProductionCapacity
        {
            get
            {
                return _NotProductionCapacity;
            }
            set
            {
                _NotProductionCapacity = value;
            }
        }
        [DataMember(Name = "AccessoryPrice")]
        public Boolean AccessoryPrice
        {
            get
            {
                return _AccessoryPrice;
            }
            set
            {
                _AccessoryPrice = value;
            }
        }
        public Boolean NotAccessoryPrice
        {
            get
            {
                return _NotAccessoryPrice;
            }
            set
            {
                _NotAccessoryPrice = value;
            }
        }
        [DataMember(Name = "InterlinePrice")]
        public Boolean InterlinePrice
        {
            get
            {
                return _InterlinePrice;
            }
            set
            {
                _InterlinePrice = value;
            }
        }
        public Boolean NotInterlinePrice
        {
            get
            {
                return _NotInterlinePrice;
            }
            set
            {
                _NotInterlinePrice = value;
            }
        }
        [DataMember(Name = "EmbroideryPrice")]
        public Boolean EmbroideryPrice
        {
            get
            {
                return _EmbroideryPrice;
            }
            set
            {
                _EmbroideryPrice = value;
            }
        }
        public Boolean NotEmbroideryPrice
        {
            get
            {
                return _NotEmbroideryPrice;
            }
            set
            {
                _NotEmbroideryPrice = value;
            }
        }
        [DataMember(Name = "LogoPrice")]
        public Boolean LogoPrice
        {
            get
            {
                return _LogoPrice;
            }
            set
            {
                _LogoPrice = value;
            }
        }
        public Boolean NotLogoPrice
        {
            get
            {
                return _NotLogoPrice;
            }
            set
            {
                _NotLogoPrice = value;
            }
        }
        [DataMember(Name = "PrinceAccessoryPrice")]
        public Boolean PrinceAccessoryPrice
        {
            get
            {
                return _PrinceAccessoryPrice;
            }
            set
            {
                _PrinceAccessoryPrice = value;
            }
        }
        public Boolean NotPrinceAccessoryPrice
        {
            get
            {
                return _NotPrinceAccessoryPrice;
            }
            set
            {
                _NotPrinceAccessoryPrice = value;
            }
        }
        [DataMember(Name = "PrinceEmbroideryPrice")]
        public Boolean PrinceEmbroideryPrice
        {
            get
            {
                return _PrinceEmbroideryPrice;
            }
            set
            {
                _PrinceEmbroideryPrice = value;
            }
        }
        public Boolean NotPrinceEmbroideryPrice
        {
            get
            {
                return _NotPrinceEmbroideryPrice;
            }
            set
            {
                _NotPrinceEmbroideryPrice = value;
            }
        }
        [DataMember(Name = "SabaAccessoryPrice")]
        public Boolean SabaAccessoryPrice
        {
            get
            {
                return _SabaAccessoryPrice;
            }
            set
            {
                _SabaAccessoryPrice = value;
            }
        }
        public Boolean NotSabaAccessoryPrice
        {
            get
            {
                return _NotSabaAccessoryPrice;
            }
            set
            {
                _NotSabaAccessoryPrice = value;
            }
        }
        [DataMember(Name = "OutMaterial")]
        public Boolean OutMaterial
        {
            get
            {
                return _OutMaterial;
            }
            set
            {
                _OutMaterial = value;
            }
        }
        public Boolean NotOutMaterial
        {
            get
            {
                return _NotOutMaterial;
            }
            set
            {
                _NotOutMaterial = value;
            }
        }
        [DataMember(Name = "CountryCode")]
        public String CountryCode
        {
            get
            {
                return _CountryCode;
            }
            set
            {
                _CountryCode = value;
            }
        }
        [DataMember(Name = "MobileNoLength")]
        public Int32 MobileNoLength
        {
            get
            {
                return _MobileNoLength;
            }
            set
            {
                _MobileNoLength = value;
            }
        }
        [DataMember(Name = "MobileNoStartZero")]
        public Boolean MobileNoStartZero
        {
            get
            {
                return _MobileNoStartZero;
            }
            set
            {
                _MobileNoStartZero = value;
            }
        }
        public Boolean NotMobileNoStartZero
        {
            get
            {
                return _NotMobileNoStartZero;
            }
            set
            {
                _NotMobileNoStartZero = value;
            }
        }
        [DataMember(Name = "OneStyle")]
        public Boolean OneStyle
        {
            get
            {
                return _OneStyle;
            }
            set
            {
                _OneStyle = value;
            }
        }
        public Boolean NotOneStyle
        {
            get
            {
                return _NotOneStyle;
            }
            set
            {
                _NotOneStyle = value;
            }
        }
        [DataMember(Name = "OneStyleChildrenLength")]
        public Int32 OneStyleChildrenLength
        {
            get
            {
                return _OneStyleChildrenLength;
            }
            set
            {
                _OneStyleChildrenLength = value;
            }
        }
        [DataMember(Name = "PriceFabricQuantity")]
        public Boolean PriceFabricQuantity
        {
            get
            {
                return _PriceFabricQuantity;
            }
            set
            {
                _PriceFabricQuantity = value;
            }
        }
        public Boolean NotPriceFabricQuantity
        {
            get
            {
                return _NotPriceFabricQuantity;
            }
            set
            {
                _NotPriceFabricQuantity = value;
            }
        }
        [DataMember(Name = "SalesOrderReceipt")]
        public Boolean SalesOrderReceipt
        {
            get
            {
                return _SalesOrderReceipt;
            }
            set
            {
                _SalesOrderReceipt = value;
            }
        }
        public Boolean NotSalesOrderReceipt
        {
            get
            {
                return _NotSalesOrderReceipt;
            }
            set
            {
                _NotSalesOrderReceipt = value;
            }
        }
        [DataMember(Name = "SalesOrderDetails")]
        public Boolean SalesOrderDetails
        {
            get
            {
                return _SalesOrderDetails;
            }
            set
            {
                _SalesOrderDetails = value;
            }
        }
        public Boolean NotSalesOrderDetails
        {
            get
            {
                return _NotSalesOrderDetails;
            }
            set
            {
                _NotSalesOrderDetails = value;
            }
        }
        [DataMember(Name = "CheckXml")]
        public Boolean CheckXml
        {
            get
            {
                return _CheckXml;
            }
            set
            {
                _CheckXml = value;
            }
        }
        public Boolean NotCheckXml
        {
            get
            {
                return _NotCheckXml;
            }
            set
            {
                _NotCheckXml = value;
            }
        }
        [DataMember(Name = "CheckMeasurements")]
        public Boolean CheckMeasurements
        {
            get
            {
                return _CheckMeasurements;
            }
            set
            {
                _CheckMeasurements = value;
            }
        }
        public Boolean NotCheckMeasurements
        {
            get
            {
                return _NotCheckMeasurements;
            }
            set
            {
                _NotCheckMeasurements = value;
            }
        }
        [DataMember(Name = "ProductionMeasurements")]
        public Boolean ProductionMeasurements
        {
            get
            {
                return _ProductionMeasurements;
            }
            set
            {
                _ProductionMeasurements = value;
            }
        }
        public Boolean NotProductionMeasurements
        {
            get
            {
                return _NotProductionMeasurements;
            }
            set
            {
                _NotProductionMeasurements = value;
            }
        }
        [DataMember(Name = "MeeplMeasurements")]
        public Boolean MeeplMeasurements
        {
            get
            {
                return _MeeplMeasurements;
            }
            set
            {
                _MeeplMeasurements = value;
            }
        }
        public Boolean NotMeeplMeasurements
        {
            get
            {
                return _NotMeeplMeasurements;
            }
            set
            {
                _NotMeeplMeasurements = value;
            }
        }
        [DataMember(Name = "FitTypes")]
        public Boolean FitTypes
        {
            get
            {
                return _FitTypes;
            }
            set
            {
                _FitTypes = value;
            }
        }
        public Boolean NotFitTypes
        {
            get
            {
                return _NotFitTypes;
            }
            set
            {
                _NotFitTypes = value;
            }
        }
        [DataMember(Name = "GroupsOffers")]
        public Boolean GroupsOffers
        {
            get
            {
                return _GroupsOffers;
            }
            set
            {
                _GroupsOffers = value;
            }
        }
        public Boolean NotGroupsOffers
        {
            get
            {
                return _NotGroupsOffers;
            }
            set
            {
                _NotGroupsOffers = value;
            }
        }
        [DataMember(Name = "ItemsOffers")]
        public Boolean ItemsOffers
        {
            get
            {
                return _ItemsOffers;
            }
            set
            {
                _ItemsOffers = value;
            }
        }
        public Boolean NotItemsOffers
        {
            get
            {
                return _NotItemsOffers;
            }
            set
            {
                _NotItemsOffers = value;
            }
        }
        [DataMember(Name = "SpecialOffers")]
        public Boolean SpecialOffers
        {
            get
            {
                return _SpecialOffers;
            }
            set
            {
                _SpecialOffers = value;
            }
        }
        public Boolean NotSpecialOffers
        {
            get
            {
                return _NotSpecialOffers;
            }
            set
            {
                _NotSpecialOffers = value;
            }
        }
        [DataMember(Name = "SellerDiscount")]
        public Boolean SellerDiscount
        {
            get
            {
                return _SellerDiscount;
            }
            set
            {
                _SellerDiscount = value;
            }
        }
        public Boolean NotSellerDiscount
        {
            get
            {
                return _NotSellerDiscount;
            }
            set
            {
                _NotSellerDiscount = value;
            }
        }
        [DataMember(Name = "Advertisement")]
        public Boolean Advertisement
        {
            get
            {
                return _Advertisement;
            }
            set
            {
                _Advertisement = value;
            }
        }
        public Boolean NotAdvertisement
        {
            get
            {
                return _NotAdvertisement;
            }
            set
            {
                _NotAdvertisement = value;
            }
        }
        [DataMember(Name = "ProductionWorkers")]
        public Boolean ProductionWorkers
        {
            get
            {
                return _ProductionWorkers;
            }
            set
            {
                _ProductionWorkers = value;
            }
        }
        public Boolean NotProductionWorkers
        {
            get
            {
                return _NotProductionWorkers;
            }
            set
            {
                _NotProductionWorkers = value;
            }
        }
        [DataMember(Name = "Jacket")]
        public Boolean Jacket
        {
            get
            {
                return _Jacket;
            }
            set
            {
                _Jacket = value;
            }
        }
        public Boolean NotJacket
        {
            get
            {
                return _NotJacket;
            }
            set
            {
                _NotJacket = value;
            }
        }
        [DataMember(Name = "Pants")]
        public Boolean Pants
        {
            get
            {
                return _Pants;
            }
            set
            {
                _Pants = value;
            }
        }
        public Boolean NotPants
        {
            get
            {
                return _NotPants;
            }
            set
            {
                _NotPants = value;
            }
        }
        [DataMember(Name = "Shirt")]
        public Boolean Shirt
        {
            get
            {
                return _Shirt;
            }
            set
            {
                _Shirt = value;
            }
        }
        public Boolean NotShirt
        {
            get
            {
                return _NotShirt;
            }
            set
            {
                _NotShirt = value;
            }
        }
        [DataMember(Name = "CustomersPoints")]
        public Boolean CustomersPoints
        {
            get
            {
                return _CustomersPoints;
            }
            set
            {
                _CustomersPoints = value;
            }
        }
        public Boolean NotCustomersPoints
        {
            get
            {
                return _NotCustomersPoints;
            }
            set
            {
                _NotCustomersPoints = value;
            }
        }
        [DataMember(Name = "Active")]
        public Boolean Active
        {
            get
            {
                return _Active;
            }
            set
            {
                _Active = value;
            }
        }
        public Boolean NotActive
        {
            get
            {
                return _NotActive;
            }
            set
            {
                _NotActive = value;
            }
        }
        [DataMember(Name = "IsDeleted")]
        public Boolean IsDeleted
        {
            get
            {
                return _IsDeleted;
            }
            set
            {
                _IsDeleted = value;
            }
        }
        public Boolean NotIsDeleted
        {
            get
            {
                return _NotIsDeleted;
            }
            set
            {
                _NotIsDeleted = value;
            }
        }
        #endregion
    }
}
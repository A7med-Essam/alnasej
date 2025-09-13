using AlnaseejErp.Domain.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Dynamic;
#nullable disable

namespace AlnaseejErp.Domain.Entities
{
    public partial class ERP_TestContext : SpContext
    {
        public ERP_TestContext()
        {
        }

        public ERP_TestContext(DbContextOptions<ERP_TestContext> options)
            : base(options)
        {
        }

        public virtual DbSet<AccountActivity> AccountActivities { get; set; }
        public virtual DbSet<AccountAnalysisType> AccountAnalysisTypes { get; set; }
        public virtual DbSet<AccountBalance> AccountBalances { get; set; }
        public virtual DbSet<AccountCloseType> AccountCloseTypes { get; set; }
        public virtual DbSet<AccountGroup> AccountGroups { get; set; }
        public virtual DbSet<AccountLevel> AccountLevels { get; set; }
        public virtual DbSet<AccountType> AccountTypes { get; set; }
        public virtual DbSet<AccountingReportDtl> AccountingReportDtls { get; set; }
        public virtual DbSet<ArApAccHelp> ArApAccHelps { get; set; }
        public virtual DbSet<ArApNoteType> ArApNoteTypes { get; set; }
        public virtual DbSet<ArApNotification> ArApNotifications { get; set; }
        public virtual DbSet<ArApPaymentDtl> ArApPaymentDtls { get; set; }
        public virtual DbSet<ArApPaymentHdr> ArApPaymentHdrs { get; set; }
        public virtual DbSet<ArApPrePaid> ArApPrePaids { get; set; }
        public virtual DbSet<ArDemandType> ArDemandTypes { get; set; }
        public virtual DbSet<ArabyTempView> ArabyTempViews { get; set; }
        public virtual DbSet<ArtCloseAccount> ArtCloseAccounts { get; set; }
        public virtual DbSet<ArtDistributerAccount> ArtDistributerAccounts { get; set; }
        public virtual DbSet<ArtExecuterStatment> ArtExecuterStatments { get; set; }
        public virtual DbSet<ArtPartnerAccount> ArtPartnerAccounts { get; set; }
        public virtual DbSet<BestViewArt> BestViewArts { get; set; }
        public virtual DbSet<BldEmptyRented> BldEmptyRenteds { get; set; }
        public virtual DbSet<BldTenantStatement> BldTenantStatements { get; set; }
        public virtual DbSet<BncDist1> BncDist1s { get; set; }
        public virtual DbSet<BncDist2> BncDist2s { get; set; }
        public virtual DbSet<BncDist3> BncDist3s { get; set; }
        public virtual DbSet<BncDist4> BncDist4s { get; set; }
        public virtual DbSet<BncDist5> BncDist5s { get; set; }
        public virtual DbSet<BncDistAll> BncDistAlls { get; set; }
        public virtual DbSet<BodyMeasurementFitType> BodyMeasurementFitTypes { get; set; }
        public virtual DbSet<ButtonOption> ButtonOptions { get; set; }
        public virtual DbSet<CardCount> CardCounts { get; set; }
        public virtual DbSet<CashierCreditCardType> CashierCreditCardTypes { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<CategoryItem> CategoryItems { get; set; }
        public virtual DbSet<City> Cities { get; set; }
        public virtual DbSet<CollarType> CollarTypes { get; set; }
        public virtual DbSet<CompaireSalesMnSalesOverPeriodHelp> CompaireSalesMnSalesOverPeriodHelps { get; set; }
        public virtual DbSet<Company> Companies { get; set; }
        public virtual DbSet<CompanySetting> CompanySettings { get; set; }
        public virtual DbSet<CostCenter> CostCenters { get; set; }
        public virtual DbSet<Country> Countries { get; set; }
        public virtual DbSet<CshrMonitor> CshrMonitors { get; set; }
        public virtual DbSet<CshrSalesReturn> CshrSalesReturns { get; set; }
        public virtual DbSet<CshrStatus> CshrStatuses { get; set; }
        public virtual DbSet<CustomerCompany> CustomerCompanies { get; set; }
        public virtual DbSet<CustomerCompanyDepartment> CustomerCompanyDepartments { get; set; }
        public virtual DbSet<CustomerCompanyPo> CustomerCompanyPos { get; set; }
        public virtual DbSet<CustomerHoldingCompany> CustomerHoldingCompanies { get; set; }
        public virtual DbSet<CustomerPointsSetting> CustomerPointsSettings { get; set; }
        public virtual DbSet<DailyReport> DailyReports { get; set; }
        public virtual DbSet<DeliveryService> DeliveryServices { get; set; }
        public virtual DbSet<EmbroideryPriceSetting> EmbroideryPriceSettings { get; set; }
        public virtual DbSet<ExecuterStatment> ExecuterStatments { get; set; }
        public virtual DbSet<Expense> Expenses { get; set; }
        public virtual DbSet<FabricType> FabricTypes { get; set; }
        public virtual DbSet<FabricsBranch> FabricsBranches { get; set; }
        public virtual DbSet<FabricsCompany> FabricsCompanies { get; set; }
        public virtual DbSet<FabricsSeller> FabricsSellers { get; set; }
        public virtual DbSet<FabricsTransaction> FabricsTransactions { get; set; }
        public virtual DbSet<FinancialPeriodDtl> FinancialPeriodDtls { get; set; }
        public virtual DbSet<FinancialPeriodHdr> FinancialPeriodHdrs { get; set; }
        public virtual DbSet<FinancialYear> FinancialYears { get; set; }
        public virtual DbSet<Fixing> Fixings { get; set; }
        public virtual DbSet<Getdetailsrep> Getdetailsreps { get; set; }
        public virtual DbSet<Getincomeview> Getincomeviews { get; set; }
        public virtual DbSet<GlAccTran> GlAccTrans { get; set; }
        public virtual DbSet<GlAccount> GlAccounts { get; set; }
        public virtual DbSet<GlCostCenter> GlCostCenters { get; set; }
        public virtual DbSet<Glsetting> Glsettings { get; set; }
        public virtual DbSet<GovernmentAgency> GovernmentAgencies { get; set; }
        public virtual DbSet<GrafisModelDetail> GrafisModelDetails { get; set; }
        public virtual DbSet<GrafisModelHeader> GrafisModelHeaders { get; set; }
        public virtual DbSet<Helper> Helpers { get; set; }
        public virtual DbSet<Helper2> Helper2s { get; set; }
        public virtual DbSet<HrDepartment> HrDepartments { get; set; }
        public virtual DbSet<HrSection> HrSections { get; set; }
        public virtual DbSet<ImFeature> ImFeatures { get; set; }
        public virtual DbSet<ImFeature1> ImFeatures1 { get; set; }
        public virtual DbSet<ImItemUnitFeature> ImItemUnitFeatures { get; set; }
        public virtual DbSet<ImageCoordinate> ImageCoordinates { get; set; }
        public virtual DbSet<ImcostType> ImcostTypes { get; set; }
        public virtual DbSet<ImfeatureCatDtl> ImfeatureCatDtls { get; set; }
        public virtual DbSet<ImfeatureCatHdr> ImfeatureCatHdrs { get; set; }
        public virtual DbSet<Incomeq1> Incomeq1s { get; set; }
        public virtual DbSet<Incomeq2> Incomeq2s { get; set; }
        public virtual DbSet<Insertrlog> Insertrlogs { get; set; }
        public virtual DbSet<InvoiceCommision> InvoiceCommisions { get; set; }
        public virtual DbSet<InvoiceTransaction> InvoiceTransactions { get; set; }
        public virtual DbSet<ItemsOffer> ItemsOffers { get; set; }
        public virtual DbSet<JaketBack> JaketBacks { get; set; }
        public virtual DbSet<JaketBackSlit> JaketBackSlits { get; set; }
        public virtual DbSet<JaketBelly> JaketBellies { get; set; }
        public virtual DbSet<JaketPocket> JaketPockets { get; set; }
        public virtual DbSet<JaketShape> JaketShapes { get; set; }
        public virtual DbSet<JaketShoulder> JaketShoulders { get; set; }
        public virtual DbSet<JaketSleefe> JaketSleeves { get; set; }
        public virtual DbSet<JaketStyle> JaketStyles { get; set; }
        public virtual DbSet<JournalTransactionType> JournalTransactionTypes { get; set; }
        public virtual DbSet<KabakOption> KabakOptions { get; set; }
        public virtual DbSet<Language> Languages { get; set; }
        public virtual DbSet<LaundryService> LaundryServices { get; set; }
        public virtual DbSet<LcdataVeiw> LcdataVeiws { get; set; }
        public virtual DbSet<LzritemHistory> LzritemHistories { get; set; }
        public virtual DbSet<ManBarOption> ManBarOptions { get; set; }
        public virtual DbSet<ManBarType> ManBarTypes { get; set; }
        public virtual DbSet<ManColorOption> ManColorOptions { get; set; }
        public virtual DbSet<ManCost> ManCosts { get; set; }
        public virtual DbSet<ManCustPropertyDtl> ManCustPropertyDtls { get; set; }
        public virtual DbSet<ManCustPropertyHdr> ManCustPropertyHdrs { get; set; }
        public virtual DbSet<ManFixType> ManFixTypes { get; set; }
        public virtual DbSet<ManItemForProductionDtl> ManItemForProductionDtls { get; set; }
        public virtual DbSet<ManItemForProductionHdr> ManItemForProductionHdrs { get; set; }
        public virtual DbSet<ManItemForProductionModelTypeDtl> ManItemForProductionModelTypeDtls { get; set; }
        public virtual DbSet<ManItemProperty> ManItemProperties { get; set; }
        public virtual DbSet<ManItemPropertyDtl> ManItemPropertyDtls { get; set; }
        public virtual DbSet<ManItemPropertyDtl1> ManItemPropertyDtl1s { get; set; }
        public virtual DbSet<ManItemPropertyHdr> ManItemPropertyHdrs { get; set; }
        public virtual DbSet<ManItemforProductionDtlCost> ManItemforProductionDtlCosts { get; set; }
        public virtual DbSet<ManOrderCost> ManOrderCosts { get; set; }
        public virtual DbSet<ManOrderDtl> ManOrderDtls { get; set; }
        public virtual DbSet<ManOrderDtlBarcode> ManOrderDtlBarcodes { get; set; }
        public virtual DbSet<ManOrderHdr> ManOrderHdrs { get; set; }
        public virtual DbSet<ManOrderHdrReceive> ManOrderHdrReceives { get; set; }
        public virtual DbSet<ManOrderStatus> ManOrderStatuses { get; set; }
        public virtual DbSet<ManOrderType> ManOrderTypes { get; set; }
        public virtual DbSet<ManProductionHistory> ManProductionHistories { get; set; }
        public virtual DbSet<ManRawMaterial> ManRawMaterials { get; set; }
        public virtual DbSet<ManStatus> ManStatuses { get; set; }
        public virtual DbSet<MeeplSize> MeeplSizes { get; set; }
        public virtual DbSet<ModelPriceSetting> ModelPriceSettings { get; set; }
        public virtual DbSet<Nationality> Nationalities { get; set; }
        public virtual DbSet<NominationType> NominationTypes { get; set; }
        public virtual DbSet<Offer> Offers { get; set; }
        public virtual DbSet<OfferReason> OfferReasons { get; set; }
        public virtual DbSet<OfferType> OfferTypes { get; set; }
        public virtual DbSet<Penalty> Penalties { get; set; }
        public virtual DbSet<ProductionCapacity> ProductionCapacities { get; set; }
        public virtual DbSet<ProductionImage> ProductionImages { get; set; }
        public virtual DbSet<ProductionLine> ProductionLines { get; set; }
        public virtual DbSet<ProductionLineOperation> ProductionLineOperations { get; set; }
        public virtual DbSet<ProductionMachine> ProductionMachines { get; set; }
        public virtual DbSet<ProductionOperation> ProductionOperations { get; set; }
        public virtual DbSet<ProductionOperationCategory> ProductionOperationCategories { get; set; }
        public virtual DbSet<ProductionOperationComponent> ProductionOperationComponents { get; set; }
        public virtual DbSet<ProductionOperationMachine> ProductionOperationMachines { get; set; }
        public virtual DbSet<ProductionOperationWorker> ProductionOperationWorkers { get; set; }
        public virtual DbSet<ProductionOperationsType> ProductionOperationsTypes { get; set; }
        public virtual DbSet<ProductionOrderStatus> ProductionOrderStatuses { get; set; }
        public virtual DbSet<ProductionSetting> ProductionSettings { get; set; }
        public virtual DbSet<ProductionWorker> ProductionWorkers { get; set; }
        public virtual DbSet<ProductionWorkerCategory> ProductionWorkerCategories { get; set; }
        public virtual DbSet<ProductionWorkersOrder> ProductionWorkersOrders { get; set; }
        public virtual DbSet<PurchaseOrderDtl> PurchaseOrderDtls { get; set; }
        public virtual DbSet<PurchaseOrderHdr> PurchaseOrderHdrs { get; set; }
        public virtual DbSet<PurchaseOrderInvoice> PurchaseOrderInvoices { get; set; }
        public virtual DbSet<PurchasePrice> PurchasePrices { get; set; }
        public virtual DbSet<PurchaseRequestDtl> PurchaseRequestDtls { get; set; }
        public virtual DbSet<PurchaseRequestHdr> PurchaseRequestHdrs { get; set; }
        public virtual DbSet<Quantity> Quantities { get; set; }
        public virtual DbSet<RealEstateFinishContract> RealEstateFinishContracts { get; set; }
        public virtual DbSet<RealEstateSellContract> RealEstateSellContracts { get; set; }
        public virtual DbSet<Repairprice> Repairprices { get; set; }
        public virtual DbSet<ReportEnable> ReportEnables { get; set; }
        public virtual DbSet<SidePocketOption> SidePocketOptions { get; set; }
        public virtual DbSet<SleeveJabzourOption> SleeveJabzourOptions { get; set; }
        public virtual DbSet<SleeveType> SleeveTypes { get; set; }
        public virtual DbSet<SmallViewArt> SmallViewArts { get; set; }
        public virtual DbSet<SmsAuto> SmsAutos { get; set; }
        public virtual DbSet<SmsDel> SmsDels { get; set; }
        public virtual DbSet<SmsOut> SmsOuts { get; set; }
        public virtual DbSet<Smssetting> Smssettings { get; set; }
        public virtual DbSet<SocialStatus> SocialStatuses { get; set; }
        public virtual DbSet<SpecialOffer> SpecialOffers { get; set; }
        public virtual DbSet<State> States { get; set; }
        public virtual DbSet<StoreSafty> StoreSafties { get; set; }
        public virtual DbSet<StoreType> StoreTypes { get; set; }
        public virtual DbSet<SuppBalanceQuery> SuppBalanceQueries { get; set; }
        public virtual DbSet<SuppQurey> SuppQureys { get; set; }
        public virtual DbSet<SuppliementOrder> SuppliementOrders { get; set; }
        public virtual DbSet<TaktakOption> TaktakOptions { get; set; }
        public virtual DbSet<TblAccSystem> TblAccSystems { get; set; }
        public virtual DbSet<TblAccTran> TblAccTrans { get; set; }
        public virtual DbSet<TblAccount> TblAccounts { get; set; }
        public virtual DbSet<TblApType> TblApTypes { get; set; }
        public virtual DbSet<TblBalanceSheet> TblBalanceSheets { get; set; }
        public virtual DbSet<TblBank> TblBanks { get; set; }
        public virtual DbSet<TblBankAccount> TblBankAccounts { get; set; }
        public virtual DbSet<TblBranch> TblBranches { get; set; }
        public virtual DbSet<TblCash> TblCashes { get; set; }
        public virtual DbSet<TblCashTran> TblCashTrans { get; set; }
        public virtual DbSet<TblCashType> TblCashTypes { get; set; }
        public virtual DbSet<TblCollarOption> TblCollarOptions { get; set; }
        public virtual DbSet<TblCommonExpCategory> TblCommonExpCategories { get; set; }
        public virtual DbSet<TblCommonExpression> TblCommonExpressions { get; set; }
        public virtual DbSet<TblCompany> TblCompanies { get; set; }
        public virtual DbSet<TblComparison> TblComparisons { get; set; }
        public virtual DbSet<TblContract> TblContracts { get; set; }
        public virtual DbSet<TblCost> TblCosts { get; set; }
        public virtual DbSet<TblCostingType> TblCostingTypes { get; set; }
        public virtual DbSet<TblCurrency> TblCurrencies { get; set; }
        public virtual DbSet<TblCustomer> TblCustomers { get; set; }
        public virtual DbSet<TblDeliveryType> TblDeliveryTypes { get; set; }
        public virtual DbSet<TblEmployee> TblEmployees { get; set; }
        public virtual DbSet<TblEmployeesHist> TblEmployeesHists { get; set; }
        public virtual DbSet<TblEvalItem> TblEvalItems { get; set; }
        public virtual DbSet<TblExtraPrice> TblExtraPrices { get; set; }
        public virtual DbSet<TblFrieght> TblFrieghts { get; set; }
        public virtual DbSet<TblFunction> TblFunctions { get; set; }
        public virtual DbSet<TblGender> TblGenders { get; set; }
        public virtual DbSet<TblGroup> TblGroups { get; set; }
        public virtual DbSet<TblGroupLevel> TblGroupLevels { get; set; }
        public virtual DbSet<TblGroupSm> TblGroupSms { get; set; }
        public virtual DbSet<TblHashwaOption> TblHashwaOptions { get; set; }
        public virtual DbSet<TblInventoryDtl> TblInventoryDtls { get; set; }
        public virtual DbSet<TblInventoryHdr> TblInventoryHdrs { get; set; }
        public virtual DbSet<TblInvoice> TblInvoices { get; set; }
        public virtual DbSet<TblInvoiceDeliveryType> TblInvoiceDeliveryTypes { get; set; }
        public virtual DbSet<TblInvoiceDtl> TblInvoiceDtls { get; set; }
        public virtual DbSet<TblItem> TblItems { get; set; }
        public virtual DbSet<TblItemCard> TblItemCards { get; set; }
        public virtual DbSet<TblItemCycle> TblItemCycles { get; set; }
        public virtual DbSet<TblItemsStore> TblItemsStores { get; set; }
        public virtual DbSet<TblItemsType> TblItemsTypes { get; set; }
        public virtual DbSet<TblJournalDtl> TblJournalDtls { get; set; }
        public virtual DbSet<TblJournalDtlCostingCenter> TblJournalDtlCostingCenters { get; set; }
        public virtual DbSet<TblJournalHdr> TblJournalHdrs { get; set; }
        public virtual DbSet<TblJournalType> TblJournalTypes { get; set; }
        public virtual DbSet<TblLabelStyle> TblLabelStyles { get; set; }
        public virtual DbSet<TblLang> TblLangs { get; set; }
        public virtual DbSet<TblLanguage> TblLanguages { get; set; }
        public virtual DbSet<TblLevel> TblLevels { get; set; }
        public virtual DbSet<TblLevelFunction> TblLevelFunctions { get; set; }
        public virtual DbSet<TblLgclassification> TblLgclassifications { get; set; }
        public virtual DbSet<TblLggroup> TblLggroups { get; set; }
        public virtual DbSet<TblLgissue> TblLgissues { get; set; }
        public virtual DbSet<TblLgtype> TblLgtypes { get; set; }
        public virtual DbSet<TblLineStyle> TblLineStyles { get; set; }
        public virtual DbSet<TblModelType> TblModelTypes { get; set; }
        public virtual DbSet<TblModelTypeDetail> TblModelTypeDetails { get; set; }
        public virtual DbSet<TblMonitorDeleted> TblMonitorDeleteds { get; set; }
        public virtual DbSet<TblNewsBoard> TblNewsBoards { get; set; }
        public virtual DbSet<TblPayType> TblPayTypes { get; set; }
        public virtual DbSet<TblPocketOption> TblPocketOptions { get; set; }
        public virtual DbSet<TblRebairOption> TblRebairOptions { get; set; }
        public virtual DbSet<TblRebairOptionDtl> TblRebairOptionDtls { get; set; }
        public virtual DbSet<TblSalesOrderDtlgl> TblSalesOrderDtlgls { get; set; }
        public virtual DbSet<TblSalesOrderHdr> TblSalesOrderHdrs { get; set; }
        public virtual DbSet<TblSleeveOption> TblSleeveOptions { get; set; }
        public virtual DbSet<TblSlsCustType> TblSlsCustTypes { get; set; }
        public virtual DbSet<TblSlsItemUnit> TblSlsItemUnits { get; set; }
        public virtual DbSet<TblSlsUnit> TblSlsUnits { get; set; }
        public virtual DbSet<TblStatuUser> TblStatuUsers { get; set; }
        public virtual DbSet<TblStatus> TblStatuses { get; set; }
        public virtual DbSet<TblStore> TblStores { get; set; }
        public virtual DbSet<TblSubAccSystem> TblSubAccSystems { get; set; }
        public virtual DbSet<TblSubStore> TblSubStores { get; set; }
        public virtual DbSet<TblSuppActivity> TblSuppActivities { get; set; }
        public virtual DbSet<TblSuppClass> TblSuppClasses { get; set; }
        public virtual DbSet<TblSuppGroup> TblSuppGroups { get; set; }
        public virtual DbSet<TblSuppType> TblSuppTypes { get; set; }
        public virtual DbSet<TblSupplier> TblSuppliers { get; set; }
        public virtual DbSet<TblSysFlag> TblSysFlags { get; set; }
        public virtual DbSet<TblTatreezOption> TblTatreezOptions { get; set; }
        public virtual DbSet<TblTransInDtl> TblTransInDtls { get; set; }
        public virtual DbSet<TblTransInDtlinventory> TblTransInDtlinventories { get; set; }
        public virtual DbSet<TblTransInHdr> TblTransInHdrs { get; set; }
        public virtual DbSet<TblTransInHdrinventory> TblTransInHdrinventories { get; set; }
        public virtual DbSet<TblTransOutBom> TblTransOutBoms { get; set; }
        public virtual DbSet<TblTransOutDtl> TblTransOutDtls { get; set; }
        public virtual DbSet<TblTransOutDtlemployee> TblTransOutDtlemployees { get; set; }
        public virtual DbSet<TblTransOutDtlemployeesDelivered> TblTransOutDtlemployeesDelivereds { get; set; }
        public virtual DbSet<TblTransOutDtlmodelTypeDtl> TblTransOutDtlmodelTypeDtls { get; set; }
        public virtual DbSet<TblTransOutHdr> TblTransOutHdrs { get; set; }
        public virtual DbSet<TblTransOutHdrlog> TblTransOutHdrlogs { get; set; }
        public virtual DbSet<TblTransOutMan> TblTransOutMen { get; set; }
        public virtual DbSet<TblTransOutManProfile> TblTransOutManProfiles { get; set; }
        public virtual DbSet<TblTransReturnDtl> TblTransReturnDtls { get; set; }
        public virtual DbSet<TblTransReturnDtlCosting> TblTransReturnDtlCostings { get; set; }
        public virtual DbSet<TblTransReturnHdr> TblTransReturnHdrs { get; set; }
        public virtual DbSet<TblTransferDtl> TblTransferDtls { get; set; }
        public virtual DbSet<TblTransferHdr> TblTransferHdrs { get; set; }
        public virtual DbSet<TblTrialBlnc> TblTrialBlncs { get; set; }
        public virtual DbSet<TblZarzoorOption> TblZarzoorOptions { get; set; }
        public virtual DbSet<Tblbranchstoresetting> Tblbranchstoresettings { get; set; }
        public virtual DbSet<Tblcopy> Tblcopies { get; set; }
        public virtual DbSet<Tblgrouphdr> Tblgrouphdrs { get; set; }
        public virtual DbSet<Tblgrouppermission> Tblgrouppermissions { get; set; }
        public virtual DbSet<Tblmail> Tblmails { get; set; }
        public virtual DbSet<Tbloldthobe> Tbloldthobes { get; set; }
        public virtual DbSet<Tbloldthobe1> Tbloldthobes1 { get; set; }
        public virtual DbSet<Tblpagesfield> Tblpagesfields { get; set; }
        public virtual DbSet<Tblpermission> Tblpermissions { get; set; }
        public virtual DbSet<Tblpermissionhead> Tblpermissionheads { get; set; }
        public virtual DbSet<Tblpermissionpagedtl> Tblpermissionpagedtls { get; set; }
        public virtual DbSet<Tbluser> Tblusers { get; set; }
        public virtual DbSet<ThobeAccessory> ThobeAccessories { get; set; }
        public virtual DbSet<ThobeComponent> ThobeComponents { get; set; }
        public virtual DbSet<ThobeLengthLevelType> ThobeLengthLevelTypes { get; set; }
        public virtual DbSet<ThobeLogo> ThobeLogos { get; set; }
        public virtual DbSet<ThobeModelOption> ThobeModelOptions { get; set; }
        public virtual DbSet<ThobeSize> ThobeSizes { get; set; }
        public virtual DbSet<TotalSalesReturn> TotalSalesReturns { get; set; }
        public virtual DbSet<UniformProductionWorkersOrder> UniformProductionWorkersOrders { get; set; }
        public virtual DbSet<UniformProductionWorkersOrderDtl> UniformProductionWorkersOrderDtls { get; set; }
        public virtual DbSet<UnitsConversion> UnitsConversions { get; set; }
        public virtual DbSet<UserBankAccount> UserBankAccounts { get; set; }
        public virtual DbSet<UserBranch> UserBranches { get; set; }
        public virtual DbSet<UserCash> UserCashes { get; set; }
        public virtual DbSet<UserPrivilege> UserPrivileges { get; set; }
        public virtual DbSet<UserStore> UserStores { get; set; }
        public virtual DbSet<Useritemgroup> Useritemgroups { get; set; }
        public virtual DbSet<Useritemgroupbranch> Useritemgroupbranches { get; set; }
        public virtual DbSet<Useritemgroupdtl> Useritemgroupdtls { get; set; }
        public virtual DbSet<UsersBranch> UsersBranches { get; set; }
        public virtual DbSet<VDistCompareSupperV> VDistCompareSupperVs { get; set; }
        public virtual DbSet<VDstActual> VDstActuals { get; set; }
        public virtual DbSet<VDstCompareCust> VDstCompareCusts { get; set; }
        public virtual DbSet<VDstPlan> VDstPlans { get; set; }
        public virtual DbSet<VDstPlanSl> VDstPlanSls { get; set; }
        public virtual DbSet<VDwfCheckMatchedVacancy> VDwfCheckMatchedVacancies { get; set; }
        public virtual DbSet<VDwfgmappingApproval> VDwfgmappingApprovals { get; set; }
        public virtual DbSet<VDwfgmappingLoan> VDwfgmappingLoans { get; set; }
        public virtual DbSet<VDwfgmappingMission> VDwfgmappingMissions { get; set; }
        public virtual DbSet<VDwfgmappingPermission> VDwfgmappingPermissions { get; set; }
        public virtual DbSet<VDwfgmappingVacancy> VDwfgmappingVacancies { get; set; }
        public virtual DbSet<VOrderEmployee> VOrderEmployees { get; set; }
        public virtual DbSet<VOrderStatus> VOrderStatuses { get; set; }
        public virtual DbSet<VOrdersQuery> VOrdersQueries { get; set; }
        public virtual DbSet<VPrjHistory> VPrjHistories { get; set; }
        public virtual DbSet<VcustItem> VcustItems { get; set; }
        public virtual DbSet<VewAamaalCustAccount> VewAamaalCustAccounts { get; set; }
        public virtual DbSet<VewAccBalance> VewAccBalances { get; set; }
        public virtual DbSet<VewAccBlncByCc> VewAccBlncByCcs { get; set; }
        public virtual DbSet<VewAllContractInstallment> VewAllContractInstallments { get; set; }
        public virtual DbSet<VewBalanceSheet> VewBalanceSheets { get; set; }
        public virtual DbSet<VewBankBalance> VewBankBalances { get; set; }
        public virtual DbSet<VewBdgExpected> VewBdgExpecteds { get; set; }
        public virtual DbSet<VewBdgTermAcc> VewBdgTermAccs { get; set; }
        public virtual DbSet<VewBncCardsInBinGov> VewBncCardsInBinGovs { get; set; }
        public virtual DbSet<VewBranchesJornal> VewBranchesJornals { get; set; }
        public virtual DbSet<VewCarHistory> VewCarHistories { get; set; }
        public virtual DbSet<VewCashAccBalance> VewCashAccBalances { get; set; }
        public virtual DbSet<VewCashTran> VewCashTrans { get; set; }
        public virtual DbSet<VewCashTransDtl> VewCashTransDtls { get; set; }
        public virtual DbSet<VewCashierCash> VewCashierCashes { get; set; }
        public virtual DbSet<VewCashierCashTotal> VewCashierCashTotals { get; set; }
        public virtual DbSet<VewCc> VewCcs { get; set; }
        public virtual DbSet<VewCcBlnc> VewCcBlncs { get; set; }
        public virtual DbSet<VewCcDtl> VewCcDtls { get; set; }
        public virtual DbSet<VewCheckCard> VewCheckCards { get; set; }
        public virtual DbSet<VewCheckWallet> VewCheckWallets { get; set; }
        public virtual DbSet<VewCrDatesItemsExp> VewCrDatesItemsExps { get; set; }
        public virtual DbSet<VewCrExpense> VewCrExpenses { get; set; }
        public virtual DbSet<VewCrReturn> VewCrReturns { get; set; }
        public virtual DbSet<VewCrSale> VewCrSales { get; set; }
        public virtual DbSet<VewCrSalesBranch> VewCrSalesBranches { get; set; }
        public virtual DbSet<VewCrSalesReturn> VewCrSalesReturns { get; set; }
        public virtual DbSet<VewCrSalesReturnBranch> VewCrSalesReturnBranches { get; set; }
        public virtual DbSet<VewCrSalesReturnExpense> VewCrSalesReturnExpenses { get; set; }
        public virtual DbSet<VewCustAccount> VewCustAccounts { get; set; }
        public virtual DbSet<VewCustAccountSalesOrder> VewCustAccountSalesOrders { get; set; }
        public virtual DbSet<VewCustOutStanding> VewCustOutStandings { get; set; }
        public virtual DbSet<VewEmpsA> VewEmpsAs { get; set; }
        public virtual DbSet<VewEmpsE> VewEmpsEs { get; set; }
        public virtual DbSet<VewFaAssetStory> VewFaAssetStories { get; set; }
        public virtual DbSet<VewFaAssetsPlace> VewFaAssetsPlaces { get; set; }
        public virtual DbSet<VewFaAssetsValAddAndDeadly> VewFaAssetsValAddAndDeadlies { get; set; }
        public virtual DbSet<VewFaDepValueByGroup> VewFaDepValueByGroups { get; set; }
        public virtual DbSet<VewFaMaintenanceByGroup> VewFaMaintenanceByGroups { get; set; }
        public virtual DbSet<VewFaTotalDepSummary> VewFaTotalDepSummaries { get; set; }
        public virtual DbSet<VewFinancialbudgetByDtl> VewFinancialbudgetByDtls { get; set; }
        public virtual DbSet<VewFinancialbudgetByGroup> VewFinancialbudgetByGroups { get; set; }
        public virtual DbSet<VewHrAccount> VewHrAccounts { get; set; }
        public virtual DbSet<VewIncomeStatement> VewIncomeStatements { get; set; }
        public virtual DbSet<VewInv> VewInvs { get; set; }
        public virtual DbSet<VewInvReturn> VewInvReturns { get; set; }
        public virtual DbSet<VewItemBalance> VewItemBalances { get; set; }
        public virtual DbSet<VewItemCard> VewItemCards { get; set; }
        public virtual DbSet<VewItemCardExpDate> VewItemCardExpDates { get; set; }
        public virtual DbSet<VewItemCardItemAnalysis> VewItemCardItemAnalyses { get; set; }
        public virtual DbSet<VewItemCardQuantity> VewItemCardQuantities { get; set; }
        public virtual DbSet<VewItemCardRoute> VewItemCardRoutes { get; set; }
        public virtual DbSet<VewItemCardSireal> VewItemCardSireals { get; set; }
        public virtual DbSet<VewItemCardStore> VewItemCardStores { get; set; }
        public virtual DbSet<VewItemCardStoreQuant> VewItemCardStoreQuants { get; set; }
        public virtual DbSet<VewItemCardStoreQuantDiff> VewItemCardStoreQuantDiffs { get; set; }
        public virtual DbSet<VewItemCardValue> VewItemCardValues { get; set; }
        public virtual DbSet<VewItemStock> VewItemStocks { get; set; }
        public virtual DbSet<VewItemStore> VewItemStores { get; set; }
        public virtual DbSet<VewItemsSalesBack> VewItemsSalesBacks { get; set; }
        public virtual DbSet<VewItemsStoresSubStore> VewItemsStoresSubStores { get; set; }
        public virtual DbSet<VewItemsStoresSubStoresQnt> VewItemsStoresSubStoresQnts { get; set; }
        public virtual DbSet<VewJournalCc> VewJournalCcs { get; set; }
        public virtual DbSet<VewMrsEmpBalance> VewMrsEmpBalances { get; set; }
        public virtual DbSet<VewOcheckCard> VewOcheckCards { get; set; }
        public virtual DbSet<VewOcheckWallet> VewOcheckWallets { get; set; }
        public virtual DbSet<VewOffersOnInv> VewOffersOnInvs { get; set; }
        public virtual DbSet<VewOrderItem> VewOrderItems { get; set; }
        public virtual DbSet<VewPhysicalCountArabi> VewPhysicalCountArabis { get; set; }
        public virtual DbSet<VewPlayerAccount> VewPlayerAccounts { get; set; }
        public virtual DbSet<VewPlayerAccountQuantity> VewPlayerAccountQuantities { get; set; }
        public virtual DbSet<VewPriceList> VewPriceLists { get; set; }
        public virtual DbSet<VewPurchaseOrderQuery> VewPurchaseOrderQueries { get; set; }
        public virtual DbSet<VewSalesManComission> VewSalesManComissions { get; set; }
        public virtual DbSet<VewSalesMenPlan> VewSalesMenPlans { get; set; }
        public virtual DbSet<VewSalesOrderQuery> VewSalesOrderQueries { get; set; }
        public virtual DbSet<VewSellingPrice> VewSellingPrices { get; set; }
        public virtual DbSet<VewSoldItem> VewSoldItems { get; set; }
        public virtual DbSet<VewStockByUnit> VewStockByUnits { get; set; }
        public virtual DbSet<VewStockCost> VewStockCosts { get; set; }
        public virtual DbSet<VewStoreTran> VewStoreTrans { get; set; }
        public virtual DbSet<VewStoresRoute> VewStoresRoutes { get; set; }
        public virtual DbSet<VewSuppAccount> VewSuppAccounts { get; set; }
        public virtual DbSet<VewSuppAccountLcc> VewSuppAccountLccs { get; set; }
        public virtual DbSet<VewSuppAccountorg> VewSuppAccountorgs { get; set; }
        public virtual DbSet<VewTotDiscount> VewTotDiscounts { get; set; }
        public virtual DbSet<VewTransInOut> VewTransInOuts { get; set; }
        public virtual DbSet<VewVac> VewVacs { get; set; }
        public virtual DbSet<VewWorkOrder> VewWorkOrders { get; set; }
        public virtual DbSet<VewbncCrdsInSection> VewbncCrdsInSections { get; set; }
        public virtual DbSet<VewfrtFileStatement> VewfrtFileStatements { get; set; }
        public virtual DbSet<ViewArt> ViewArts { get; set; }
        public virtual DbSet<ViewAsstesDtl> ViewAsstesDtls { get; set; }
        public virtual DbSet<ViewBldOwnerStatement> ViewBldOwnerStatements { get; set; }
        public virtual DbSet<ViewCashierCreditCardType> ViewCashierCreditCardTypes { get; set; }
        public virtual DbSet<ViewCashierRegister> ViewCashierRegisters { get; set; }
        public virtual DbSet<ViewDiscountByBranch> ViewDiscountByBranches { get; set; }
        public virtual DbSet<ViewIssueDocument> ViewIssueDocuments { get; set; }
        public virtual DbSet<ViewItemAnalysis> ViewItemAnalyses { get; set; }
        public virtual DbSet<ViewItemAnalysisold> ViewItemAnalysisolds { get; set; }
        public virtual DbSet<ViewLc> ViewLcs { get; set; }
        public virtual DbSet<ViewMaintinanceItemInvoice> ViewMaintinanceItemInvoices { get; set; }
        public virtual DbSet<ViewProdIssuedCost> ViewProdIssuedCosts { get; set; }
        public virtual DbSet<ViewRawnk> ViewRawnks { get; set; }
        public virtual DbSet<ViewReturnReasonDetail> ViewReturnReasonDetails { get; set; }
        public virtual DbSet<ViewReturnReasonSummary> ViewReturnReasonSummaries { get; set; }
        public virtual DbSet<ViewSale> ViewSales { get; set; }
        public virtual DbSet<ViewSalesBranch> ViewSalesBranches { get; set; }
        public virtual DbSet<ViewSalesByMonth> ViewSalesByMonths { get; set; }
        public virtual DbSet<ViewSalesCommission> ViewSalesCommissions { get; set; }
        public virtual DbSet<ViewSalesTax> ViewSalesTaxes { get; set; }
        public virtual DbSet<ViewTaskHistory> ViewTaskHistories { get; set; }
        public virtual DbSet<ViewTotalPurchase> ViewTotalPurchases { get; set; }
        public virtual DbSet<ViewTotalSalesPayment> ViewTotalSalesPayments { get; set; }
        public virtual DbSet<ViewVisit> ViewVisits { get; set; }
        public virtual DbSet<ViewallItem> ViewallItems { get; set; }
        public virtual DbSet<ViewbankAccountFacilityTransaction> ViewbankAccountFacilityTransactions { get; set; }
        public virtual DbSet<ViewbldGenerateInvoice> ViewbldGenerateInvoices { get; set; }
        public virtual DbSet<Viewcashier> Viewcashiers { get; set; }
        public virtual DbSet<Viewcosting> Viewcostings { get; set; }
        public virtual DbSet<ViewhelpSalesByItemPrice> ViewhelpSalesByItemPrices { get; set; }
        public virtual DbSet<ViewimItemUnitFeature> ViewimItemUnitFeatures { get; set; }
        public virtual DbSet<ViewlabourCost> ViewlabourCosts { get; set; }
        public virtual DbSet<ViewmanCompareItemProduced> ViewmanCompareItemProduceds { get; set; }
        public virtual DbSet<ViewmanCompareItemUsed> ViewmanCompareItemUseds { get; set; }
        public virtual DbSet<ViewmanCostofItemUsed> ViewmanCostofItemUseds { get; set; }
        public virtual DbSet<ViewmanSalesOrder> ViewmanSalesOrders { get; set; }
        public virtual DbSet<ViewmanStepCost> ViewmanStepCosts { get; set; }
        public virtual DbSet<Viewrent> Viewrents { get; set; }
        public virtual DbSet<ViewsalesByItemPrice> ViewsalesByItemPrices { get; set; }
        public virtual DbSet<ViewzeroItemHelp> ViewzeroItemHelps { get; set; }
        public virtual DbSet<VwAgentStatment> VwAgentStatments { get; set; }
        public virtual DbSet<VwCostForStoreOne> VwCostForStoreOnes { get; set; }
        public virtual DbSet<VwGlFinalList> VwGlFinalLists { get; set; }
        public virtual DbSet<VwItemBalance> VwItemBalances { get; set; }
        public virtual DbSet<VwItemsUnit> VwItemsUnits { get; set; }
        public virtual DbSet<VwNegativeBalance> VwNegativeBalances { get; set; }
        public virtual DbSet<VwReorderPoint> VwReorderPoints { get; set; }
        public virtual DbSet<VwSalesByCust> VwSalesByCusts { get; set; }
        public virtual DbSet<VwStockByItem> VwStockByItems { get; set; }
        public virtual DbSet<VwTotalCost> VwTotalCosts { get; set; }
        public virtual DbSet<VwTotalPurchase> VwTotalPurchases { get; set; }
        public virtual DbSet<VwTotalSale> VwTotalSales { get; set; }
        public virtual DbSet<VwTotalSalesHabib> VwTotalSalesHabibs { get; set; }
        public virtual DbSet<VwTotalSalesSupp> VwTotalSalesSupps { get; set; }
        public virtual DbSet<VwTotalSalesWithReturn> VwTotalSalesWithReturns { get; set; }
        public virtual DbSet<VwTransReturn> VwTransReturns { get; set; }
        public virtual DbSet<VwinOutSummationQuantity> VwinOutSummationQuantities { get; set; }
        public virtual DbSet<VwinOutSummationQuantityArabi> VwinOutSummationQuantityArabis { get; set; }
        public virtual DbSet<VwinOutSummationQuantityInventory> VwinOutSummationQuantityInventories { get; set; }
        public virtual DbSet<VwitemAvarageCost> VwitemAvarageCosts { get; set; }
        public virtual DbSet<WeavingType> WeavingTypes { get; set; }
        public virtual DbSet<WithdrawType> WithdrawTypes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Data Source=54.244.198.217;Initial Catalog=New_Test;User Id=IS_Gridea;Password=P@ssword.gridea;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "Arabic_CI_AS");

            modelBuilder.Entity<AccountActivity>(entity =>
            {
                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ParentId).HasColumnName("ParentID");
            });

            modelBuilder.Entity<AccountAnalysisType>(entity =>
            {
                entity.ToTable("AccountAnalysisType");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<AccountBalance>(entity =>
            {
                entity.ToTable("AccountBalance");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.AccountId).HasColumnName("AccountID");

                entity.Property(e => e.CreditForgin).HasColumnType("money");

                entity.Property(e => e.CreditLocal).HasColumnType("money");

                entity.Property(e => e.CurrencyId).HasColumnName("CurrencyID");

                entity.Property(e => e.DebitForgin).HasColumnType("money");

                entity.Property(e => e.DebitLocal).HasColumnType("money");
            });

            modelBuilder.Entity<AccountCloseType>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<AccountGroup>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<AccountLevel>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<AccountType>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<AccountingReportDtl>(entity =>
            {
                entity.ToTable("AccountingReportDtl");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.AccountIds)
                    .IsRequired()
                    .HasColumnName("AccountIDs")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.AccountTypeId).HasColumnName("AccountTypeID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.HdrId).HasColumnName("HdrID");
            });

            modelBuilder.Entity<ArApAccHelp>(entity =>
            {
                entity.HasKey(e => e.EntityId);

                entity.ToTable("ArApAccHelp");

                entity.Property(e => e.EntityId).HasColumnName("EntityID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(512);

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.MainEntityId).HasColumnName("MainEntityID");

                entity.Property(e => e.Rate).HasColumnType("money");

                entity.Property(e => e.SuppCust)
                    .HasColumnName("Supp_Cust")
                    .HasComment("1 - Customer     2 - Supplier");

                entity.Property(e => e.ValueCrdtLocal).HasComputedColumnSql("([ValueCrdtFrgn]*[rate])", false);

                entity.Property(e => e.ValueDebtFrgn).HasColumnType("money");

                entity.Property(e => e.ValueDebtLocal)
                    .HasColumnType("money")
                    .HasComputedColumnSql("([ValueDebtFrgn]*[rate])", false);
            });

            modelBuilder.Entity<ArApNoteType>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("ArApNoteType");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ArApNotification>(entity =>
            {
                entity.HasKey(e => e.Serial)
                    .HasName("PK_tblNotification");

                entity.ToTable("ArApNotification");

                entity.Property(e => e.DemandId).HasColumnName("DemandID");

                entity.Property(e => e.EntityId).HasColumnName("EntityID");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FDeleted).HasColumnName("fDeleted");

                entity.Property(e => e.FInvDate)
                    .IsRequired()
                    .HasMaxLength(12)
                    .HasColumnName("fInvDate")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FInvPaid).HasColumnName("fInvPaid");

                entity.Property(e => e.FInvRemain)
                    .HasColumnName("fInvRemain")
                    .HasComputedColumnSql("([fNoteValue]-[fInvPaid])", false);

                entity.Property(e => e.FNoteDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fNoteDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FNoteDesc)
                    .IsRequired()
                    .HasMaxLength(512)
                    .HasColumnName("fNoteDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNoteId).HasColumnName("fNoteID");

                entity.Property(e => e.FNoteReason)
                    .IsRequired()
                    .HasMaxLength(80)
                    .HasColumnName("fNoteReason")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNoteType).HasColumnName("fNoteType");

                entity.Property(e => e.FNoteValue)
                    .HasColumnType("money")
                    .HasColumnName("fNoteValue");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FReplicated).HasColumnName("fReplicated");

                entity.Property(e => e.Fuid).HasColumnName("fuid");

                entity.Property(e => e.JournalId).HasColumnName("JournalID");

                entity.Property(e => e.LocalValue)
                    .HasColumnType("money")
                    .HasComputedColumnSql("([Rate]*[fNoteValue])", false);

                entity.Property(e => e.LomarRp).HasColumnName("LomarRP");

                entity.Property(e => e.Rate).HasColumnType("money");

                entity.Property(e => e.Salesorderno).HasColumnName("salesorderno");

                entity.Property(e => e.SuppCust)
                    .HasColumnName("Supp_Cust")
                    .HasComment("1 - Customer     2 - Supplier");

                entity.HasOne(d => d.FNoteTypeNavigation)
                    .WithMany(p => p.ArApNotifications)
                    .HasForeignKey(d => d.FNoteType)
                    .HasConstraintName("FK_ArApNotification_ArApNoteType");
            });

            modelBuilder.Entity<ArApPaymentDtl>(entity =>
            {
                entity.ToTable("ArApPaymentDtl");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FDeleted)
                    .HasColumnName("fDeleted")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FPayAmount)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("fPayAmount");

                entity.Property(e => e.FPayCode).HasColumnName("fPayCode");

                entity.Property(e => e.FPayInvoice).HasColumnName("fPayInvoice");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FReplicated)
                    .HasColumnName("fReplicated")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PayInvDate).HasColumnType("datetime");

                entity.Property(e => e.PrePaidId).HasColumnName("PrePaidID");

                entity.Property(e => e.TypeId).HasColumnName("TypeID");

                entity.HasOne(d => d.FPayCodeNavigation)
                    .WithMany(p => p.ArApPaymentDtls)
                    .HasForeignKey(d => d.FPayCode)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_tblPaymentDetail_tblPaymentHdr");
            });

            modelBuilder.Entity<ArApPaymentHdr>(entity =>
            {
                entity.HasKey(e => e.FPayCode)
                    .HasName("PK_tblPaymentHdr");

                entity.ToTable("ArApPaymentHdr");

                entity.Property(e => e.FPayCode)
                    .ValueGeneratedNever()
                    .HasColumnName("fPayCode");

                entity.Property(e => e.AccountId)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("AccountID")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.BankId).HasColumnName("BankID");

                entity.Property(e => e.CashId).HasColumnName("CashID");

                entity.Property(e => e.CheckDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CheckNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CurBranchId).HasColumnName("CurBranchID");

                entity.Property(e => e.EntityId).HasColumnName("EntityID");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCurId).HasColumnName("fCurID");

                entity.Property(e => e.FDeleted).HasColumnName("fDeleted");

                entity.Property(e => e.FNotes)
                    .IsRequired()
                    .HasMaxLength(512)
                    .HasColumnName("fNotes")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FPayDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fPayDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FPayDesc)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("fPayDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FPayType)
                    .HasColumnName("fPayType")
                    .HasComment("0 - Cach   1 - Cheque   2 - PrePaid");

                entity.Property(e => e.FPayValue)
                    .HasColumnType("money")
                    .HasColumnName("fPayValue");

                entity.Property(e => e.FPerson)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fPerson")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FReceiptNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fReceiptNo")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FReplicated).HasColumnName("fReplicated");

                entity.Property(e => e.LocalVal).HasColumnType("money");

                entity.Property(e => e.LomarRp).HasColumnName("LomarRP");

                entity.Property(e => e.PrePaidId).HasColumnName("PrePaidID");

                entity.Property(e => e.SuppCust)
                    .HasColumnName("Supp_Cust")
                    .HasComment("1 - Customer     2 - Supplier");

                entity.HasOne(d => d.FCur)
                    .WithMany(p => p.ArApPaymentHdrs)
                    .HasForeignKey(d => d.FCurId)
                    .HasConstraintName("FK_tblPaymentHdr_tblCurrency");

                entity.HasOne(d => d.FPayTypeNavigation)
                    .WithMany(p => p.ArApPaymentHdrs)
                    .HasForeignKey(d => d.FPayType)
                    .HasConstraintName("FK_tblPaymentHdr_tblPayType");
            });

            modelBuilder.Entity<ArApPrePaid>(entity =>
            {
                entity.ToTable("ArApPrePaid");

                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.AccountId)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("AccountID")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.AgentId).HasColumnName("AgentID");

                entity.Property(e => e.AuditDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.BankAccountFacilityId).HasColumnName("BankAccountFacilityID");

                entity.Property(e => e.BankId).HasColumnName("BankID");

                entity.Property(e => e.BranchId).HasColumnName("BranchID");

                entity.Property(e => e.CashId).HasColumnName("CashID");

                entity.Property(e => e.CheckId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("CheckID")
                    .HasDefaultValueSql("('')")
                    .HasComment("رقم الشيك");

                entity.Property(e => e.CheckNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CheckReceiptId).HasColumnName("CheckReceiptID");

                entity.Property(e => e.ContractId).HasColumnName("ContractID");

                entity.Property(e => e.CopyAdvAmount).HasComment("غير مستخدمة فغي هذا الجدول- صاريف النسخ والدعايا");

                entity.Property(e => e.CurBranchId).HasColumnName("CurBranchID");

                entity.Property(e => e.CustId).HasColumnName("CustID");

                entity.Property(e => e.CustomerId).HasColumnName("CustomerID");

                entity.Property(e => e.DistributerId).HasColumnName("DistributerID");

                entity.Property(e => e.EmpId).HasColumnName("EmpID");

                entity.Property(e => e.FCurCode).HasColumnName("fCurCode");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FDueDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDueDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FilmId).HasColumnName("FilmID");

                entity.Property(e => e.Fuid).HasColumnName("fuid");

                entity.Property(e => e.HdrId).HasColumnName("HdrID");

                entity.Property(e => e.JournalId).HasColumnName("JournalID");

                entity.Property(e => e.Lcnumber)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("LCNumber")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.LocalValue).HasComputedColumnSql("([val]*[rate])", false);

                entity.Property(e => e.LomarRp).HasColumnName("LomarRP");

                entity.Property(e => e.Notes)
                    .IsRequired()
                    .HasMaxLength(512)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.PartnerId).HasColumnName("PartnerID");

                entity.Property(e => e.PayType).HasComment("1-Cash         2-Cheaque");

                entity.Property(e => e.ProdTypeId).HasColumnName("ProdTypeID");

                entity.Property(e => e.Rate)
                    .HasColumnType("money")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.Remain).HasComputedColumnSql("(([val]-[used])-[Returned])", false);

                entity.Property(e => e.SalesManId).HasColumnName("SalesManID");

                entity.Property(e => e.StatusId).HasColumnName("StatusID");

                entity.Property(e => e.SuppId).HasColumnName("SuppID");

                entity.Property(e => e.ToBank)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.TxtCcExpense).HasColumnName("txtCC_Expense");

                entity.Property(e => e.Type).HasComment("1-Customer    2-Supplier   3-prj From Cust   4-prj To Executer");
            });

            modelBuilder.Entity<ArDemandType>(entity =>
            {
                entity.HasKey(e => e.DemandTypeId);

                entity.Property(e => e.DemandTypeId)
                    .ValueGeneratedNever()
                    .HasColumnName("DemandTypeID");

                entity.Property(e => e.AccountId).HasColumnName("AccountID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ArabyTempView>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ArabyTemp_View");

                entity.Property(e => e.AbsentWithPermission)
                    .IsRequired()
                    .HasMaxLength(9)
                    .IsUnicode(false);

                entity.Property(e => e.AbsentWithoutPermission)
                    .IsRequired()
                    .HasMaxLength(13)
                    .IsUnicode(false);

                entity.Property(e => e.ArriveAt)
                    .HasMaxLength(7)
                    .IsUnicode(false);

                entity.Property(e => e.ArriveTime)
                    .HasMaxLength(7)
                    .IsUnicode(false);

                entity.Property(e => e.BranchName).HasMaxLength(40);

                entity.Property(e => e.DelayInYear).HasColumnType("numeric(18, 6)");

                entity.Property(e => e.DelayInmonth).HasColumnType("numeric(18, 6)");

                entity.Property(e => e.DelayPeriod)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.DelayTime)
                    .HasMaxLength(7)
                    .IsUnicode(false);

                entity.Property(e => e.DelayTimeCount).HasColumnType("numeric(1, 1)");

                entity.Property(e => e.DelayValue).HasColumnType("numeric(1, 1)");

                entity.Property(e => e.DepartName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");

                entity.Property(e => e.EmpName).HasMaxLength(50);

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA");

                entity.Property(e => e.LeaveAt)
                    .HasMaxLength(7)
                    .IsUnicode(false);

                entity.Property(e => e.LeaveTime)
                    .HasMaxLength(7)
                    .IsUnicode(false);

                entity.Property(e => e.LeveBeforePeriod)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.LeveBeforeTimeCount).HasColumnType("numeric(1, 1)");

                entity.Property(e => e.LeveBeforeValue).HasColumnType("numeric(1, 1)");

                entity.Property(e => e.LogDate)
                    .HasColumnType("datetime")
                    .HasColumnName("logDate");

                entity.Property(e => e.LogId).HasColumnName("logId");

                entity.Property(e => e.OverPeriod)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.OverTime)
                    .HasMaxLength(7)
                    .IsUnicode(false);

                entity.Property(e => e.OverTimeCount).HasColumnType("numeric(1, 1)");

                entity.Property(e => e.OverValue).HasColumnType("numeric(1, 1)");

                entity.Property(e => e.PeriodId).HasColumnName("PeriodID");

                entity.Property(e => e.SectionName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.StatusId).HasColumnName("StatusID");

                entity.Property(e => e.WithTimeCount).HasColumnType("numeric(1, 1)");

                entity.Property(e => e.WithValue).HasColumnType("numeric(1, 1)");

                entity.Property(e => e.WithoutTimeCount).HasColumnType("numeric(1, 1)");

                entity.Property(e => e.WithoutValue).HasColumnType("numeric(1, 1)");
            });

            modelBuilder.Entity<ArtCloseAccount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ArtCloseAccount");

                entity.Property(e => e.ContractId).HasColumnName("ContractID");

                entity.Property(e => e.DocDate).HasColumnType("datetime");

                entity.Property(e => e.FilmId).HasColumnName("FilmID");

                entity.Property(e => e.TypeId).HasColumnName("TypeID");
            });

            modelBuilder.Entity<ArtDistributerAccount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ArtDistributerAccount");

                entity.Property(e => e.DistributerId).HasColumnName("DistributerID");

                entity.Property(e => e.DocDate).HasColumnType("datetime");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Notes)
                    .IsRequired()
                    .HasMaxLength(150);
            });

            modelBuilder.Entity<ArtExecuterStatment>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ArtExecuterStatment");

                entity.Property(e => e.DocDate).HasColumnType("datetime");

                entity.Property(e => e.ExecuterId).HasColumnName("ExecuterID");

                entity.Property(e => e.FilmId).HasColumnName("FilmID");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Notes)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.TypeId).HasColumnName("TypeID");
            });

            modelBuilder.Entity<ArtPartnerAccount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ArtPartnerAccount");

                entity.Property(e => e.Credit).HasColumnName("credit");

                entity.Property(e => e.DocDate).HasColumnType("datetime");

                entity.Property(e => e.Notes)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.PartnerId).HasColumnName("PartnerID");
            });

            modelBuilder.Entity<BestViewArt>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("BestViewArt");

                entity.Property(e => e.FilmId).HasColumnName("FilmID");
            });

            modelBuilder.Entity<BldEmptyRented>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("bldEmptyRented");

                entity.Property(e => e.Empty).HasColumnName("empty");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FOwnerId).HasColumnName("fOwnerID");
            });

            modelBuilder.Entity<BldTenantStatement>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("bldTenantStatement");

                entity.Property(e => e.BuildingId).HasColumnName("BuildingID");

                entity.Property(e => e.CurId).HasColumnName("CurID");

                entity.Property(e => e.DocDate).HasColumnType("datetime");

                entity.Property(e => e.DocId).HasColumnName("DocID");

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.TenantId).HasColumnName("TenantID");

                entity.Property(e => e.TypeId).HasColumnName("TypeID");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");
            });

            modelBuilder.Entity<BncDist1>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("bncDist1");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FParentGroup).HasColumnName("fParentGroup");
            });

            modelBuilder.Entity<BncDist2>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("bncDist2");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FParentGroup).HasColumnName("fParentGroup");
            });

            modelBuilder.Entity<BncDist3>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("bncDist3");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FParentGroup).HasColumnName("fParentGroup");
            });

            modelBuilder.Entity<BncDist4>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("bncDist4");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FParentGroup).HasColumnName("fParentGroup");
            });

            modelBuilder.Entity<BncDist5>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("bncDist5");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FParentGroup).HasColumnName("fParentGroup");
            });

            modelBuilder.Entity<BncDistAll>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("bncDistAll");

                entity.Property(e => e.Lvl1Id).HasColumnName("Lvl1ID");

                entity.Property(e => e.Lvl1fName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Lvl1fNameA)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Lvl2Id).HasColumnName("Lvl2ID");

                entity.Property(e => e.Lvl2fName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Lvl2fNameA)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Lvl3Id).HasColumnName("Lvl3ID");

                entity.Property(e => e.Lvl3fName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Lvl3fNameA)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Lvl4Id).HasColumnName("Lvl4ID");

                entity.Property(e => e.Lvl4fName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Lvl4fNameA)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Lvl5Id).HasColumnName("Lvl5ID");

                entity.Property(e => e.Lvl5fName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Lvl5fNameA)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<BodyMeasurementFitType>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ButtonOption>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");
            });

            modelBuilder.Entity<CardCount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CardCount");

                entity.Property(e => e.CardsCount).HasColumnName("cardsCount");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc");

                entity.Property(e => e.FPostedVerified).HasColumnName("fPostedVerified");

                entity.Property(e => e.TransactionHdrId).HasColumnName("TransactionHdrID");

                entity.Property(e => e.TypeId).HasColumnName("TypeID");
            });

            modelBuilder.Entity<CashierCreditCardType>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CashierCreditCardType");

                entity.Property(e => e.EmpId).HasColumnName("EmpID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Category");

                entity.Property(e => e.CategoryId).HasColumnName("CategoryID");

                entity.Property(e => e.CategoryCode).HasMaxLength(100);

                entity.Property(e => e.CategoryName).HasMaxLength(100);

                entity.Property(e => e.CategoryNameArabic).HasMaxLength(100);
            });

            modelBuilder.Entity<CategoryItem>(entity =>
            {
                entity.HasKey(e => e.CiId);

                entity.ToTable("CategoryItem");

                entity.Property(e => e.CiId).HasColumnName("ciID");

                entity.Property(e => e.CategoryId).HasColumnName("CategoryID");

                entity.Property(e => e.CiName)
                    .HasMaxLength(100)
                    .HasColumnName("ciName");

                entity.Property(e => e.CiNameA)
                    .HasMaxLength(100)
                    .HasColumnName("ciNameA");

                entity.Property(e => e.Code)
                    .HasMaxLength(100)
                    .HasColumnName("code");

                entity.Property(e => e.Number).HasColumnName("number");
            });

            modelBuilder.Entity<City>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.StateId).HasColumnName("StateID");

                entity.HasOne(d => d.State)
                    .WithMany(p => p.Cities)
                    .HasForeignKey(d => d.StateId)
                    .HasConstraintName("FK_Cities_States");
            });

            modelBuilder.Entity<CollarType>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<CompaireSalesMnSalesOverPeriodHelp>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CompaireSalesMnSalesOverPeriodHelp");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FItemCode).HasColumnName("fItemCode");

                entity.Property(e => e.FPlayer).HasColumnName("fPlayer");

                entity.Property(e => e.FSupplierId).HasColumnName("fSupplierID");

                entity.Property(e => e.FTransed).HasColumnName("fTransed");
            });

            modelBuilder.Entity<Company>(entity =>
            {
                entity.ToTable("Company");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicAddress)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.BackWidth).HasColumnType("decimal(19, 4)");

                entity.Property(e => e.Blue).HasDefaultValueSql("((255))");

                entity.Property(e => e.CardExportNo)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.CardImportNo)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.CommercialRegisterNo)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.EnglishAddress)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.FacebookPage)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.FaxNo)
                    .IsRequired()
                    .HasMaxLength(10);

                entity.Property(e => e.Green).HasDefaultValueSql("((255))");

                entity.Property(e => e.InstagramPage)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.InvoiceNote)
                    .IsRequired()
                    .HasMaxLength(1000)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.LargeLogo).HasColumnType("image");

                entity.Property(e => e.Red).HasDefaultValueSql("((255))");

                entity.Property(e => e.SalesorderNote)
                    .IsRequired()
                    .HasMaxLength(1000)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SmallLogo).HasColumnType("image");

                entity.Property(e => e.SnapChatAccount)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.TaxNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.TelephoneNo1)
                    .IsRequired()
                    .HasMaxLength(10);

                entity.Property(e => e.TelephoneNo2)
                    .IsRequired()
                    .HasMaxLength(10);

                entity.Property(e => e.TelephoneNo3)
                    .IsRequired()
                    .HasMaxLength(10);

                entity.Property(e => e.TwitterAccount)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.UniqueNo)
                    .IsRequired()
                    .HasMaxLength(15);

                entity.Property(e => e.WebSite)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.XmlPath)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.XsmallLength).HasColumnName("XSmallLength");

                entity.Property(e => e.YoutubeChannel)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<CompanySetting>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.CountryCode)
                    .IsRequired()
                    .HasMaxLength(5)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ItemLength)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ThobeType).HasColumnType("decimal(19, 2)");
            });

            modelBuilder.Entity<CostCenter>(entity =>
            {
                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ParentId).HasColumnName("ParentID");
            });

            modelBuilder.Entity<Country>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<CshrMonitor>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CshrMonitor");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FInvValue)
                    .HasColumnType("money")
                    .HasColumnName("fInvValue");

                entity.Property(e => e.FUserId).HasColumnName("fUserID");

                entity.Property(e => e.PettyCashValue).HasColumnType("money");

                entity.Property(e => e.Type).HasColumnName("TYPE");
            });

            modelBuilder.Entity<CshrSalesReturn>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CshrSalesReturn");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FDisc).HasColumnName("fDisc");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FItemCode).HasColumnName("fItemCode");

                entity.Property(e => e.FItemTax).HasColumnName("fItemTax");

                entity.Property(e => e.FPrice).HasColumnName("fPrice");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemPrice).HasColumnName("itemPrice");

                entity.Property(e => e.Rquantity)
                    .HasColumnType("money")
                    .HasColumnName("RQuantity");

                entity.Property(e => e.Rtotal).HasColumnName("RTotal");

                entity.Property(e => e.Squantity).HasColumnName("SQuantity");

                entity.Property(e => e.Stotal).HasColumnName("STotal");
            });

            modelBuilder.Entity<CshrStatus>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("cshrStatus");

                entity.Property(e => e.EmpId).HasColumnName("EmpID");

                entity.Property(e => e.Fdate)
                    .HasColumnType("datetime")
                    .HasColumnName("fdate");
            });

            modelBuilder.Entity<CustomerCompany>(entity =>
            {
                entity.ToTable("CustomerCompany");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.ChargePerson)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ChargePersonEmail)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ChargePersonMobile)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ChargePersonTitle)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.HoldingCompanyId).HasColumnName("HoldingCompanyID");
            });

            modelBuilder.Entity<CustomerCompanyDepartment>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.CustomerCompanyId).HasColumnName("CustomerCompanyID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<CustomerCompanyPo>(entity =>
            {
                entity.ToTable("CustomerCompanyPO");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Buyer)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CustomerCompanyId).HasColumnName("CustomerCompanyID");

                entity.Property(e => e.DateIn)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<CustomerHoldingCompany>(entity =>
            {
                entity.ToTable("CustomerHoldingCompany");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<CustomerPointsSetting>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");
            });

            modelBuilder.Entity<DailyReport>(entity =>
            {
                entity.HasKey(e => e.DrId);

                entity.ToTable("DAILY_REPORT");

                entity.Property(e => e.DrId).HasColumnName("DR_ID");

                entity.Property(e => e.DaRecord).HasColumnName("DA_RECORD");

                entity.Property(e => e.DaType).HasColumnName("DA_TYPE");

                entity.Property(e => e.DrDate)
                    .HasColumnType("datetime")
                    .HasColumnName("DR_DATE");

                entity.Property(e => e.DrStatus).HasColumnName("DR_STATUS");
            });

            modelBuilder.Entity<DeliveryService>(entity =>
            {
                entity.ToTable("DeliveryService");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DeliveryValue).HasColumnType("decimal(19, 4)");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<EmbroideryPriceSetting>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");
            });

            modelBuilder.Entity<ExecuterStatment>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ExecuterStatment");

                entity.Property(e => e.ExecuterId).HasColumnName("ExecuterID");

                entity.Property(e => e.FilmId).HasColumnName("FilmID");

                entity.Property(e => e.TypeId).HasColumnName("TypeID");
            });

            modelBuilder.Entity<Expense>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("Expense");

                entity.Property(e => e.Expense1).HasColumnName("Expense");

                entity.Property(e => e.FilmId).HasColumnName("FilmID");
            });

            modelBuilder.Entity<FabricType>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");
            });

            modelBuilder.Entity<FabricsBranch>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FabricCompanyId).HasColumnName("FabricCompanyID");
            });

            modelBuilder.Entity<FabricsCompany>(entity =>
            {
                entity.ToTable("FabricsCompany");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.AccountNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<FabricsSeller>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.BankId).HasColumnName("BankID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FabricBranchId).HasColumnName("FabricBranchID");

                entity.Property(e => e.MobileNo)
                    .IsRequired()
                    .HasMaxLength(15)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.PersonalAccountNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Username)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<FabricsTransaction>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.CustomerId).HasColumnName("CustomerID");

                entity.Property(e => e.CustomerName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.MobileNo)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.SellerId).HasColumnName("SellerID");

                entity.Property(e => e.TransDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<FinancialPeriodDtl>(entity =>
            {
                entity.ToTable("FinancialPeriodDtl");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.MonthFrom).HasColumnType("datetime");

                entity.Property(e => e.MonthTo).HasColumnType("datetime");

                entity.Property(e => e.PeriodId).HasColumnName("PeriodID");
            });

            modelBuilder.Entity<FinancialPeriodHdr>(entity =>
            {
                entity.ToTable("FinancialPeriodHdr");

                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.CompanyId).HasColumnName("CompanyID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.ModifiedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.PeriodEnd).HasColumnType("datetime");

                entity.Property(e => e.PeriodStart).HasColumnType("datetime");

                entity.Property(e => e.PostedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<FinancialYear>(entity =>
            {
                entity.ToTable("FinancialYear");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<Fixing>(entity =>
            {
                entity.ToTable("Fixing");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FixValue).HasColumnType("decimal(19, 4)");
            });

            modelBuilder.Entity<Getdetailsrep>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("getdetailsrep");

                entity.Property(e => e.Baid)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("baid");

                entity.Property(e => e.Branchname)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("branchname");

                entity.Property(e => e.Count1).HasColumnName("count1");

                entity.Property(e => e.Degla).HasColumnName("DEGLA");

                entity.Property(e => e.Fid).HasColumnName("fid");

                entity.Property(e => e.Newcustomers).HasColumnName("newcustomers");

                entity.Property(e => e.Sedary).HasColumnName("SEDARY");

                entity.Property(e => e.Serwal).HasColumnName("SERWAL");

                entity.Property(e => e.Thobe).HasColumnName("THOBE");
            });

            modelBuilder.Entity<Getincomeview>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("getincomeview");

                entity.Property(e => e.TransDq1).HasColumnType("money");
            });

            modelBuilder.Entity<GlAccTran>(entity =>
            {
                entity.HasKey(e => e.FId)
                    .HasName("pk_GlAccTrans");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.BlncC).HasColumnType("money");

                entity.Property(e => e.BlncD).HasColumnType("money");

                entity.Property(e => e.FCurCode).HasColumnName("fCurCode");

                entity.Property(e => e.FLevel).HasColumnName("fLevel");

                entity.Property(e => e.FParentGroup).HasColumnName("fParentGroup");

                entity.Property(e => e.TransC).HasColumnType("money");

                entity.Property(e => e.TransD).HasColumnType("money");
            });

            modelBuilder.Entity<GlAccount>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.Property(e => e.FId)
                    .HasColumnType("numeric(10, 0)")
                    .ValueGeneratedOnAdd()
                    .HasColumnName("fID");

                entity.Property(e => e.FAccId).HasColumnName("fAccID");

                entity.Property(e => e.FAccName)
                    .IsRequired()
                    .HasMaxLength(225)
                    .HasColumnName("fAccName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FCredit)
                    .HasColumnType("money")
                    .HasColumnName("fCredit");

                entity.Property(e => e.FDebit)
                    .HasColumnType("money")
                    .HasColumnName("fDebit");

                entity.Property(e => e.FEntryId)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fEntryID")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNotes)
                    .IsRequired()
                    .HasMaxLength(300)
                    .HasColumnName("fNotes")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FSubBalance)
                    .HasColumnName("fSubBalance")
                    .HasComputedColumnSql("([dbo].[GlAccBalance]([fAccID]))", false);

                entity.Property(e => e.FSubBalanceUnpost)
                    .HasColumnName("fSubBalance_Unpost")
                    .HasComputedColumnSql("([dbo].[GlAccBalance_unpost]([fAccID]))", false);

                entity.Property(e => e.FTransDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fTransDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FTransId).HasColumnName("fTransID");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.FValue)
                    .HasColumnType("money")
                    .HasColumnName("fValue");

                entity.Property(e => e.FrstLast).HasDefaultValueSql("(1)");
            });

            modelBuilder.Entity<GlCostCenter>(entity =>
            {
                entity.HasKey(e => e.CostCenterId);

                entity.ToTable("GlCostCenter");

                entity.Property(e => e.CostCenterId)
                    .ValueGeneratedNever()
                    .HasColumnName("CostCenterID");

                entity.Property(e => e.BranchId).HasColumnName("BranchID");

                entity.Property(e => e.Cclevel).HasColumnName("CCLevel");

                entity.Property(e => e.CompId).HasColumnName("CompID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(255)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(255)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(255)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<Glsetting>(entity =>
            {
                entity.ToTable("GLSettings");

                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.Hrlevel).HasColumnName("HRLevel");

                entity.Property(e => e.Vatpercent)
                    .HasColumnType("decimal(19, 4)")
                    .HasColumnName("VATPercent")
                    .HasDefaultValueSql("((0))");
            });

            modelBuilder.Entity<GovernmentAgency>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DiscountPercent).HasColumnType("decimal(19, 4)");

                entity.Property(e => e.EndDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.StartDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<GrafisModelDetail>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.GrafisModelHeaderId).HasColumnName("GrafisModelHeaderID");

                entity.Property(e => e.MeasurementId).HasColumnName("MeasurementID");

                entity.Property(e => e.Value).HasColumnType("decimal(5, 2)");
            });

            modelBuilder.Entity<GrafisModelHeader>(entity =>
            {
                entity.ToTable("GrafisModelHeader");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.TypeId).HasColumnName("TypeID");
            });

            modelBuilder.Entity<Helper>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("Helper");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");
            });

            modelBuilder.Entity<Helper2>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("Helper2");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");
            });

            modelBuilder.Entity<HrDepartment>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.BranchId).HasColumnName("BranchID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<HrSection>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ImFeature>(entity =>
            {
                entity.HasKey(e => e.FeatureId)
                    .HasName("PK_ImFeature_1");

                entity.ToTable("ImFeature");

                entity.Property(e => e.FeatureId)
                    .ValueGeneratedNever()
                    .HasColumnName("FeatureID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ImFeature1>(entity =>
            {
                entity.HasKey(e => new { e.FeatureId, e.FeatureHdrId, e.FeatureDtlId });

                entity.ToTable("ImFeatures");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.FeatureHdrId).HasColumnName("FeatureHdrID");

                entity.Property(e => e.FeatureDtlId).HasColumnName("FeatureDtlID");

                entity.HasOne(d => d.FeatureDtl)
                    .WithMany(p => p.ImFeature1s)
                    .HasForeignKey(d => d.FeatureDtlId)
                    .HasConstraintName("FK_ImFeatures_IMFeatureCatDtl");

                entity.HasOne(d => d.Feature)
                    .WithMany(p => p.ImFeature1s)
                    .HasForeignKey(d => d.FeatureId)
                    .HasConstraintName("FK_ImFeatures_ImFeature");
            });

            modelBuilder.Entity<ImItemUnitFeature>(entity =>
            {
                entity.ToTable("ImItemUnitFeature");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.FBarCode)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fBarCode")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FItemId)
                    .HasColumnName("fItemID")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FStoreId).HasColumnName("fStoreID");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.InventoryStatusId)
                    .HasColumnName("InventoryStatusID")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.ItemSize)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ItemWeight)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Labour)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Mm)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasColumnName("MM")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Ref1)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Ref2)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Yy)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasColumnName("YY")
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.FItem)
                    .WithMany(p => p.ImItemUnitFeatures)
                    .HasForeignKey(d => d.FItemId)
                    .HasConstraintName("FK_ImItemUnitFeature_tblItems");

                entity.HasOne(d => d.FUnit)
                    .WithMany(p => p.ImItemUnitFeatures)
                    .HasForeignKey(d => d.FUnitId)
                    .HasConstraintName("FK_ImItemUnitFeature_tblSlsUnits");

                entity.HasOne(d => d.Feature)
                    .WithMany(p => p.ImItemUnitFeatures)
                    .HasForeignKey(d => d.FeatureId)
                    .HasConstraintName("FK_ImItemUnitFeature_ImFeature");
            });

            modelBuilder.Entity<ImageCoordinate>(entity =>
            {
                entity.HasKey(e => e.PropertyId);

                entity.Property(e => e.PropertyId)
                    .ValueGeneratedNever()
                    .HasColumnName("PropertyID");
            });

            modelBuilder.Entity<ImcostType>(entity =>
            {
                entity.HasKey(e => e.TypeId)
                    .HasName("PK_IMCustTypes");

                entity.ToTable("IMCostTypes");

                entity.Property(e => e.TypeId)
                    .ValueGeneratedNever()
                    .HasColumnName("TypeID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Notes)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ImfeatureCatDtl>(entity =>
            {
                entity.HasKey(e => e.FeatureDtlId)
                    .HasName("PK_IMFeatureDtl");

                entity.ToTable("IMFeatureCatDtl");

                entity.Property(e => e.FeatureDtlId)
                    .ValueGeneratedNever()
                    .HasColumnName("FeatureDtlID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FeatureHdrId).HasColumnName("FeatureHdrID");

                entity.HasOne(d => d.FeatureHdr)
                    .WithMany(p => p.ImfeatureCatDtls)
                    .HasForeignKey(d => d.FeatureHdrId)
                    .HasConstraintName("FK_IMFeatureDtl_IMFeatureHdr");
            });

            modelBuilder.Entity<ImfeatureCatHdr>(entity =>
            {
                entity.HasKey(e => e.FeatureHdrId)
                    .HasName("PK_IMfeature");

                entity.ToTable("IMFeatureCatHdr");

                entity.Property(e => e.FeatureHdrId)
                    .ValueGeneratedNever()
                    .HasColumnName("FeatureHdrID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<Incomeq1>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("incomeq1");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(255)
                    .HasColumnName("fNameA");

                entity.Property(e => e.TransCq1).HasColumnType("money");

                entity.Property(e => e.TransCq2).HasColumnType("money");

                entity.Property(e => e.TransCq3).HasColumnType("money");

                entity.Property(e => e.TransCq4).HasColumnType("money");

                entity.Property(e => e.TransDq1).HasColumnType("money");

                entity.Property(e => e.TransDq2).HasColumnType("money");

                entity.Property(e => e.TransDq3).HasColumnType("money");

                entity.Property(e => e.TransDq4).HasColumnType("money");
            });

            modelBuilder.Entity<Incomeq2>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("incomeq2");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(255)
                    .HasColumnName("fNameA");

                entity.Property(e => e.TransCq1).HasColumnType("money");

                entity.Property(e => e.TransCq2).HasColumnType("money");

                entity.Property(e => e.TransCq3).HasColumnType("money");

                entity.Property(e => e.TransCq4).HasColumnType("money");

                entity.Property(e => e.TransDq1).HasColumnType("money");

                entity.Property(e => e.TransDq2).HasColumnType("money");

                entity.Property(e => e.TransDq3).HasColumnType("money");

                entity.Property(e => e.TransDq4).HasColumnType("money");
            });

            modelBuilder.Entity<Insertrlog>(entity =>
            {
                entity.HasKey(e => e.IloId);

                entity.ToTable("INSERTRLOG");

                entity.Property(e => e.IloId).HasColumnName("ILO_ID");

                entity.Property(e => e.IloAction)
                    .HasMaxLength(255)
                    .HasColumnName("ILO_ACTION");

                entity.Property(e => e.IloIp)
                    .HasMaxLength(255)
                    .HasColumnName("ILO_IP");

                entity.Property(e => e.IloOrderid)
                    .HasMaxLength(255)
                    .HasColumnName("ILO_ORDERID");

                entity.Property(e => e.IloTime)
                    .HasColumnType("datetime")
                    .HasColumnName("ILO_TIME");

                entity.Property(e => e.IloUser)
                    .HasMaxLength(255)
                    .HasColumnName("ILO_USER");
            });

            modelBuilder.Entity<InvoiceCommision>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("InvoiceCommision");

                entity.Property(e => e.FCustomerId).HasColumnName("fCustomerID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FPlayer).HasColumnName("fPlayer");

                entity.Property(e => e.FTransed).HasColumnName("fTransed");
            });

            modelBuilder.Entity<InvoiceTransaction>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("InvoiceTransactions");

                entity.Property(e => e.Currency).HasMaxLength(40);

                entity.Property(e => e.CurrencyArabicName)
                    .HasMaxLength(40)
                    .HasColumnName("Currency Arabic Name");

                entity.Property(e => e.CustomerArabicName)
                    .IsRequired()
                    .HasMaxLength(75)
                    .HasColumnName("Customer Arabic Name");

                entity.Property(e => e.CustomerName)
                    .IsRequired()
                    .HasMaxLength(75)
                    .HasColumnName("Customer Name");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(512);

                entity.Property(e => e.FCustomerId).HasColumnName("fCustomerID");

                entity.Property(e => e.InvoiceCode).HasColumnName("Invoice Code");

                entity.Property(e => e.InvoiceDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Invoice Date");

                entity.Property(e => e.InvoiceValue).HasColumnName("Invoice Value");

                entity.Property(e => e.Remain).HasColumnType("money");

                entity.Property(e => e.TotalCash).HasColumnType("money");

                entity.Property(e => e.TotalCredit).HasColumnType("money");

                entity.Property(e => e.TotalDownPayement)
                    .HasColumnType("money")
                    .HasColumnName("Total Down Payement");
            });

            modelBuilder.Entity<ItemsOffer>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.BranchIds)
                    .IsRequired()
                    .HasMaxLength(1000)
                    .HasColumnName("BranchIDs")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DateFrom)
                    .HasColumnType("date")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DateTo)
                    .HasColumnType("date")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(1000)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FabricIds)
                    .IsRequired()
                    .HasColumnName("FabricIDs")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ModelIds)
                    .IsRequired()
                    .HasColumnName("ModelIDs")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.OfferMessage)
                    .IsRequired()
                    .HasMaxLength(1000)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.OfferPhoto)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.OfferReasonId).HasColumnName("OfferReasonID");

                entity.Property(e => e.OfferTypeId).HasColumnName("OfferTypeID");
            });

            modelBuilder.Entity<JaketBack>(entity =>
            {
                entity.ToTable("JaketBack");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<JaketBackSlit>(entity =>
            {
                entity.ToTable("JaketBackSlit");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<JaketBelly>(entity =>
            {
                entity.ToTable("JaketBelly");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<JaketPocket>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<JaketShape>(entity =>
            {
                entity.ToTable("JaketShape");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.MeasurementTable)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<JaketShoulder>(entity =>
            {
                entity.ToTable("JaketShoulder");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<JaketSleefe>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<JaketStyle>(entity =>
            {
                entity.ToTable("JaketStyle");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<JournalTransactionType>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<KabakOption>(entity =>
            {
                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.SleeveTypeId).HasColumnName("SleeveTypeID");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue).HasMaxLength(50);
            });

            modelBuilder.Entity<Language>(entity =>
            {
                entity.HasKey(e => e.FLangId);

                entity.Property(e => e.FLangId)
                    .ValueGeneratedNever()
                    .HasColumnName("fLangID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')")
                    .IsFixedLength(true)
                    .UseCollation("Arabic_CI_AI");

                entity.Property(e => e.FLangName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fLangName")
                    .UseCollation("Arabic_CI_AI");
            });

            modelBuilder.Entity<LaundryService>(entity =>
            {
                entity.ToTable("LaundryService");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.LaundryValue).HasColumnType("decimal(19, 4)");
            });

            modelBuilder.Entity<LcdataVeiw>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("LCDataVeiw");

                entity.Property(e => e.CanTransmitName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.CanTransmitNameA)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.CreditAccountId)
                    .HasMaxLength(50)
                    .HasColumnName("Credit_AccountId");

                entity.Property(e => e.CreditAccountNumber).HasColumnName("Credit_AccountNumber");

                entity.Property(e => e.CreditAmount).HasColumnName("Credit_Amount");

                entity.Property(e => e.CreditBankId).HasColumnName("Credit_BankId");

                entity.Property(e => e.CreditCanTransmit).HasColumnName("Credit_CanTransmit");

                entity.Property(e => e.CreditCoverage).HasColumnName("Credit_Coverage");

                entity.Property(e => e.CreditCurrencyId).HasColumnName("Credit_CurrencyId");

                entity.Property(e => e.CreditDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Credit_Date");

                entity.Property(e => e.CreditDateOfExp)
                    .HasColumnType("datetime")
                    .HasColumnName("Credit_DateOfExp");

                entity.Property(e => e.CreditDeliveryTerms).HasColumnName("Credit_DeliveryTerms");

                entity.Property(e => e.CreditDescription)
                    .HasMaxLength(200)
                    .HasColumnName("Credit_Description");

                entity.Property(e => e.CreditDuran).HasColumnName("Credit_Duran");

                entity.Property(e => e.CreditFromDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Credit_FromDate");

                entity.Property(e => e.CreditId).HasColumnName("Credit_Id");

                entity.Property(e => e.CreditItemDesc)
                    .HasMaxLength(1000)
                    .HasColumnName("Credit_ItemDesc");

                entity.Property(e => e.CreditLastDateShip)
                    .HasColumnType("datetime")
                    .HasColumnName("Credit_LastDateShip");

                entity.Property(e => e.CreditMethod).HasColumnName("Credit_Method");

                entity.Property(e => e.CreditNumber)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasColumnName("Credit_Number");

                entity.Property(e => e.CreditPartialShip).HasColumnName("Credit_PartialShip");

                entity.Property(e => e.CreditPaymentTerm).HasColumnName("Credit_PaymentTerm");

                entity.Property(e => e.CreditPercent).HasColumnName("Credit_Percent");

                entity.Property(e => e.CreditPlaceOfExp)
                    .HasMaxLength(100)
                    .HasColumnName("Credit_PlaceOfExp");

                entity.Property(e => e.CreditRate).HasColumnName("Credit_Rate");

                entity.Property(e => e.CreditRecievePlace)
                    .HasMaxLength(50)
                    .HasColumnName("Credit_RecievePlace");

                entity.Property(e => e.CreditShipPlace)
                    .HasMaxLength(50)
                    .HasColumnName("Credit_ShipPlace");

                entity.Property(e => e.CreditShipmentType).HasColumnName("Credit_ShipmentType");

                entity.Property(e => e.CreditStatus).HasColumnName("Credit_Status");

                entity.Property(e => e.CreditSupplierId).HasColumnName("Credit_SupplierId");

                entity.Property(e => e.CreditToDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Credit_ToDate");

                entity.Property(e => e.CreditType).HasColumnName("Credit_Type");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCurName)
                    .HasMaxLength(40)
                    .HasColumnName("fCurName");

                entity.Property(e => e.FCurNameA)
                    .HasMaxLength(40)
                    .HasColumnName("fCurNameA");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(80)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(80)
                    .HasColumnName("fNameA");

                entity.Property(e => e.ItemName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("Item_Name");

                entity.Property(e => e.ItemNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("Item_NameA");

                entity.Property(e => e.LcdeliveryTermName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("LCDeliveryTermName");

                entity.Property(e => e.LcdeliveryTermNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("LCDeliveryTermNameA");

                entity.Property(e => e.LcduranName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("LCDuranName");

                entity.Property(e => e.LcduranNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("LCDuranNameA");

                entity.Property(e => e.LcmethodName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("LCMethodName");

                entity.Property(e => e.LcmethodNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("LCMethodNameA");

                entity.Property(e => e.LcpartialShipmentName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("LCPartialShipmentName");

                entity.Property(e => e.LcpartialShipmentNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("LCPartialShipmentNameA");

                entity.Property(e => e.LcpaymentTermName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("LCPaymentTermName");

                entity.Property(e => e.LcpaymentTermNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("LCPaymentTermNameA");

                entity.Property(e => e.ShipmentName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.ShipmentNameA)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.StatusName).HasMaxLength(50);

                entity.Property(e => e.StatusNameA).HasMaxLength(50);

                entity.Property(e => e.SupplierName).HasMaxLength(50);

                entity.Property(e => e.SupplierNameA).HasMaxLength(50);
            });

            modelBuilder.Entity<LzritemHistory>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("LZRItemHistory");

                entity.Property(e => e.BarCode)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FItemId)
                    .IsRequired()
                    .HasMaxLength(15)
                    .HasColumnName("fItemID");

                entity.Property(e => e.FStoreId).HasColumnName("fStoreID");

                entity.Property(e => e.FTransId).HasColumnName("fTransID");

                entity.Property(e => e.Notes)
                    .IsRequired()
                    .HasMaxLength(300);

                entity.Property(e => e.TypeId).HasColumnName("TypeID");
            });

            modelBuilder.Entity<ManBarOption>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("manBarOption");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.BarOptionId).HasColumnName("BarOptionID");

                entity.Property(e => e.HdrId).HasColumnName("HdrID");
            });

            modelBuilder.Entity<ManBarType>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("manBarType");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.BarTypeId).HasColumnName("BarTypeID");

                entity.Property(e => e.HdrId).HasColumnName("HdrID");
            });

            modelBuilder.Entity<ManColorOption>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("manColorOption");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.ColorOptionId).HasColumnName("ColorOptionID");

                entity.Property(e => e.HdrId).HasColumnName("HdrID");
            });

            modelBuilder.Entity<ManCost>(entity =>
            {
                entity.HasKey(e => e.CostId);

                entity.ToTable("manCost");

                entity.Property(e => e.CostId).HasColumnName("CostID");

                entity.Property(e => e.AccountId).HasColumnName("AccountID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.Account)
                    .WithMany(p => p.ManCosts)
                    .HasForeignKey(d => d.AccountId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_manCost_tblAccounts");
            });

            modelBuilder.Entity<ManCustPropertyDtl>(entity =>
            {
                entity.HasKey(e => e.DtlId)
                    .HasName("PK_manCustPropertyDtl_1");

                entity.ToTable("manCustPropertyDtl");

                entity.Property(e => e.DtlId)
                    .ValueGeneratedNever()
                    .HasColumnName("DtlID");

                entity.Property(e => e.CalcType).HasComment("0 if Value 1 if percent");

                entity.Property(e => e.FValue).HasColumnName("fValue");

                entity.Property(e => e.HdrId).HasColumnName("HdrID");

                entity.Property(e => e.PropertyId).HasColumnName("PropertyID");

                entity.HasOne(d => d.Hdr)
                    .WithMany(p => p.ManCustPropertyDtls)
                    .HasForeignKey(d => d.HdrId)
                    .HasConstraintName("FK_manCustPropertyDtl_manCustPropertyHdr");
            });

            modelBuilder.Entity<ManCustPropertyHdr>(entity =>
            {
                entity.HasKey(e => e.HdrId)
                    .HasName("PK_manCustProperty");

                entity.ToTable("manCustPropertyHdr");

                entity.Property(e => e.HdrId)
                    .ValueGeneratedNever()
                    .HasColumnName("HdrID");

                entity.Property(e => e.CustId).HasColumnName("CustID");

                entity.Property(e => e.FHdrValue).HasColumnName("fHdrValue");
            });

            modelBuilder.Entity<ManFixType>(entity =>
            {
                entity.HasKey(e => e.FixTypeId);

                entity.ToTable("manFixType");

                entity.Property(e => e.FixTypeId)
                    .ValueGeneratedNever()
                    .HasColumnName("FixTypeID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FValue).HasColumnName("fValue");
            });

            modelBuilder.Entity<ManItemForProductionDtl>(entity =>
            {
                entity.HasKey(e => new { e.HdrId, e.ItemId, e.UnitId, e.FeatureId, e.FExpDate, e.StepId });

                entity.ToTable("manItemForProductionDtl");

                entity.Property(e => e.HdrId).HasColumnName("HdrID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.FExpDate)
                    .HasMaxLength(10)
                    .HasColumnName("fExpDate")
                    .HasDefaultValueSql("('12 / 31 / 2500')")
                    .IsFixedLength(true);

                entity.Property(e => e.StepId).HasColumnName("StepID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FLastQuanity)
                    .HasColumnName("fLastQuanity")
                    .HasComputedColumnSql("([StandardQ]*([StandardQ]*((1)+[LostPercent]/(100))))", false);

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FQuantity)
                    .HasColumnName("fQuantity")
                    .HasComputedColumnSql("([StandardQ]*((1)+[LostPercent]/(100)))", false);

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.Serial).ValueGeneratedOnAdd();

                entity.HasOne(d => d.Hdr)
                    .WithMany(p => p.ManItemForProductionDtls)
                    .HasForeignKey(d => d.HdrId)
                    .HasConstraintName("FK_manItemForProductionDtl_manItemForProductionHdr");
            });

            modelBuilder.Entity<ManItemForProductionHdr>(entity =>
            {
                entity.HasKey(e => e.HdrId);

                entity.ToTable("manItemForProductionHdr");

                entity.Property(e => e.HdrId)
                    .ValueGeneratedNever()
                    .HasColumnName("HdrID");

                entity.Property(e => e.FActive).HasColumnName("fActive");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FDateFrom)
                    .HasColumnType("datetime")
                    .HasColumnName("fDateFrom");

                entity.Property(e => e.FDateTo)
                    .HasColumnType("datetime")
                    .HasColumnName("fDateTo");

                entity.Property(e => e.FDeleted).HasColumnName("fDeleted");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FExpDate)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fExpDate")
                    .HasDefaultValueSql("('12 / 31 / 2500')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FRate)
                    .HasColumnName("fRate")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.FUnitPrice).HasColumnName("fUnitPrice");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.FkFabricId).HasColumnName("FK_FabricID");

                entity.Property(e => e.FkTatreezeOprionId).HasColumnName("FK_TatreezeOprionID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.LineId).HasColumnName("LineID");

                entity.Property(e => e.Link).HasMaxLength(250);

                entity.Property(e => e.ModelDesc)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.PieceCost).HasDefaultValueSql("((0))");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");
            });

            modelBuilder.Entity<ManItemForProductionModelTypeDtl>(entity =>
            {
                entity.HasKey(e => e.PkId);

                entity.ToTable("ManItemForProductionModelTypeDtl");

                entity.Property(e => e.PkId).HasColumnName("PK_ID");

                entity.Property(e => e.FkManItemForProductionId).HasColumnName("FK_ManItemForProductionId");

                entity.Property(e => e.FkModelTypeDtlId).HasColumnName("FK_ModelTypeDtlID");

                entity.HasOne(d => d.FkManItemForProduction)
                    .WithMany(p => p.ManItemForProductionModelTypeDtls)
                    .HasForeignKey(d => d.FkManItemForProductionId)
                    .HasConstraintName("FK_ManItemForProductionModelTypeDtl_manItemForProductionHdr");

                entity.HasOne(d => d.FkModelTypeDtl)
                    .WithMany(p => p.ManItemForProductionModelTypeDtls)
                    .HasForeignKey(d => d.FkModelTypeDtlId)
                    .HasConstraintName("FK_ManItemForProductionModelTypeDtl_TblModelTypeDetails");
            });

            modelBuilder.Entity<ManItemProperty>(entity =>
            {
                entity.HasKey(e => e.PropertyId)
                    .HasName("PK_manProperty");

                entity.ToTable("manItemProperty");

                entity.Property(e => e.PropertyId).HasColumnName("PropertyID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(512)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.LooseFit).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.SizeTypeId).HasColumnName("SizeTypeID");

                entity.Property(e => e.SlimFit).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.SmallFit).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.SuperSlimFit).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.XmlAbbreviation)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.XmlName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ManItemPropertyDtl>(entity =>
            {
                entity.HasKey(e => e.DtlId)
                    .HasName("PK_manItemPropertyDtl_1");

                entity.ToTable("manItemPropertyDtl");

                entity.Property(e => e.DtlId).HasColumnName("DtlID");

                entity.Property(e => e.CalcType).HasComment("0 if Value 1 if percent");

                entity.Property(e => e.HdrId).HasColumnName("HdrID");

                entity.Property(e => e.PropertyId).HasColumnName("PropertyID");

                entity.HasOne(d => d.Hdr)
                    .WithMany(p => p.ManItemPropertyDtls)
                    .HasForeignKey(d => d.HdrId)
                    .HasConstraintName("FK_manItemPropertyDtl_manItemPropertyHdr");
            });

            modelBuilder.Entity<ManItemPropertyDtl1>(entity =>
            {
                entity.HasKey(e => e.DtlId1)
                    .HasName("PK_manItemPropertyDtl");

                entity.ToTable("manItemPropertyDtl1");

                entity.Property(e => e.DtlId1)
                    .ValueGeneratedNever()
                    .HasColumnName("DtlID1");

                entity.Property(e => e.DtlId).HasColumnName("DtlID");

                entity.Property(e => e.FValue).HasColumnName("fValue");

                entity.HasOne(d => d.Dtl)
                    .WithMany(p => p.ManItemPropertyDtl1s)
                    .HasForeignKey(d => d.DtlId)
                    .HasConstraintName("FK_manItemPropertyDtl1_manItemPropertyDtl");
            });

            modelBuilder.Entity<ManItemPropertyHdr>(entity =>
            {
                entity.HasKey(e => e.HdrId)
                    .HasName("PK_manItemProperty");

                entity.ToTable("manItemPropertyHdr");

                entity.Property(e => e.HdrId)
                    .ValueGeneratedNever()
                    .HasColumnName("HdrID");

                entity.Property(e => e.FHdrValue).HasColumnName("fHdrValue");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");
            });

            modelBuilder.Entity<ManItemforProductionDtlCost>(entity =>
            {
                entity.HasKey(e => new { e.ModelId, e.CostId });

                entity.ToTable("manItemforProductionDtlCost");

                entity.Property(e => e.ModelId).HasColumnName("ModelID");

                entity.Property(e => e.CostId).HasColumnName("CostID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FValue).HasColumnName("fValue");

                entity.Property(e => e.FValueActual).HasColumnName("fValueActual");

                entity.HasOne(d => d.Model)
                    .WithMany(p => p.ManItemforProductionDtlCosts)
                    .HasForeignKey(d => d.ModelId)
                    .HasConstraintName("FK_manItemforProductionDtlCost_manItemForProductionHdr");
            });

            modelBuilder.Entity<ManOrderCost>(entity =>
            {
                entity.HasKey(e => new { e.OrderId, e.CostId, e.ModelId });

                entity.ToTable("manOrderCost");

                entity.Property(e => e.OrderId).HasColumnName("OrderID");

                entity.Property(e => e.CostId).HasColumnName("CostID");

                entity.Property(e => e.ModelId).HasColumnName("ModelID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FValue).HasColumnName("fValue");

                entity.Property(e => e.FValueActual)
                    .HasColumnName("fValueActual")
                    .HasComputedColumnSql("([fValue])", false);
            });

            modelBuilder.Entity<ManOrderDtl>(entity =>
            {
                entity.HasKey(e => new { e.HdrId, e.ItemProducedId });

                entity.ToTable("manOrderDtl");

                entity.Property(e => e.HdrId).HasColumnName("HdrID");

                entity.Property(e => e.ItemProducedId).HasColumnName("ItemProducedID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(512)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FQuantityProduced)
                    .HasColumnName("fQuantityProduced")
                    .HasComment("");

                entity.Property(e => e.FQuantityProducedCostActual).HasColumnName("fQuantityProducedCostActual");

                entity.Property(e => e.FQuantityProducedCostStandard).HasColumnName("fQuantityProducedCostStandard");

                entity.Property(e => e.FQuantityProducedCurrent).HasColumnName("fQuantityProducedCurrent");

                entity.Property(e => e.FQuantityProducedPrevious).HasColumnName("fQuantityProducedPrevious");

                entity.Property(e => e.FQuantityProducedRemain)
                    .HasColumnName("fQuantityProducedRemain")
                    .HasComputedColumnSql("([fQuantityProduced]-[fQuantityProducedPrevious])", false);

                entity.Property(e => e.FQuantityRejected).HasColumnName("fQuantityRejected");

                entity.Property(e => e.FQuantityRejectedCostActual).HasColumnName("fQuantityRejectedCostActual");

                entity.Property(e => e.FQuantityRejectedCostStandard).HasColumnName("fQuantityRejectedCostStandard");

                entity.Property(e => e.FQuantityRejectedCurrent).HasColumnName("fQuantityRejectedCurrent");

                entity.Property(e => e.FQuantityRejectedPrevious).HasColumnName("fQuantityRejectedPrevious");

                entity.Property(e => e.FQuantityRejectedRemain)
                    .HasColumnName("fQuantityRejectedRemain")
                    .HasComputedColumnSql("([fQuantityRejected]-[fQuantityRejectedPrevious])", false);

                entity.Property(e => e.FRow).HasColumnName("fRow");

                entity.Property(e => e.LineId).HasColumnName("LineID");

                entity.Property(e => e.StoreIdproduced).HasColumnName("StoreIDProduced");

                entity.Property(e => e.StoreIdrejected).HasColumnName("StoreIDRejected");

                entity.Property(e => e.SubStoreIdproduced).HasColumnName("SubStoreIDProduced");

                entity.Property(e => e.SubStoreIdrejected).HasColumnName("SubStoreIDRejected");

                entity.HasOne(d => d.Hdr)
                    .WithMany(p => p.ManOrderDtls)
                    .HasForeignKey(d => d.HdrId)
                    .HasConstraintName("FK_manOrderDtl_manOrderHdr");
            });

            modelBuilder.Entity<ManOrderDtlBarcode>(entity =>
            {
                entity.HasKey(e => e.Serial)
                    .HasName("PK_manOrderDtlBarccode");

                entity.ToTable("manOrderDtlBarcode");

                entity.Property(e => e.BarCode)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Completed).HasComment("");

                entity.Property(e => e.HdrId).HasColumnName("HdrID");

                entity.Property(e => e.ItemProducedId).HasColumnName("ItemProducedID");

                entity.HasOne(d => d.Hdr)
                    .WithMany(p => p.ManOrderDtlBarcodes)
                    .HasForeignKey(d => d.HdrId)
                    .HasConstraintName("FK_manOrderDtlBarccode_manOrderHdr");
            });

            modelBuilder.Entity<ManOrderHdr>(entity =>
            {
                entity.HasKey(e => e.HdrId);

                entity.ToTable("manOrderHdr");

                entity.Property(e => e.HdrId).HasColumnName("HdrID");

                entity.Property(e => e.AccountId).HasColumnName("AccountID");

                entity.Property(e => e.CustomerId).HasColumnName("CustomerID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(1024)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(1024)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(1024)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.LineId).HasColumnName("LineID");

                entity.Property(e => e.LomarRp).HasColumnName("LomarRP");

                entity.Property(e => e.SalesOrderId).HasColumnName("SalesOrderID");

                entity.Property(e => e.StatusId)
                    .HasColumnName("StatusID")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.StoreOperationId).HasColumnName("StoreOperationID");

                entity.Property(e => e.StoreProductionId).HasColumnName("StoreProductionID");

                entity.Property(e => e.TypeId).HasColumnName("TypeID");

                entity.HasOne(d => d.SalesOrder)
                    .WithMany(p => p.ManOrderHdrs)
                    .HasForeignKey(d => d.SalesOrderId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_manOrderHdr_tblTransOutHDR");
            });

            modelBuilder.Entity<ManOrderHdrReceive>(entity =>
            {
                entity.HasKey(e => e.HdrId);

                entity.ToTable("manOrderHdrReceive");

                entity.Property(e => e.HdrId)
                    .ValueGeneratedNever()
                    .HasColumnName("HdrID");

                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.ReceiveDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.ReceivedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ManOrderStatus>(entity =>
            {
                entity.HasKey(e => e.StatusId);

                entity.ToTable("manOrderStatus");

                entity.Property(e => e.StatusId)
                    .ValueGeneratedNever()
                    .HasColumnName("StatusID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ManOrderType>(entity =>
            {
                entity.HasKey(e => e.TypeId)
                    .HasName("PK_manOrderType");

                entity.ToTable("manOrderTypes");

                entity.Property(e => e.TypeId).HasColumnName("TypeID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FValue).HasColumnName("fValue");
            });

            modelBuilder.Entity<ManProductionHistory>(entity =>
            {
                entity.HasKey(e => e.Serial);

                entity.ToTable("manProductionHistory");

                entity.Property(e => e.BDone).HasColumnName("bDone");

                entity.Property(e => e.BDoneItemProduction).HasColumnName("bDoneItemProduction");

                entity.Property(e => e.Barcode)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FromTime)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.LineId).HasColumnName("LineID");

                entity.Property(e => e.OrderId).HasColumnName("OrderID");

                entity.Property(e => e.StepId).HasColumnName("StepID");

                entity.Property(e => e.ToTime)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<ManRawMaterial>(entity =>
            {
                entity.HasKey(e => new { e.OrderId, e.ItemId, e.UnitId, e.FeatureId, e.FExpDate });

                entity.ToTable("manRawMaterial");

                entity.Property(e => e.OrderId).HasColumnName("OrderID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.FExpDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fExpDate")
                    .HasDefaultValueSql("('12 / 31 / 2500')");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.LineId).HasColumnName("LineID");

                entity.Property(e => e.SalesOrderId).HasColumnName("SalesOrderID");

                entity.Property(e => e.Serial)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("serial");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.StoreOperationId).HasColumnName("StoreOperationID");

                entity.Property(e => e.SubStoreId).HasColumnName("SubStoreID");

                entity.Property(e => e.SubStoreOperationId).HasColumnName("SubStoreOperationID");

                entity.Property(e => e.TransferDocId).HasColumnName("TransferDocID");
            });

            modelBuilder.Entity<ManStatus>(entity =>
            {
                entity.ToTable("manStatus");

                entity.Property(e => e.ManStatusId)
                    .ValueGeneratedNever()
                    .HasColumnName("manStatusID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Fdesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fdesc")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<MeeplSize>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ModelPriceSetting>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");
            });

            modelBuilder.Entity<Nationality>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<NominationType>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<Offer>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.BranchIds)
                    .IsRequired()
                    .HasMaxLength(1000)
                    .HasColumnName("BranchIDs")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DateFrom)
                    .HasColumnType("date")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DateTo)
                    .HasColumnType("date")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(1000)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FabricGroupIds)
                    .IsRequired()
                    .HasColumnName("FabricGroupIDs")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ModelGroupIds)
                    .IsRequired()
                    .HasColumnName("ModelGroupIDs")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.OfferMessage)
                    .IsRequired()
                    .HasMaxLength(1000)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.OfferPhoto)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.OfferReasonId).HasColumnName("OfferReasonID");

                entity.Property(e => e.OfferTypeId).HasColumnName("OfferTypeID");
            });

            modelBuilder.Entity<OfferReason>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<OfferType>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<Penalty>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ProductionCapacity>(entity =>
            {
                entity.ToTable("ProductionCapacity");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ProductionImage>(entity =>
            {
                entity.ToTable("ProductionImage");

                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.Img).HasColumnType("image");
            });

            modelBuilder.Entity<ProductionLine>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ProductionLineOperation>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.OperationId).HasColumnName("OperationID");

                entity.Property(e => e.ProductionLineId).HasColumnName("ProductionLineID");
            });

            modelBuilder.Entity<ProductionMachine>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.AssetId)
                    .HasColumnName("AssetID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ProductionOperation>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Cost).HasColumnType("decimal(19, 4)");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ProductionLineId).HasColumnName("ProductionLineID");

                entity.Property(e => e.YoutubeLink)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.ProductionLine)
                    .WithMany(p => p.ProductionOperations)
                    .HasForeignKey(d => d.ProductionLineId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ProductionOperations_ProductionLines");
            });

            modelBuilder.Entity<ProductionOperationCategory>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ProductionOperationComponent>(entity =>
            {
                entity.HasKey(e => new { e.ProductionOperationId, e.ThobeComponentId });

                entity.Property(e => e.ProductionOperationId).HasColumnName("ProductionOperationID");

                entity.Property(e => e.ThobeComponentId).HasColumnName("ThobeComponentID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ProductionOperationMachine>(entity =>
            {
                entity.HasKey(e => new { e.ProductionOperationId, e.MachineId })
                    .HasName("PK_manStepMachine");

                entity.Property(e => e.ProductionOperationId).HasColumnName("ProductionOperationID");

                entity.Property(e => e.MachineId).HasColumnName("MachineID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.ProductionOperation)
                    .WithMany(p => p.ProductionOperationMachines)
                    .HasForeignKey(d => d.ProductionOperationId)
                    .HasConstraintName("FK_manStepMachines_manSteps");
            });

            modelBuilder.Entity<ProductionOperationWorker>(entity =>
            {
                entity.Property(e => e.Active)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ProductionOperationId).HasColumnName("ProductionOperationID");

                entity.Property(e => e.WorkerId).HasColumnName("WorkerID");

                entity.HasOne(d => d.ProductionOperation)
                    .WithMany(p => p.ProductionOperationWorkers)
                    .HasForeignKey(d => d.ProductionOperationId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ProductionOperationWorkers_ProductionOperations");

                entity.HasOne(d => d.Worker)
                    .WithMany(p => p.ProductionOperationWorkers)
                    .HasForeignKey(d => d.WorkerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ProductionOperationWorkers_tblEmployees");

                entity.HasOne(d => d.WorkerNavigation)
                    .WithMany(p => p.ProductionOperationWorkers)
                    .HasForeignKey(d => d.WorkerId)
                    .HasConstraintName("FK_manStepWorkers_manWorkers");
            });

            modelBuilder.Entity<ProductionOperationsType>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ProductionOrderStatus>(entity =>
            {
                entity.ToTable("ProductionOrderStatus");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.EmployeeId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("EmployeeID")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ProductionSetting>(entity =>
            {
                entity.ToTable("ProductionSetting");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Active)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.BranchId).HasColumnName("BranchID");

                entity.Property(e => e.OperationId).HasColumnName("OperationID");

                entity.Property(e => e.StoreIn).HasColumnName("StoreIN");

                entity.Property(e => e.SubStoreIn).HasColumnName("SubStoreIN");

                entity.HasOne(d => d.Branch)
                    .WithMany(p => p.ProductionSettings)
                    .HasForeignKey(d => d.BranchId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_ProductionSetting_tblBranches");

                entity.HasOne(d => d.Operation)
                    .WithMany(p => p.ProductionSettings)
                    .HasForeignKey(d => d.OperationId)
                    .HasConstraintName("FK_ProductionSetting_ProductionOperationsTypes");

                entity.HasOne(d => d.StoreFinishNavigation)
                    .WithMany(p => p.ProductionSettingStoreFinishNavigations)
                    .HasForeignKey(d => d.StoreFinish)
                    .HasConstraintName("FK_ProductionSetting_tblStores2");

                entity.HasOne(d => d.StoreInNavigation)
                    .WithMany(p => p.ProductionSettingStoreInNavigations)
                    .HasForeignKey(d => d.StoreIn)
                    .HasConstraintName("FK_ProductionSetting_tblStores1");

                entity.HasOne(d => d.StoreOutNavigation)
                    .WithMany(p => p.ProductionSettingStoreOutNavigations)
                    .HasForeignKey(d => d.StoreOut)
                    .HasConstraintName("FK_ProductionSetting_tblStores");

                entity.HasOne(d => d.SubStoreFinishNavigation)
                    .WithMany(p => p.ProductionSettingSubStoreFinishNavigations)
                    .HasForeignKey(d => d.SubStoreFinish)
                    .HasConstraintName("FK_ProductionSetting_tblSubStores2");

                entity.HasOne(d => d.SubStoreInNavigation)
                    .WithMany(p => p.ProductionSettingSubStoreInNavigations)
                    .HasForeignKey(d => d.SubStoreIn)
                    .HasConstraintName("FK_ProductionSetting_tblSubStores1");

                entity.HasOne(d => d.SubStoreOutNavigation)
                    .WithMany(p => p.ProductionSettingSubStoreOutNavigations)
                    .HasForeignKey(d => d.SubStoreOut)
                    .HasConstraintName("FK_ProductionSetting_tblSubStores");
            });

            modelBuilder.Entity<ProductionWorker>(entity =>
            {
                entity.HasKey(e => e.WorkerId)
                    .HasName("PK_manWorkers");

                entity.Property(e => e.WorkerId)
                    .ValueGeneratedNever()
                    .HasColumnName("WorkerID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.MachineId).HasColumnName("MachineID");

                entity.Property(e => e.WorkerCategoryId).HasColumnName("WorkerCategoryID");

                entity.HasOne(d => d.Worker)
                    .WithOne(p => p.ProductionWorker)
                    .HasForeignKey<ProductionWorker>(d => d.WorkerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ProductionWorkers_tblEmployees");
            });

            modelBuilder.Entity<ProductionWorkerCategory>(entity =>
            {
                entity.ToTable("ProductionWorkerCategory");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ProductionWorkersOrder>(entity =>
            {
                entity.ToTable("ProductionWorkersOrder");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ItemProducedId).HasColumnName("ItemProducedID");

                entity.Property(e => e.Notes).HasMaxLength(500);

                entity.Property(e => e.OperationId).HasColumnName("OperationID");

                entity.Property(e => e.OrderId).HasColumnName("OrderID");

                entity.Property(e => e.TransactionDate).HasColumnType("datetime");

                entity.Property(e => e.WorkerId).HasColumnName("WorkerID");
            });

            modelBuilder.Entity<PurchaseOrderDtl>(entity =>
            {
                entity.ToTable("PurchaseOrderDTL");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.OrderId)
                    .HasColumnName("OrderID")
                    .HasComment("");

                entity.Property(e => e.Quantity).HasComment("");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");

                entity.HasOne(d => d.Order)
                    .WithMany(p => p.PurchaseOrderDtls)
                    .HasForeignKey(d => d.OrderId)
                    .HasConstraintName("FK_PurchaseOrderDTL_PurchaseOrderHDR");
            });

            modelBuilder.Entity<PurchaseOrderHdr>(entity =>
            {
                entity.HasKey(e => e.OrderId);

                entity.ToTable("PurchaseOrderHDR");

                entity.Property(e => e.OrderId)
                    .ValueGeneratedNever()
                    .HasColumnName("OrderID")
                    .HasComment("Order ID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OrderDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.OrderDescription)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.PostedDate).HasColumnType("datetime");

                entity.Property(e => e.RequestId).HasColumnName("RequestID");

                entity.Property(e => e.StatusId).HasColumnName("StatusID");

                entity.Property(e => e.SupplierId)
                    .HasColumnName("SupplierID")
                    .HasComment("Supplier ID");
            });

            modelBuilder.Entity<PurchaseOrderInvoice>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("PurchaseOrderInvoice");

                entity.Property(e => e.FItemCode).HasColumnName("fItemCode");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");
            });

            modelBuilder.Entity<PurchasePrice>(entity =>
            {
                entity.HasKey(e => e.Serial);

                entity.ToTable("PurchasePrice");

                entity.Property(e => e.BranchId).HasColumnName("BranchID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");
            });

            modelBuilder.Entity<PurchaseRequestDtl>(entity =>
            {
                entity.ToTable("PurchaseRequestDTL");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.Quantity).HasComment("qunatity requiered in request");

                entity.Property(e => e.RequestId)
                    .HasColumnName("RequestID")
                    .HasComment("id of item of Request");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");
            });

            modelBuilder.Entity<PurchaseRequestHdr>(entity =>
            {
                entity.HasKey(e => e.RequestId);

                entity.ToTable("PurchaseRequestHDR");

                entity.Property(e => e.RequestId)
                    .ValueGeneratedNever()
                    .HasColumnName("RequestID");

                entity.Property(e => e.BranchId).HasColumnName("BranchID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DepartmentId)
                    .HasColumnName("DepartmentID")
                    .HasComment("ID of department that want the Request");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PostedDate).HasColumnType("datetime");

                entity.Property(e => e.RequestDate).HasColumnType("datetime");

                entity.Property(e => e.RequestDescription)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.StatusId).HasColumnName("StatusID");
            });

            modelBuilder.Entity<Quantity>(entity =>
            {
                entity.HasKey(e => e.QuantitieId);

                entity.ToTable("QUANTITIES");

                entity.Property(e => e.QuantitieId).HasColumnName("QUANTITIE_ID");

                entity.Property(e => e.Quantitie).HasColumnName("QUANTITIE");

                entity.Property(e => e.QuantitieDate)
                    .HasColumnType("datetime")
                    .HasColumnName("QUANTITIE_DATE");

                entity.Property(e => e.QuantitieUser)
                    .HasMaxLength(250)
                    .HasColumnName("QUANTITIE_USER");
            });

            modelBuilder.Entity<RealEstateFinishContract>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("RealEstateFinishContract");

                entity.Property(e => e.DocNo)
                    .HasMaxLength(50)
                    .UseCollation("Arabic_CI_AI");

                entity.Property(e => e.FBuildingId).HasColumnName("fBuildingID");

                entity.Property(e => e.FBuyerId).HasColumnName("fBuyerID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FPaid)
                    .HasColumnType("money")
                    .HasColumnName("fPaid");

                entity.Property(e => e.FRemain)
                    .HasColumnType("money")
                    .HasColumnName("fRemain");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FValue)
                    .HasColumnType("money")
                    .HasColumnName("fValue");

                entity.Property(e => e.PaidDate).HasColumnType("datetime");

                entity.Property(e => e.PayType)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<RealEstateSellContract>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("RealEstateSellContract");

                entity.Property(e => e.DocNo)
                    .HasMaxLength(50)
                    .UseCollation("Arabic_CI_AI");

                entity.Property(e => e.FBuildingId).HasColumnName("fBuildingID");

                entity.Property(e => e.FBuyerId).HasColumnName("fBuyerID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FPaid)
                    .HasColumnType("money")
                    .HasColumnName("fPaid");

                entity.Property(e => e.FRemain)
                    .HasColumnType("money")
                    .HasColumnName("fRemain");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FValue)
                    .HasColumnType("money")
                    .HasColumnName("fValue");

                entity.Property(e => e.PaidDate).HasColumnType("datetime");

                entity.Property(e => e.PayType)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<Repairprice>(entity =>
            {
                entity.ToTable("REPAIRPRICE");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Fname)
                    .HasMaxLength(50)
                    .HasColumnName("FNAME");

                entity.Property(e => e.Fvalue).HasColumnName("FVALUE");
            });

            modelBuilder.Entity<ReportEnable>(entity =>
            {
                entity.HasKey(e => e.ReId);

                entity.ToTable("REPORT_ENABLE");

                entity.Property(e => e.ReId).HasColumnName("RE_ID");

                entity.Property(e => e.ReDate)
                    .HasColumnType("datetime")
                    .HasColumnName("RE_DATE");
            });

            modelBuilder.Entity<SidePocketOption>(entity =>
            {
                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue).HasMaxLength(50);
            });

            modelBuilder.Entity<SleeveJabzourOption>(entity =>
            {
                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.SleeveTypeId).HasColumnName("SleeveTypeID");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue).HasMaxLength(50);
            });

            modelBuilder.Entity<SleeveType>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<SmallViewArt>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("SmallViewArt");

                entity.Property(e => e.FilmId).HasColumnName("FilmID");
            });

            modelBuilder.Entity<SmsAuto>(entity =>
            {
                entity.HasKey(e => e.SaId);

                entity.ToTable("SMS_AUTO");

                entity.Property(e => e.SaId).HasColumnName("SA_ID");

                entity.Property(e => e.SaDisc).HasColumnName("SA_DISC");

                entity.Property(e => e.SaMobile)
                    .HasMaxLength(50)
                    .HasColumnName("SA_MOBILE");

                entity.Property(e => e.SaName)
                    .HasMaxLength(50)
                    .HasColumnName("SA_NAME");

                entity.Property(e => e.SaStatus).HasColumnName("SA_STATUS");
            });

            modelBuilder.Entity<SmsDel>(entity =>
            {
                entity.HasKey(e => e.SdelId);

                entity.ToTable("SMS_DEL");

                entity.Property(e => e.SdelId).HasColumnName("SDEL_ID");

                entity.Property(e => e.SdelNumber)
                    .HasMaxLength(255)
                    .HasColumnName("SDEL_NUMBER");
            });

            modelBuilder.Entity<SmsOut>(entity =>
            {
                entity.ToTable("SMS_OUT");

                entity.Property(e => e.SmsOutId).HasColumnName("SMS_OUT_ID");

                entity.Property(e => e.SmsCount).HasColumnName("SMS_COUNT");

                entity.Property(e => e.SmsId)
                    .HasMaxLength(250)
                    .HasColumnName("SMS_ID");

                entity.Property(e => e.SmsOutLang).HasColumnName("SMS_OUT_LANG");

                entity.Property(e => e.SmsOutMsgView).HasColumnName("SMS_OUT_MSG_VIEW");

                entity.Property(e => e.SmsOutMsgtype)
                    .HasMaxLength(250)
                    .HasColumnName("SMS_OUT_MSGTYPE");

                entity.Property(e => e.SmsOutOperator)
                    .HasMaxLength(250)
                    .HasColumnName("SMS_OUT_OPERATOR");

                entity.Property(e => e.SmsOutReceivedtime)
                    .HasColumnType("datetime")
                    .HasColumnName("SMS_OUT_RECEIVEDTIME");

                entity.Property(e => e.SmsOutReceiver)
                    .HasMaxLength(100)
                    .HasColumnName("SMS_OUT_RECEIVER");

                entity.Property(e => e.SmsOutReference)
                    .HasMaxLength(250)
                    .HasColumnName("SMS_OUT_REFERENCE");

                entity.Property(e => e.SmsOutSender)
                    .HasMaxLength(250)
                    .HasColumnName("SMS_OUT_SENDER");

                entity.Property(e => e.SmsOutSenttime)
                    .HasColumnType("datetime")
                    .HasColumnName("SMS_OUT_SENTTIME");

                entity.Property(e => e.SmsOutStatus)
                    .HasMaxLength(250)
                    .HasColumnName("SMS_OUT_STATUS");

                entity.Property(e => e.SmsOutUfId).HasColumnName("SMS_OUT_UF_ID");

                entity.Property(e => e.SmsOutUser)
                    .HasMaxLength(250)
                    .HasColumnName("SMS_OUT_USER");

                entity.Property(e => e.SmsResent)
                    .HasMaxLength(10)
                    .HasColumnName("SMS_RESENT")
                    .IsFixedLength(true);

                entity.Property(e => e.SmsResentcount).HasColumnName("SMS_RESENTCOUNT");

                entity.Property(e => e.SmsStatus).HasColumnName("SMS_STATUS");
            });

            modelBuilder.Entity<Smssetting>(entity =>
            {
                entity.ToTable("SMSSettings");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.HostName).HasMaxLength(50);

                entity.Property(e => e.HttpEncodingArabic).HasMaxLength(50);

                entity.Property(e => e.HttpEncodingEnglish).HasMaxLength(50);

                entity.Property(e => e.HttpPassword).HasMaxLength(50);

                entity.Property(e => e.HttpServerEncodingArabicField).HasMaxLength(50);

                entity.Property(e => e.HttpServerEncodingEnglishField).HasMaxLength(50);

                entity.Property(e => e.HttpServerMsgField).HasMaxLength(50);

                entity.Property(e => e.HttpServerPassField).HasMaxLength(50);

                entity.Property(e => e.HttpServerRecieverField).HasMaxLength(50);

                entity.Property(e => e.HttpServerSenderField).HasMaxLength(50);

                entity.Property(e => e.HttpServerUrl).HasMaxLength(100);

                entity.Property(e => e.HttpServerUserField).HasMaxLength(50);

                entity.Property(e => e.HttpUserName).HasMaxLength(50);

                entity.Property(e => e.Npi).HasColumnName("NPI");

                entity.Property(e => e.Password).HasMaxLength(50);

                entity.Property(e => e.Ssl).HasColumnName("SSL");

                entity.Property(e => e.SystemId)
                    .HasMaxLength(50)
                    .HasColumnName("SystemID");

                entity.Property(e => e.UserName).HasMaxLength(50);
            });

            modelBuilder.Entity<SocialStatus>(entity =>
            {
                entity.ToTable("SocialStatus");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<SpecialOffer>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DiscountPercent).HasColumnType("decimal(19, 4)");

                entity.Property(e => e.EndDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.StartDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<State>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.CountryId).HasColumnName("CountryID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasOne(d => d.Country)
                    .WithMany(p => p.States)
                    .HasForeignKey(d => d.CountryId)
                    .HasConstraintName("FK_States_Countries");
            });

            modelBuilder.Entity<StoreSafty>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("StoreSafty");

                entity.Property(e => e.GroupNamne).HasMaxLength(50);

                entity.Property(e => e.ItemName).HasMaxLength(255);
            });

            modelBuilder.Entity<StoreType>(entity =>
            {
                entity.ToTable("StoreType");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Name).HasMaxLength(50);

                entity.Property(e => e.NameA).HasMaxLength(50);
            });

            modelBuilder.Entity<SuppBalanceQuery>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("SuppBalanceQuery");

                entity.Property(e => e.FExpDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fExpDate");

                entity.Property(e => e.FFeture)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fFeture");

                entity.Property(e => e.FFetureA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fFetureA");

                entity.Property(e => e.FGroup)
                    .HasMaxLength(50)
                    .HasColumnName("fGroup");

                entity.Property(e => e.FGroupA)
                    .HasMaxLength(50)
                    .HasColumnName("fGroupA");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FName)
                    .HasMaxLength(255)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(255)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FStore)
                    .IsRequired()
                    .HasMaxLength(40)
                    .HasColumnName("fStore");

                entity.Property(e => e.FStoreA)
                    .IsRequired()
                    .HasMaxLength(40)
                    .HasColumnName("fStoreA");

                entity.Property(e => e.FSubStore)
                    .IsRequired()
                    .HasMaxLength(40)
                    .HasColumnName("fSubStore");

                entity.Property(e => e.FSubStoreA)
                    .IsRequired()
                    .HasMaxLength(40)
                    .HasColumnName("fSubStoreA");

                entity.Property(e => e.FSupplierId).HasColumnName("fSupplierID");

                entity.Property(e => e.FactoryId).HasColumnName("FactoryID");

                entity.Property(e => e.FactoryName).HasMaxLength(50);

                entity.Property(e => e.FactoryNameA).HasMaxLength(50);
            });

            modelBuilder.Entity<SuppQurey>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("SuppQurey");

                entity.Property(e => e.BatchNo)
                    .IsRequired()
                    .HasMaxLength(12);

                entity.Property(e => e.FExpDate).HasColumnName("fExpDate");

                entity.Property(e => e.FFeture)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fFeture");

                entity.Property(e => e.FFetureA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fFetureA");

                entity.Property(e => e.FGroup)
                    .HasMaxLength(50)
                    .HasColumnName("fGroup");

                entity.Property(e => e.FGroupA)
                    .HasMaxLength(50)
                    .HasColumnName("fGroupA");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FName)
                    .HasMaxLength(255)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(255)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FPrice)
                    .HasColumnType("money")
                    .HasColumnName("fPrice");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FStore)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fStore");

                entity.Property(e => e.FStoreA)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fStoreA");

                entity.Property(e => e.FSubStore)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fSubStore");

                entity.Property(e => e.FSubStoreA)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fSubStoreA");

                entity.Property(e => e.FSupplierId).HasColumnName("fSupplierID");
            });

            modelBuilder.Entity<SuppliementOrder>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("SuppliementOrder");

                entity.Property(e => e.CustId).HasColumnName("CustID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(512);

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");
            });

            modelBuilder.Entity<TaktakOption>(entity =>
            {
                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue).HasMaxLength(50);
            });

            modelBuilder.Entity<TblAccSystem>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblAccSystem");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(80)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(80)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.JournalTypeId).HasColumnName("JournalTypeID");
            });

            modelBuilder.Entity<TblAccTran>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblAccTrans");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.Acc1).HasDefaultValueSql("((-1))");

                entity.Property(e => e.Acc2).HasDefaultValueSql("((-1))");

                entity.Property(e => e.BankAccountFacilityId).HasColumnName("BankAccountFacilityID");

                entity.Property(e => e.Cc).HasColumnName("CC");

                entity.Property(e => e.CostCenterId).HasColumnName("CostCenterID");

                entity.Property(e => e.CostCenterId2).HasColumnName("CostCenterID2");

                entity.Property(e => e.CustId).HasColumnName("CustID");

                entity.Property(e => e.DueDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.EmpId).HasColumnName("EmpID");

                entity.Property(e => e.FAccNo)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("fAccNo")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FBankId).HasColumnName("fBankID");

                entity.Property(e => e.FBillNo)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("fBillNo")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FCurId).HasColumnName("fCurID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FLocalValue)
                    .HasColumnType("money")
                    .HasColumnName("fLocalValue");

                entity.Property(e => e.FNote)
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnName("fNote")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.FValue)
                    .HasColumnType("money")
                    .HasColumnName("fValue");

                entity.Property(e => e.FValueBankAccountFacility).HasColumnName("fValueBankAccountFacility");

                entity.Property(e => e.Gl).HasColumnName("GL");

                entity.Property(e => e.IssueAccountNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.IssueBank)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.JournalId).HasColumnName("JournalID");

                entity.Property(e => e.LomarRp).HasColumnName("LomarRP");

                entity.Property(e => e.MaturityDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Maturity_Date")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Receiver)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SuppId).HasColumnName("SuppID");

                entity.Property(e => e.TxtCcExpense).HasColumnName("txtCC_Expense");
            });

            modelBuilder.Entity<TblAccount>(entity =>
            {
                entity.ToTable("tblAccounts");

                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.AccountActivityId).HasColumnName("AccountActivityID");

                entity.Property(e => e.AccountAnalysisTypeId).HasColumnName("AccountAnalysisTypeID");

                entity.Property(e => e.AccountCloseTypeId)
                    .HasColumnName("AccountCloseTypeID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AccountGroupId).HasColumnName("AccountGroupID");

                entity.Property(e => e.AccountLevel).HasDefaultValueSql("((0))");

                entity.Property(e => e.AccountTypeId)
                    .HasColumnName("AccountTypeID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ArabicName).HasMaxLength(250);

                entity.Property(e => e.CostCenterId).HasColumnName("CostCenterID");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CreditOpenBalance).HasColumnType("decimal(19, 4)");

                entity.Property(e => e.DebitOpenBalance).HasColumnType("decimal(19, 4)");

                entity.Property(e => e.Description).HasMaxLength(500);

                entity.Property(e => e.EnglishName).HasMaxLength(250);

                entity.Property(e => e.ParentId).HasColumnName("ParentID");
            });

            modelBuilder.Entity<TblApType>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblAP_Types");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblBalanceSheet>(entity =>
            {
                entity.ToTable("tblBalanceSheet");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.FAccId).HasColumnName("fAccID");

                entity.Property(e => e.FAccName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fAccName");

                entity.Property(e => e.FCredit)
                    .HasColumnType("money")
                    .HasColumnName("fCredit");

                entity.Property(e => e.FDebit)
                    .HasColumnType("money")
                    .HasColumnName("fDebit");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.FValue)
                    .HasColumnType("money")
                    .HasColumnName("fValue");
            });

            modelBuilder.Entity<TblBank>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblBanks");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.FCompCode)
                    .HasColumnName("fCompCode")
                    .HasDefaultValueSql("(1)");

                entity.Property(e => e.FDeleted).HasColumnName("fDeleted");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(80)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(80)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblBankAccount>(entity =>
            {
                entity.HasKey(e => e.FAccNo);

                entity.ToTable("tblBankAccounts");

                entity.Property(e => e.FAccNo)
                    .HasMaxLength(30)
                    .HasColumnName("fAccNo")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FBankId).HasColumnName("fBankID");

                entity.Property(e => e.FCurBlnc)
                    .HasColumnType("money")
                    .HasColumnName("fCurBlnc");

                entity.Property(e => e.FCurId).HasColumnName("fCurID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FExpoted).HasColumnName("fExpoted");

                entity.Property(e => e.FMaximumLimit).HasColumnName("fMaximumLimit");

                entity.Property(e => e.FOpenBlnc)
                    .HasColumnType("money")
                    .HasColumnName("fOpenBlnc");

                entity.Property(e => e.FOverDraft).HasColumnName("fOverDraft");

                entity.Property(e => e.FOverDraftAccId).HasColumnName("fOverDraftAccID");

                entity.Property(e => e.FTransed).HasColumnName("fTransed");

                entity.Property(e => e.Hr).HasColumnName("hr");

                entity.Property(e => e.Iban)
                    .IsRequired()
                    .HasMaxLength(1024)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.MaxLc).HasColumnName("MaxLC");

                entity.Property(e => e.MaxLg).HasColumnName("MaxLG");

                entity.Property(e => e.SwiftCode)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UserCode).HasDefaultValueSql("('')");

                entity.Property(e => e.Xdate)
                    .HasColumnType("datetime")
                    .HasColumnName("XDate")
                    .HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.FBank)
                    .WithMany(p => p.TblBankAccounts)
                    .HasForeignKey(d => d.FBankId)
                    .HasConstraintName("FK_tblBankAccounts_tblBanks");

                entity.HasOne(d => d.FCur)
                    .WithMany(p => p.TblBankAccounts)
                    .HasForeignKey(d => d.FCurId)
                    .HasConstraintName("FK_tblBankAccounts_tblCurrency");
            });

            modelBuilder.Entity<TblBranch>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblBranches");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.Area).HasColumnName("area");

                entity.Property(e => e.CityId).HasColumnName("CityID");

                entity.Property(e => e.CityName).HasMaxLength(100);

                entity.Property(e => e.CommercialRegisterNo)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CostCenterId).HasColumnName("CostCenterID");

                entity.Property(e => e.CountryName).HasMaxLength(100);

                entity.Property(e => e.CurrencyId).HasColumnName("CurrencyID");

                entity.Property(e => e.Debarment).HasColumnName("debarment");

                entity.Property(e => e.ExportPath)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FAddress)
                    .HasMaxLength(80)
                    .HasColumnName("fAddress");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCompId)
                    .HasColumnName("fCompID")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.FCurBranch).HasColumnName("fCurBranch");

                entity.Property(e => e.FDeleted)
                    .HasColumnName("fDeleted")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FDescription)
                    .HasMaxLength(500)
                    .HasColumnName("fDescription");

                entity.Property(e => e.FMainBranch).HasColumnName("fMainBranch");

                entity.Property(e => e.FName)
                    .HasMaxLength(40)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(40)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate");

                entity.Property(e => e.FReplicated).HasColumnName("fReplicated");

                entity.Property(e => e.FTelephone1)
                    .HasMaxLength(12)
                    .HasColumnName("fTelephone1");

                entity.Property(e => e.FTelephone2)
                    .HasMaxLength(12)
                    .HasColumnName("fTelephone2");

                entity.Property(e => e.FTelephone22)
                    .HasMaxLength(12)
                    .HasColumnName("fTelephone22");

                entity.Property(e => e.FTelephone3)
                    .HasMaxLength(12)
                    .HasColumnName("fTelephone3");

                entity.Property(e => e.FTransed).HasColumnName("fTransed");

                entity.Property(e => e.LogoUrl)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Other1).HasMaxLength(100);

                entity.Property(e => e.Other2).HasMaxLength(100);

                entity.Property(e => e.ShortName).HasMaxLength(100);

                entity.Property(e => e.Sort)
                    .HasColumnName("sort")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Status).HasColumnName("status");

                entity.Property(e => e.TaxNo)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");
            });

            modelBuilder.Entity<TblCash>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblCash");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCompCode)
                    .HasColumnName("fCompCode")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.FCurBlnc).HasColumnName("fCurBlnc");

                entity.Property(e => e.FCurId).HasColumnName("fCurID");

                entity.Property(e => e.FDeleted).HasColumnName("fDeleted");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FMaximumLimit)
                    .HasColumnType("money")
                    .HasColumnName("fMaximumLimit");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FOpenBlnc).HasColumnName("fOpenBlnc");

                entity.Property(e => e.FOverDraft).HasColumnName("fOverDraft");

                entity.Property(e => e.FTransed).HasColumnName("fTransed");

                entity.Property(e => e.UserCode)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Xdate)
                    .HasColumnType("datetime")
                    .HasColumnName("XDate")
                    .HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.FBranch)
                    .WithMany(p => p.TblCashes)
                    .HasForeignKey(d => d.FBranchId)
                    .HasConstraintName("FK_tblCash_tblBranches");

                entity.HasOne(d => d.FCur)
                    .WithMany(p => p.TblCashes)
                    .HasForeignKey(d => d.FCurId)
                    .HasConstraintName("FK_tblCash_tblCurrency");
            });

            modelBuilder.Entity<TblCashTran>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblCashTrans");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.Acc1).HasDefaultValueSql("((-1))");

                entity.Property(e => e.Acc2).HasDefaultValueSql("((-1))");

                entity.Property(e => e.AuditDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Budget).HasComment("توثيق عملية التوزيع على بنود الموازنة");

                entity.Property(e => e.CCode).HasColumnName("c_code");

                entity.Property(e => e.Cc).HasColumnName("CC");

                entity.Property(e => e.CostCenterId).HasColumnName("CostCenterID");

                entity.Property(e => e.CostCenterId2).HasColumnName("CostCenterID2");

                entity.Property(e => e.CustId).HasColumnName("CustID");

                entity.Property(e => e.EmpId).HasColumnName("EmpID");

                entity.Property(e => e.FBillNo)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("fBillNo")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FBillNoReady).HasColumnName("fBillNoReady");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCashId).HasColumnName("fCashID");

                entity.Property(e => e.FCurId).HasColumnName("fCurID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FLocalValue)
                    .HasColumnType("money")
                    .HasColumnName("fLocalValue");

                entity.Property(e => e.FNote)
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnName("fNote")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FRate)
                    .HasColumnName("fRate")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.FValue)
                    .HasColumnType("money")
                    .HasColumnName("fValue");

                entity.Property(e => e.Gl).HasColumnName("GL");

                entity.Property(e => e.JournalId).HasColumnName("JournalID");

                entity.Property(e => e.LomarRp).HasColumnName("LomarRP");

                entity.Property(e => e.Receiver)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SuppId).HasColumnName("SuppID");
            });

            modelBuilder.Entity<TblCashType>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblCashType");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.BankAccountId).HasColumnName("BankAccountID");

                entity.Property(e => e.CommissionAccountId).HasColumnName("CommissionAccountID");

                entity.Property(e => e.CommissionPercent).HasColumnType("decimal(2, 2)");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblCollarOption>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblCollarOptions");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.CollarTypeId).HasColumnName("CollarTypeID");

                entity.Property(e => e.DescOption).HasMaxLength(200);

                entity.Property(e => e.Link)
                    .HasMaxLength(50)
                    .HasColumnName("link");

                entity.Property(e => e.Options).HasMaxLength(50);

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue).HasMaxLength(50);
            });

            modelBuilder.Entity<TblCommonExpCategory>(entity =>
            {
                entity.HasKey(e => e.CategoryId);

                entity.ToTable("tblCommonExpCategory");

                entity.Property(e => e.CategoryId)
                    .ValueGeneratedNever()
                    .HasColumnName("CategoryID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblCommonExpression>(entity =>
            {
                entity.ToTable("tblCommonExpression");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.CategoryId).HasColumnName("CategoryID");

                entity.Property(e => e.ExpressionId).HasColumnName("expressionID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(300)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(300)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblCompany>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("tblCompanies");

                entity.Property(e => e.CardExportNo)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.CardImportNo)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.CommercialRegisterNo)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.FAddress)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fAddress");

                entity.Property(e => e.FAddressA)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fAddressA");

                entity.Property(e => e.FId)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("fID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FTelephoneNo1)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasColumnName("fTelephoneNo1");

                entity.Property(e => e.FTelephoneNo2)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasColumnName("fTelephoneNo2");

                entity.Property(e => e.FTelephoneNo3)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasColumnName("fTelephoneNo3");

                entity.Property(e => e.FacebookPage)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Fax)
                    .IsRequired()
                    .HasMaxLength(10);

                entity.Property(e => e.InstagramPage)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Logo1).HasColumnType("image");

                entity.Property(e => e.Logo2).HasColumnType("image");

                entity.Property(e => e.SnapChatAccount)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.TwitterAccount)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.UniqueNo)
                    .IsRequired()
                    .HasMaxLength(15);

                entity.Property(e => e.WebSite)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.XmlPath)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.YoutubeChannel)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<TblComparison>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblComparison");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FData)
                    .IsRequired()
                    .HasColumnType("ntext")
                    .HasColumnName("fData")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FType)
                    .HasColumnName("fType")
                    .HasComment("0 for fInt - 1 for fDate - 2 for fCombo");
            });

            modelBuilder.Entity<TblContract>(entity =>
            {
                entity.HasKey(e => e.FContrCode);

                entity.ToTable("tblContracts");

                entity.Property(e => e.FContrCode)
                    .ValueGeneratedNever()
                    .HasColumnName("fContrCode");

                entity.Property(e => e.FAmount)
                    .HasColumnType("money")
                    .HasColumnName("fAmount")
                    .HasDefaultValueSql("(0)");

                entity.Property(e => e.FAmountPaid)
                    .HasColumnType("money")
                    .HasColumnName("fAmountPaid")
                    .HasDefaultValueSql("(0)");

                entity.Property(e => e.FAmountType)
                    .HasColumnName("fAmountType")
                    .HasDefaultValueSql("(0)");

                entity.Property(e => e.FBranchId)
                    .HasColumnName("fBranchID")
                    .HasDefaultValueSql("(0)");

                entity.Property(e => e.FContrDesc)
                    .HasMaxLength(60)
                    .HasColumnName("fContrDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FDeleted)
                    .HasColumnName("fDeleted")
                    .HasDefaultValueSql("(0)");

                entity.Property(e => e.FFrom)
                    .HasColumnType("datetime")
                    .HasColumnName("fFrom")
                    .HasDefaultValueSql("(1 / 1 / 2001)");

                entity.Property(e => e.FLocationCode)
                    .HasColumnName("fLocationCode")
                    .HasDefaultValueSql("(0)");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("(1 / 1 / 2001)");

                entity.Property(e => e.FReplicated)
                    .HasColumnName("fReplicated")
                    .HasDefaultValueSql("(0)");

                entity.Property(e => e.FSupplier)
                    .HasColumnName("fSupplier")
                    .HasDefaultValueSql("(0)");

                entity.Property(e => e.FTo)
                    .HasColumnType("datetime")
                    .HasColumnName("fTo")
                    .HasDefaultValueSql("(1 / 1 / 2001)");

                entity.Property(e => e.FType)
                    .HasColumnName("fType")
                    .HasDefaultValueSql("(0)");

                entity.Property(e => e.FWithItems)
                    .HasColumnName("fWithItems")
                    .HasDefaultValueSql("(0)");
            });

            modelBuilder.Entity<TblCost>(entity =>
            {
                entity.HasKey(e => e.Id)
                    .IsClustered(false);

                entity.ToTable("tblCost");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.FActive).HasColumnName("fActive");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCostRate).HasColumnName("fCostRate");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FReplicated).HasColumnName("fReplicated");

                entity.Property(e => e.FUserId).HasColumnName("fUserID");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.TypeId).HasColumnName("TypeID");
            });

            modelBuilder.Entity<TblCostingType>(entity =>
            {
                entity.HasKey(e => e.CostingTypeId);

                entity.ToTable("tblCostingType");

                entity.Property(e => e.CostingTypeId)
                    .ValueGeneratedNever()
                    .HasColumnName("CostingTypeID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblCurrency>(entity =>
            {
                entity.HasKey(e => e.FCurCode)
                    .IsClustered(false);

                entity.ToTable("tblCurrency");

                entity.HasIndex(e => e.FCurCode, "IX_tblCurrency")
                    .IsClustered()
                    .HasFillFactor((byte)80);

                entity.Property(e => e.FCurCode)
                    .ValueGeneratedNever()
                    .HasColumnName("fCurCode");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCurName)
                    .HasMaxLength(40)
                    .HasColumnName("fCurName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FCurNameA)
                    .HasMaxLength(40)
                    .HasColumnName("fCurNameA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FCurRate)
                    .HasColumnType("money")
                    .HasColumnName("fCurRate")
                    .HasDefaultValueSql("(0)");

                entity.Property(e => e.FCurStatus)
                    .HasColumnName("fCurStatus")
                    .HasDefaultValueSql("(0)");

                entity.Property(e => e.FDeleted)
                    .HasColumnName("fDeleted")
                    .HasDefaultValueSql("(0)");

                entity.Property(e => e.FDigit)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDigit")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FDigitA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDigitA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FReplicated)
                    .HasColumnName("fReplicated")
                    .HasDefaultValueSql("(0)");
            });

            modelBuilder.Entity<TblCustomer>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblCustomers");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.AnotherPhone)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.BuildingNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CommPercent).HasColumnName("Comm_Percent");

                entity.Property(e => e.CompanyId).HasColumnName("CompanyID");

                entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");

                entity.Property(e => e.DstLevel1).HasColumnName("dstLevel1");

                entity.Property(e => e.DstLevel2).HasColumnName("dstLevel2");

                entity.Property(e => e.DstLevel3).HasColumnName("dstLevel3");

                entity.Property(e => e.DstLevel4).HasColumnName("dstLevel4");

                entity.Property(e => e.DstLevel5).HasColumnName("dstLevel5");

                entity.Property(e => e.EmployeeId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("EmployeeID")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EmployeeType)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FActivityId).HasColumnName("fActivityID");

                entity.Property(e => e.FAddress)
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnName("fAddress")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FAreaId).HasColumnName("fAreaID");

                entity.Property(e => e.FBagNo).HasColumnName("fBagNo");

                entity.Property(e => e.FBirthDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fBirthDate")
                    .HasDefaultValueSql("(((1)/(1))/(2001))");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCampaign).HasColumnName("fCampaign");

                entity.Property(e => e.FChild).HasColumnName("fChild");

                entity.Property(e => e.FCity)
                    .IsRequired()
                    .HasMaxLength(15)
                    .HasColumnName("fCity")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FCityId).HasColumnName("fCityID");

                entity.Property(e => e.FClassId).HasColumnName("fClassID");

                entity.Property(e => e.FClient)
                    .IsRequired()
                    .HasColumnName("fClient")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FCountryId).HasColumnName("fCountryID");

                entity.Property(e => e.FCreditLimit)
                    .HasColumnType("money")
                    .HasColumnName("fCreditLimit")
                    .HasDefaultValueSql("((50000))");

                entity.Property(e => e.FCustCredit).HasColumnName("fCustCredit");

                entity.Property(e => e.FDeleted).HasColumnName("fDeleted");

                entity.Property(e => e.FDisc).HasColumnName("fDisc");

                entity.Property(e => e.FDisributed).HasColumnName("fDisributed");

                entity.Property(e => e.FDistId).HasColumnName("fDistID");

                entity.Property(e => e.FEmailAdd)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fEmailAdd")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FEmpCode).HasColumnName("fEmpCode");

                entity.Property(e => e.FFax)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fFax")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FGroupId).HasColumnName("fGroupID");

                entity.Property(e => e.FIdmaster).HasColumnName("fIDmaster");

                entity.Property(e => e.FInvTransed).HasColumnName("fInvTransed");

                entity.Property(e => e.FKind).HasColumnName("fKind");

                entity.Property(e => e.FMemberNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fMemberNo")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FMobile)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fMobile")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(75)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(75)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FNational)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNational")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNextDateD)
                    .HasColumnType("datetime")
                    .HasColumnName("fNextDateD")
                    .HasDefaultValueSql("(((1)/(1))/(1900))");

                entity.Property(e => e.FNotes)
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnName("fNotes")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FOpenBalanceType).HasColumnName("fOpenBalanceType");

                entity.Property(e => e.FPriceType).HasColumnName("fPriceType");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FReplicated).HasColumnName("fReplicated");

                entity.Property(e => e.FStartBalance)
                    .HasColumnType("money")
                    .HasColumnName("fStartBalance");

                entity.Property(e => e.FStartDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fStartDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FTel2)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fTel2")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FTelephone)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fTelephone")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FTypeId).HasColumnName("fTypeID");

                entity.Property(e => e.FZipCode)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasColumnName("fZipCode")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FlatNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FloorNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FrtCompanyId).HasColumnName("frtCompanyID");

                entity.Property(e => e.HoldingId).HasColumnName("HoldingID");

                entity.Property(e => e.JacketSize)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Lat).HasComment("Latitude خط العرض");

                entity.Property(e => e.Lon).HasComment("Longitude خط الطول");

                entity.Property(e => e.MainCustomerId).HasColumnName("MainCustomerID");

                entity.Property(e => e.MaxLc).HasColumnName("MaxLC");

                entity.Property(e => e.MaxLg).HasColumnName("MaxLG");

                entity.Property(e => e.OldSystemNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.PantSize)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ShipAgent)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ShirtSize)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Smsalert).HasColumnName("SMSAlert");

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.UserCode)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasDefaultValueSql("('10104010001')");

                entity.Property(e => e.UserName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.WebSite)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblDeliveryType>(entity =>
            {
                entity.HasKey(e => e.DeliveryTypeId)
                    .HasName("PK_tblShipmentType");

                entity.ToTable("tblDeliveryType");

                entity.Property(e => e.DeliveryTypeId)
                    .ValueGeneratedNever()
                    .HasColumnName("DeliveryTypeID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblEmployee>(entity =>
            {
                entity.HasKey(e => e.FId)
                    .IsClustered(false);

                entity.ToTable("tblEmployees");

                entity.HasIndex(e => e.FId, "IX_tblEmployees")
                    .IsClustered()
                    .HasFillFactor((byte)80);

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.AllowTime).HasDefaultValueSql("((0))");

                entity.Property(e => e.BasicInsuranceEmpVal).HasDefaultValueSql("((0))");

                entity.Property(e => e.BloodType)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.BoundId)
                    .HasColumnName("BoundID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CanInsurance).HasDefaultValueSql("((1))");

                entity.Property(e => e.CanTax).HasDefaultValueSql("((1))");

                entity.Property(e => e.CardNo)
                    .HasMaxLength(50)
                    .HasColumnName("CardNO")
                    .HasDefaultValueSql("((-1))");

                entity.Property(e => e.ChangeInsuranceEmpVal).HasDefaultValueSql("((0))");

                entity.Property(e => e.ChildCount).HasDefaultValueSql("((0))");

                entity.Property(e => e.CityOfficeFileNo).HasDefaultValueSql("((0))");

                entity.Property(e => e.Commition).HasDefaultValueSql("((0))");

                entity.Property(e => e.CommitionVal).HasDefaultValueSql("((0))");

                entity.Property(e => e.ContractEnd)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.ContractPeriod).HasDefaultValueSql("((0))");

                entity.Property(e => e.DepartmentId)
                    .HasColumnName("DepartmentID")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.DirectManager).HasDefaultValueSql("((0))");

                entity.Property(e => e.Experience)
                    .HasMaxLength(150)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FAcountNo)
                    .HasMaxLength(1024)
                    .HasColumnName("fAcountNo")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FAddress)
                    .HasMaxLength(80)
                    .HasColumnName("fAddress")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FAddress2)
                    .HasMaxLength(80)
                    .HasColumnName("fAddress2")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FBank)
                    .HasMaxLength(250)
                    .HasColumnName("fBank")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FBirth)
                    .HasColumnType("datetime")
                    .HasColumnName("fBirth");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCustomerService)
                    .HasColumnName("fCustomerService")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FDeleted)
                    .HasColumnName("fDeleted")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FDescription)
                    .HasMaxLength(120)
                    .HasColumnName("fDescription")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FDisc)
                    .HasColumnType("money")
                    .HasColumnName("fDisc")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FEmail)
                    .HasMaxLength(50)
                    .HasColumnName("fEmail")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FEmpType)
                    .HasColumnName("fEmpType")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FGender)
                    .HasColumnName("fGender")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FGross)
                    .HasColumnType("money")
                    .HasColumnName("fGross")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FHiring)
                    .HasColumnType("datetime")
                    .HasColumnName("fHiring");

                entity.Property(e => e.FIdno)
                    .HasMaxLength(25)
                    .HasColumnName("fIDNo");

                entity.Property(e => e.FJob)
                    .HasMaxLength(50)
                    .HasColumnName("fJob")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FJobEn)
                    .HasMaxLength(50)
                    .HasColumnName("fJobEn")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .HasMaxLength(250)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(250)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNet)
                    .HasColumnType("money")
                    .HasColumnName("fNet")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FPathId)
                    .HasColumnName("fPathID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FPaymentType)
                    .HasColumnName("fPaymentType")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.FPlayer)
                    .HasColumnName("fPlayer")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FReplicated)
                    .HasColumnName("fReplicated")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FShiftId)
                    .HasColumnName("fShiftID")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.FSrvcPro)
                    .HasColumnName("fSrvcPro")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.FStatus)
                    .HasColumnName("fStatus")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FTax)
                    .HasColumnType("money")
                    .HasColumnName("fTax")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FTelephone)
                    .HasMaxLength(20)
                    .HasColumnName("fTelephone")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FTelephone2)
                    .HasMaxLength(20)
                    .HasColumnName("fTelephone2")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FTelephone3)
                    .HasMaxLength(20)
                    .HasColumnName("fTelephone3")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Graduation)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.HiringRenew)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.HourCost).HasDefaultValueSql("((0))");

                entity.Property(e => e.IdIssuer)
                    .HasMaxLength(50)
                    .HasColumnName("ID_Issuer")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Idend)
                    .HasColumnType("datetime")
                    .HasColumnName("IDEnd")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Idrelease)
                    .HasColumnType("datetime")
                    .HasColumnName("IDRelease")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.InsuranceNo)
                    .HasMaxLength(12)
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.InsuranceOffice).HasDefaultValueSql("((0))");

                entity.Property(e => e.InsuranceSalary)
                    .HasColumnType("money")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.InsuranceShareVal)
                    .HasDefaultValueSql("((0))")
                    .HasComment("Value of Insurance payed Share for Emp");

                entity.Property(e => e.IqamaDate1)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IqamaDate2)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IqamaId)
                    .HasMaxLength(50)
                    .HasColumnName("IqamaID")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.IsuranceDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.JobId)
                    .HasColumnName("JobID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.JobType).HasDefaultValueSql("((0))");

                entity.Property(e => e.LifeInsurance).HasDefaultValueSql("((0))");

                entity.Property(e => e.MachineId)
                    .HasMaxLength(50)
                    .HasColumnName("MachineID")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.MartialStatusId)
                    .HasColumnName("MartialStatusID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.MedicalExpireDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.MedicalInsCompanion).HasDefaultValueSql("((0))");

                entity.Property(e => e.MedicalInsType).HasDefaultValueSql("((0))");

                entity.Property(e => e.MilitryDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.NationalityId)
                    .HasColumnName("NationalityID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.NominationTypeId)
                    .HasColumnName("NominationTypeID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OfficeFileNo).HasDefaultValueSql("('')");

                entity.Property(e => e.PassportDate1)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.PassportDate2)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.PassportId)
                    .HasMaxLength(50)
                    .HasColumnName("PassportID")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.PassportIssue)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.PreventInsReason)
                    .HasMaxLength(155)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qualification)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ReligionId)
                    .HasColumnName("ReligionID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.SIqamaDate1)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("sIqamaDate1")
                    .HasComputedColumnSql("(CONVERT([char](10),[IqamaDate1],(131)))", false)
                    .IsFixedLength(true);

                entity.Property(e => e.SIqamaDate2)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("sIqamaDate2")
                    .HasComputedColumnSql("(CONVERT([char](10),[IqamaDate2],(131)))", false)
                    .IsFixedLength(true);

                entity.Property(e => e.SalayType).HasDefaultValueSql("((0))");

                entity.Property(e => e.SectionId)
                    .HasColumnName("SectionID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.SocialStatusId)
                    .HasColumnName("SocialStatusID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.SpecialNeeds).HasDefaultValueSql("((0))");

                entity.Property(e => e.SubEmpId)
                    .HasColumnName("SubEmpID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TestPeriod).HasDefaultValueSql("((0))");

                entity.Property(e => e.UniFormSize)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UniformColor)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UniformType)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.VacationPeriod).HasDefaultValueSql("((0))");

                entity.Property(e => e.WeekendId)
                    .HasColumnName("WeekendID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.WorkHour).HasDefaultValueSql("((0))");

                entity.Property(e => e.WorkPrftNo).HasDefaultValueSql("((0))");
            });

            modelBuilder.Entity<TblEmployeesHist>(entity =>
            {
                entity.HasKey(e => e.FId)
                    .IsClustered(false);

                entity.ToTable("tblEmployeesHist");

                entity.HasIndex(e => e.FId, "IX_tblEmployeesHist")
                    .IsClustered()
                    .HasFillFactor((byte)80);

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.BloodType)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.BoundId).HasColumnName("BoundID");

                entity.Property(e => e.CanInsurance)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.CanTax)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.CardNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("CardNO")
                    .HasDefaultValueSql("((-1))");

                entity.Property(e => e.ContractEnd)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DepartmentId)
                    .HasColumnName("DepartmentID")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.Experience)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FAcountNo)
                    .HasMaxLength(20)
                    .HasColumnName("fAcountNo")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FAddress)
                    .HasMaxLength(80)
                    .HasColumnName("fAddress")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FAddress2)
                    .IsRequired()
                    .HasMaxLength(80)
                    .HasColumnName("fAddress2")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FBank)
                    .HasMaxLength(15)
                    .HasColumnName("fBank")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FBirth)
                    .HasColumnType("datetime")
                    .HasColumnName("fBirth");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCustomerService).HasColumnName("fCustomerService");

                entity.Property(e => e.FDeleted)
                    .HasColumnName("fDeleted")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FDescription)
                    .HasMaxLength(120)
                    .HasColumnName("fDescription")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FDisc)
                    .HasColumnType("money")
                    .HasColumnName("fDisc")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FEmail)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fEmail")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FEmpType).HasColumnName("fEmpType");

                entity.Property(e => e.FGender)
                    .HasColumnName("fGender")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FGross)
                    .HasColumnType("money")
                    .HasColumnName("fGross")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FHiring)
                    .HasColumnType("datetime")
                    .HasColumnName("fHiring");

                entity.Property(e => e.FIdhist).HasColumnName("fIDHist");

                entity.Property(e => e.FIdno)
                    .HasMaxLength(25)
                    .HasColumnName("fIDNo");

                entity.Property(e => e.FJob)
                    .HasMaxLength(50)
                    .HasColumnName("fJob")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNet)
                    .HasColumnType("money")
                    .HasColumnName("fNet")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FPathId).HasColumnName("fPathID");

                entity.Property(e => e.FPaymentType)
                    .HasColumnName("fPaymentType")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.FPlayer).HasColumnName("fPlayer");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FReplicated)
                    .HasColumnName("fReplicated")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FShiftId)
                    .HasColumnName("fShiftID")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.FSrvcPro)
                    .IsRequired()
                    .HasColumnName("fSrvcPro")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.FStatus).HasColumnName("fStatus");

                entity.Property(e => e.FTax)
                    .HasColumnType("money")
                    .HasColumnName("fTax")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FTelephone)
                    .HasMaxLength(20)
                    .HasColumnName("fTelephone")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FTelephone2)
                    .HasMaxLength(20)
                    .HasColumnName("fTelephone2")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FTelephone3)
                    .HasMaxLength(20)
                    .HasColumnName("fTelephone3")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Graduation)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IdIssuer)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("ID_Issuer")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.InsuranceNo)
                    .IsRequired()
                    .HasMaxLength(12)
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.InsuranceSalary).HasColumnType("money");

                entity.Property(e => e.IqamaDate1)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IqamaDate2)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IqamaId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("IqamaID")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.IsuranceDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.JobId).HasColumnName("JobID");

                entity.Property(e => e.MachineId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("MachineID")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.MartialStatusId).HasColumnName("MartialStatusID");

                entity.Property(e => e.MilitryDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.NationalityId).HasColumnName("NationalityID");

                entity.Property(e => e.NominationTypeId).HasColumnName("NominationTypeID");

                entity.Property(e => e.PassportDate1)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.PassportDate2)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.PassportId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("PassportID")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.PassportIssue)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.PreventInsReason)
                    .IsRequired()
                    .HasMaxLength(155)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Qualification)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ReligionId).HasColumnName("ReligionID");

                entity.Property(e => e.SIqamaDate1)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("sIqamaDate1")
                    .HasDefaultValueSql("('')")
                    .IsFixedLength(true);

                entity.Property(e => e.SIqamaDate2)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("sIqamaDate2")
                    .HasDefaultValueSql("('')")
                    .IsFixedLength(true);

                entity.Property(e => e.SectionId).HasColumnName("SectionID");

                entity.Property(e => e.SubEmpId).HasColumnName("SubEmpID");

                entity.Property(e => e.TransTime)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.TransType)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasDefaultValueSql("('')")
                    .HasComment("Old New for update Delete for delete");

                entity.Property(e => e.UniFormSize)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UniformColor)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UniformType)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.WeekendId).HasColumnName("WeekendID");
            });

            modelBuilder.Entity<TblEvalItem>(entity =>
            {
                entity.HasKey(e => e.EvalItemId);

                entity.ToTable("tblEvalItem");

                entity.Property(e => e.EvalItemId)
                    .ValueGeneratedNever()
                    .HasColumnName("EvalItemID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNamea)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNamea")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblExtraPrice>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblExtraPrice");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FActive)
                    .HasColumnName("fActive")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FPprice1)
                    .HasColumnType("money")
                    .HasColumnName("fPPrice1");

                entity.Property(e => e.FPprice2)
                    .HasColumnType("money")
                    .HasColumnName("fPPrice2");

                entity.Property(e => e.FPprice3)
                    .HasColumnType("money")
                    .HasColumnName("fPPrice3");

                entity.Property(e => e.FPprice4)
                    .HasColumnType("money")
                    .HasColumnName("fPPrice4");

                entity.Property(e => e.FPrice1)
                    .HasColumnType("money")
                    .HasColumnName("fPrice1")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FPrice2)
                    .HasColumnType("money")
                    .HasColumnName("fPrice2")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FPrice3)
                    .HasColumnType("money")
                    .HasColumnName("fPrice3")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FPrice4)
                    .HasColumnType("money")
                    .HasColumnName("fPrice4")
                    .HasDefaultValueSql("((0))");

                entity.HasOne(d => d.FItem)
                    .WithMany(p => p.TblExtraPrices)
                    .HasForeignKey(d => d.FItemId)
                    .HasConstraintName("FK_tblExtraPrice_tblItems");
            });

            modelBuilder.Entity<TblFrieght>(entity =>
            {
                entity.HasKey(e => e.FId)
                    .HasName("pk_fID");

                entity.ToTable("tblFrieght");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FName)
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("(' ')");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FReplicated)
                    .HasColumnName("fReplicated")
                    .HasDefaultValueSql("((0))");
            });

            modelBuilder.Entity<TblFunction>(entity =>
            {
                entity.HasKey(e => e.FFunctionId);

                entity.ToTable("tblFunction");

                entity.Property(e => e.FFunctionId)
                    .ValueGeneratedNever()
                    .HasColumnName("fFunctionID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblGender>(entity =>
            {
                entity.HasKey(e => e.FId)
                    .HasName("pk_tblGender");

                entity.ToTable("tblGender");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasColumnName("fNameA");
            });

            modelBuilder.Entity<TblGroup>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblGroups");

                entity.HasIndex(e => e.FId, "IX_tblGroups")
                    .IsUnique()
                    .HasFillFactor((byte)80);

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.AccFromParent)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.AccId).HasColumnName("AccID");

                entity.Property(e => e.Childs)
                    .IsRequired()
                    .HasColumnType("ntext")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FBranchId)
                    .HasColumnName("fBranchID")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.FDeleted)
                    .HasColumnName("fDeleted")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FDescription)
                    .HasMaxLength(150)
                    .HasColumnName("fDescription")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FHaveItems)
                    .HasColumnName("fHaveItems")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FHaveSub)
                    .HasColumnName("fHaveSub")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FLevel).HasColumnName("fLevel");

                entity.Property(e => e.FName)
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FParent)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fParent")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FParentA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fParentA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FParentGroup)
                    .HasColumnName("fParentGroup")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FReplicated)
                    .HasColumnName("fReplicated")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.UserCode)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblGroupLevel>(entity =>
            {
                entity.HasKey(e => e.LevelId);

                entity.ToTable("tblGroupLevels");

                entity.Property(e => e.LevelId)
                    .ValueGeneratedNever()
                    .HasColumnName("LevelID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblGroupSm>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblGroupSMS");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FFileName)
                    .HasMaxLength(50)
                    .HasColumnName("fFileName");

                entity.Property(e => e.FName)
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FNumber)
                    .HasMaxLength(50)
                    .HasColumnName("fNumber");

                entity.Property(e => e.FStatus).HasColumnName("fStatus");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");
            });

            modelBuilder.Entity<TblHashwaOption>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblHashwaOptions");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.DescOption).HasMaxLength(200);

                entity.Property(e => e.Link)
                    .HasMaxLength(50)
                    .HasColumnName("link");

                entity.Property(e => e.Options).HasMaxLength(50);

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue).HasMaxLength(50);
            });

            modelBuilder.Entity<TblInventoryDtl>(entity =>
            {
                entity.HasKey(e => new { e.InvId, e.ItemId });

                entity.ToTable("tblInventoryDtl");

                entity.Property(e => e.InvId).HasColumnName("InvID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");

                entity.HasOne(d => d.Inv)
                    .WithMany(p => p.TblInventoryDtls)
                    .HasForeignKey(d => d.InvId)
                    .HasConstraintName("FK_tblInventoryDtl_tblInventoryHdr");

                entity.HasOne(d => d.Item)
                    .WithMany(p => p.TblInventoryDtls)
                    .HasForeignKey(d => d.ItemId)
                    .HasConstraintName("FK_tblInventoryDtl_tblItems");
            });

            modelBuilder.Entity<TblInventoryHdr>(entity =>
            {
                entity.HasKey(e => e.InvId)
                    .IsClustered(false);

                entity.ToTable("tblInventoryHdr");

                entity.HasIndex(e => e.InvId, "IX_tblInventoryMaster")
                    .IsClustered()
                    .HasFillFactor((byte)80);

                entity.Property(e => e.InvId)
                    .ValueGeneratedNever()
                    .HasColumnName("InvID");

                entity.Property(e => e.BranchId).HasColumnName("BranchID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.JournalId).HasColumnName("JournalID");

                entity.Property(e => e.PostedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.SubStoreId).HasColumnName("SubStoreID");

                entity.Property(e => e.TransDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<TblInvoice>(entity =>
            {
                entity.HasKey(e => e.FInvId)
                    .IsClustered(false);

                entity.ToTable("tblInvoice");

                entity.HasIndex(e => new { e.FInvId, e.FInvDate }, "IX_tblInvoice")
                    .IsClustered()
                    .HasFillFactor((byte)80);

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.AddedTaxPercent).HasColumnType("money");

                entity.Property(e => e.AddedTaxValue).HasColumnType("money");

                entity.Property(e => e.CostCenterId).HasColumnName("CostCenterID");

                entity.Property(e => e.CostCenterId2).HasColumnName("CostCenterID2");

                entity.Property(e => e.FBranchId)
                    .HasColumnName("fBranchID")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.FCommercePerc).HasColumnName("fCommercePerc");

                entity.Property(e => e.FCommerceTax)
                    .HasColumnType("money")
                    .HasColumnName("fCommerceTax");

                entity.Property(e => e.FCurrency).HasColumnName("fCurrency");

                entity.Property(e => e.FDeleted)
                    .HasColumnName("fDeleted")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FDiscPerc).HasColumnName("fDiscPerc");

                entity.Property(e => e.FDiscVal)
                    .HasColumnType("money")
                    .HasColumnName("fDiscVal");

                entity.Property(e => e.FDocNo)
                    .HasColumnName("fDocNo")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FDueDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDueDate")
                    .HasDefaultValueSql("(((1)/(1))/(2001))");

                entity.Property(e => e.FExtra).HasColumnName("fExtra");

                entity.Property(e => e.FGroup)
                    .HasColumnName("fGroup")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FHdr)
                    .HasMaxLength(20)
                    .HasColumnName("fHdr")
                    .HasDefaultValueSql("(N' ')");

                entity.Property(e => e.FInvClosed)
                    .HasColumnName("fInvClosed")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FInvDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fInvDate")
                    .HasDefaultValueSql("(((1)/(1))/(2001))");

                entity.Property(e => e.FInvDesc)
                    .HasMaxLength(150)
                    .HasColumnName("fInvDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FInvNumber)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fInvNumber")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FInvPaid)
                    .HasColumnType("money")
                    .HasColumnName("fInvPaid")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FInvPaidLocal).HasColumnName("fInvPaidLocal");

                entity.Property(e => e.FInvRemain)
                    .HasColumnType("money")
                    .HasColumnName("fInvRemain")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FInvRemainLocal)
                    .HasColumnName("fInvRemainLocal")
                    .HasComputedColumnSql("([Rate]*(([fInvValue]-[fDiscVal])+[fTaxVal])-[fInvPaidLocal])", false);

                entity.Property(e => e.FInvSupplier)
                    .HasColumnName("fInvSupplier")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FInvTotal)
                    .HasColumnType("money")
                    .HasColumnName("fInvTotal");

                entity.Property(e => e.FInvType)
                    .HasColumnName("fInvType")
                    .HasDefaultValueSql("((3))");

                entity.Property(e => e.FInvValue)
                    .HasColumnType("money")
                    .HasColumnName("fInvValue");

                entity.Property(e => e.FLocalValue)
                    .HasColumnType("money")
                    .HasColumnName("fLocalValue")
                    .HasComputedColumnSql("([Rate]*((([fInvTotal]-[fDiscVal])+[fTaxVal])-[fCommerceTax]))", false);

                entity.Property(e => e.FNet)
                    .HasColumnType("money")
                    .HasColumnName("fNet");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FPurCode)
                    .HasMaxLength(15)
                    .HasColumnName("fPurCode")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FReplicated)
                    .HasColumnName("fReplicated")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FTaxPerc).HasColumnName("fTaxPerc");

                entity.Property(e => e.FTaxVal)
                    .HasColumnType("money")
                    .HasColumnName("fTaxVal");

                entity.Property(e => e.FTransport).HasColumnName("fTransport");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.FUserId).HasColumnName("fUserID");

                entity.Property(e => e.Lcno).HasColumnName("LCNo");

                entity.Property(e => e.LomarRp).HasColumnName("LomarRP");

                entity.Property(e => e.PurchOrderId).HasColumnName("PurchOrderID");

                entity.Property(e => e.Rate).HasColumnType("money");

                entity.Property(e => e.ReceivePurchOrderId).HasColumnName("ReceivePurchOrderID");
            });

            modelBuilder.Entity<TblInvoiceDeliveryType>(entity =>
            {
                entity.HasKey(e => e.Fid);

                entity.ToTable("tblInvoiceDeliveryType");

                entity.Property(e => e.Fid).HasColumnName("fid");

                entity.Property(e => e.Fname)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fname")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FnameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fnameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblInvoiceDtl>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblInvoiceDTL");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FDisc).HasColumnName("fDisc");

                entity.Property(e => e.FExpDate)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fExpDate")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FItemCode).HasColumnName("fItemCode");

                entity.Property(e => e.FItemName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fItemName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FLastQuant)
                    .HasColumnName("fLastQuant")
                    .HasComputedColumnSql("([fQuantity]*[fRate])", false);

                entity.Property(e => e.FNet)
                    .HasColumnType("money")
                    .HasColumnName("fNet");

                entity.Property(e => e.FPrice)
                    .HasColumnType("money")
                    .HasColumnName("fPrice");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.FRest).HasColumnName("fRest");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FUserId).HasColumnName("fUserID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.PurchaseRequestId).HasColumnName("PurchaseRequestID");

                entity.HasOne(d => d.FInv)
                    .WithMany(p => p.TblInvoiceDtls)
                    .HasForeignKey(d => d.FInvId)
                    .HasConstraintName("FK_tblInvoiceDTL_tblInvoice");

                entity.HasOne(d => d.FItemCodeNavigation)
                    .WithMany(p => p.TblInvoiceDtls)
                    .HasForeignKey(d => d.FItemCode)
                    .HasConstraintName("FK_tblInvoiceDTL_tblItems");

                entity.HasOne(d => d.Feature)
                    .WithMany(p => p.TblInvoiceDtls)
                    .HasForeignKey(d => d.FeatureId)
                    .HasConstraintName("FK_tblInvoiceDTL_ImFeature");
            });

            modelBuilder.Entity<TblItem>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblItems");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.ActiveComponentId).HasColumnName("ActiveComponentID");

                entity.Property(e => e.BarCodeDesc)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CatalogNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CommissionVal).HasDefaultValueSql("((0))");

                entity.Property(e => e.FActive)
                    .HasColumnName("fActive")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.FBarCode)
                    .HasMaxLength(15)
                    .HasColumnName("fBarCode")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCanDiscounted)
                    .HasColumnName("fCanDiscounted")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.FConditionPhotoPath)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fConditionPhotoPath")
                    .HasDefaultValueSql("('')")
                    .HasComment("مسار صورة شرط الواردات");

                entity.Property(e => e.FConditionPhotoPath2)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fConditionPhotoPath2")
                    .HasDefaultValueSql("('')")
                    .HasComment("مسار صورة شرط الواردات");

                entity.Property(e => e.FConditionPhotoPath3)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fConditionPhotoPath3")
                    .HasDefaultValueSql("('')")
                    .HasComment("مسار صورة شرط الواردات");

                entity.Property(e => e.FCustody)
                    .HasColumnName("fCustody")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FCustomerId).HasColumnName("fCustomerID");

                entity.Property(e => e.FDeleted)
                    .HasColumnName("fDeleted")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FDescription)
                    .HasMaxLength(1024)
                    .HasColumnName("fDescription")
                    .HasDefaultValueSql("(N'No Description')");

                entity.Property(e => e.FDescription2)
                    .HasMaxLength(250)
                    .HasColumnName("fDescription2")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FDiscMoney)
                    .HasColumnName("fDiscMoney")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FDiscPercent)
                    .HasColumnName("fDiscPercent")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FDiscTakeItem)
                    .HasColumnName("fDiscTakeItem")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FDiscTakeMony)
                    .HasColumnName("fDiscTakeMony")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FDiscount)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("fDiscount")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FEmpId).HasColumnName("fEmpID");

                entity.Property(e => e.FExrtaCost)
                    .HasColumnType("money")
                    .HasColumnName("fExrtaCost")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FGroupId).HasColumnName("fGroupID");

                entity.Property(e => e.FGrouped)
                    .HasColumnName("fGrouped")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FHasExpireDate)
                    .HasColumnName("fHasExpireDate")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FHighPoint)
                    .HasColumnName("fHighPoint")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FId2)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasColumnName("fID2")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FIdSupplier)
                    .HasMaxLength(50)
                    .HasColumnName("fIdSupplier")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FImportConditions)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fImportConditions")
                    .HasDefaultValueSql("('')")
                    .HasComment("شروط الواردات");

                entity.Property(e => e.FImportConditions2)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fImportConditions2")
                    .HasDefaultValueSql("('')")
                    .HasComment("شروط الواردات");

                entity.Property(e => e.FImportConditions3)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fImportConditions3")
                    .HasDefaultValueSql("('')")
                    .HasComment("شروط الواردات");

                entity.Property(e => e.FItmAlt1)
                    .HasColumnName("fItmAlt1")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FItmAlt2)
                    .HasColumnName("fItmAlt2")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FItmAlt3)
                    .HasColumnName("fItmAlt3")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FLocation).HasColumnName("fLocation");

                entity.Property(e => e.FMaxSales).HasColumnName("fMaxSales");

                entity.Property(e => e.FMinExpDays)
                    .HasColumnName("fMinExpDays")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FName)
                    .HasMaxLength(255)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(255)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FNature)
                    .HasColumnName("fNature")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FNeedCare).HasColumnName("fNeedCare");

                entity.Property(e => e.FNonCountable)
                    .HasColumnName("fNonCountable")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FOpenningBalance)
                    .HasColumnName("fOpenningBalance")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FPackagePrice)
                    .HasColumnType("money")
                    .HasColumnName("fPackagePrice");

                entity.Property(e => e.FQuant).HasColumnName("fQuant");

                entity.Property(e => e.FReOrderPoint)
                    .HasColumnName("fReOrderPoint")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FReplicated)
                    .HasColumnName("fReplicated")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FSaftyPoint)
                    .HasColumnName("fSaftyPoint")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FService)
                    .HasColumnName("fService")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FSpecialCareId).HasColumnName("fSpecialCareID");

                entity.Property(e => e.FSupplierId)
                    .HasColumnName("fSupplierID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FTax)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("fTax")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FTransAction)
                    .HasColumnName("fTransAction")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FTransed).HasColumnName("fTransed");

                entity.Property(e => e.FUnitPrice)
                    .HasColumnType("money")
                    .HasColumnName("fUnitPrice");

                entity.Property(e => e.FUnitPriceL)
                    .HasColumnType("money")
                    .HasColumnName("fUnitPriceL");

                entity.Property(e => e.FUnitPriceM)
                    .HasColumnType("money")
                    .HasColumnName("fUnitPriceM");

                entity.Property(e => e.FUnitPriceXs)
                    .HasColumnType("money")
                    .HasColumnName("fUnitPriceXS");

                entity.Property(e => e.FUnitPriceXxs)
                    .HasColumnType("money")
                    .HasColumnName("fUnitPriceXXS");

                entity.Property(e => e.FUnitPriceXxxs)
                    .HasColumnType("money")
                    .HasColumnName("fUnitPriceXXXS");

                entity.Property(e => e.FUnitType)
                    .HasMaxLength(20)
                    .HasColumnName("fUnitType");

                entity.Property(e => e.FWeight)
                    .HasMaxLength(30)
                    .HasColumnName("fWeight")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Factory)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FactoryId).HasColumnName("FactoryID");

                entity.Property(e => e.Fitemtype).HasColumnName("fitemtype");

                entity.Property(e => e.Fprice)
                    .HasColumnType("money")
                    .HasColumnName("fprice")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Funit)
                    .HasColumnName("funit")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.GiftCardValue).HasDefaultValueSql("((0))");

                entity.Property(e => e.HasSn).HasColumnName("HasSN");

                entity.Property(e => e.ItemPicPath)
                    .IsRequired()
                    .HasMaxLength(255)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.MaxPurchaseOrderQuantity)
                    .HasColumnName("maxPurchaseOrderQuantity")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Nickname)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Origin)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.OriginId).HasColumnName("OriginID");

                entity.Property(e => e.PageNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Part1)
                    .HasMaxLength(40)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Part1A)
                    .HasMaxLength(40)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Part2)
                    .HasMaxLength(60)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Part2A)
                    .HasMaxLength(60)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Part3)
                    .HasMaxLength(40)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Part3A)
                    .HasMaxLength(40)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Part4)
                    .HasMaxLength(40)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Part4A)
                    .HasMaxLength(40)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Part5)
                    .HasMaxLength(40)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Part5A)
                    .HasMaxLength(40)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Part6)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Part6A)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Part7)
                    .HasMaxLength(1)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Part7A)
                    .HasMaxLength(1)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Part8)
                    .HasMaxLength(1)
                    .HasDefaultValueSql("('')")
                    .HasComment("");

                entity.Property(e => e.Part8A)
                    .HasMaxLength(1)
                    .HasDefaultValueSql("('')")
                    .HasComment("");

                entity.Property(e => e.PartNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ProdTypeId).HasColumnName("ProdTypeID");

                entity.Property(e => e.Production).HasColumnName("production");

                entity.Property(e => e.Purchaseprice).HasColumnType("money");

                entity.Property(e => e.ScalarValueA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ScalarValueE)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SectionId).HasColumnName("SectionID");

                entity.Property(e => e.Size)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Sorting)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.UnifiedId).HasColumnName("UnifiedID");
            });

            modelBuilder.Entity<TblItemCard>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblItemCard");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.BatchNo)
                    .IsRequired()
                    .HasMaxLength(12);

                entity.Property(e => e.CustomerId).HasColumnName("CustomerID");

                entity.Property(e => e.ExpDate).HasColumnType("datetime");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.Qin).HasColumnName("QIn");

                entity.Property(e => e.QopeningBalance).HasColumnName("QOpeningBalance");

                entity.Property(e => e.Qout).HasColumnName("QOut");

                entity.Property(e => e.Qreturn).HasColumnName("QReturn");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.SubStoreId).HasColumnName("SubStoreID");

                entity.Property(e => e.TransDate).HasColumnType("datetime");

                entity.Property(e => e.TransDateTime).HasColumnType("datetime");

                entity.Property(e => e.TransId).HasColumnName("TransID");
            });

            modelBuilder.Entity<TblItemCycle>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblItemCycle");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.BalanceIn)
                    .HasColumnName("BalanceIN")
                    .HasComputedColumnSql("(([BalanceBefore]+[Recived])-[Issued])", false);

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");
            });

            modelBuilder.Entity<TblItemsStore>(entity =>
            {
                entity.HasKey(e => e.FId)
                    .IsClustered(false);

                entity.ToTable("tblItemsStores");

                entity.HasIndex(e => e.FBranchId, "IX_tblItemsStores_fBranchID");

                entity.HasIndex(e => e.FItemId, "IX_tblItemsStores_fItemID");

                entity.HasIndex(e => e.FStoreId, "IX_tblItemsStores_fStoreID");

                entity.HasIndex(e => e.FSubStoreId, "IX_tblItemsStores_fSubStoreID");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.BatchNo)
                    .IsRequired()
                    .HasMaxLength(12)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FExpDate)
                    .HasColumnName("fExpDate")
                    .HasDefaultValueSql("('2500-12-31 00:00:00.000')");

                entity.Property(e => e.FItemDisc)
                    .HasColumnType("money")
                    .HasColumnName("fItemDisc")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FItemRate)
                    .HasColumnType("money")
                    .HasColumnName("fItemRate")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FItemTax)
                    .HasColumnType("money")
                    .HasColumnName("fItemTax")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FMaxVal)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("fMaxVal")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FMinVal)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("fMinVal")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FQuantity)
                    .HasColumnName("fQuantity")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FReplicated)
                    .HasColumnName("fReplicated")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FStoreId)
                    .HasColumnName("fStoreID")
                    .HasDefaultValueSql("((9))");

                entity.Property(e => e.FSubStoreId)
                    .HasColumnName("fSubStoreID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FUserId)
                    .HasColumnName("fUserID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.SerialNumber)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.FItem)
                    .WithMany(p => p.TblItemsStores)
                    .HasForeignKey(d => d.FItemId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_tblItemsStores_tblItems");

                entity.HasOne(d => d.Feature)
                    .WithMany(p => p.TblItemsStores)
                    .HasForeignKey(d => d.FeatureId)
                    .HasConstraintName("FK_tblItemsStores_ImFeature");
            });

            modelBuilder.Entity<TblItemsType>(entity =>
            {
                entity.HasKey(e => e.Fid);

                entity.ToTable("tblItemsType");

                entity.Property(e => e.Fid).HasColumnName("fid");

                entity.Property(e => e.Fname)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fname")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FnameA)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fnameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblJournalDtl>(entity =>
            {
                entity.HasKey(e => e.RecNum);

                entity.ToTable("tblJournalDtl");

                entity.Property(e => e.AccountActivityId).HasColumnName("AccountActivityID");

                entity.Property(e => e.AccountAnalysisId).HasColumnName("AccountAnalysisID");

                entity.Property(e => e.Cc).HasColumnName("CC");

                entity.Property(e => e.Cc2).HasColumnName("CC2");

                entity.Property(e => e.Cc3).HasColumnName("CC3");

                entity.Property(e => e.CostCenterId).HasColumnName("CostCenterID");

                entity.Property(e => e.FAccountId).HasColumnName("fAccountID");

                entity.Property(e => e.FCrdtFrgn)
                    .HasColumnType("money")
                    .HasColumnName("fCrdtFrgn");

                entity.Property(e => e.FCrdtLoc)
                    .HasColumnType("money")
                    .HasColumnName("fCrdtLoc");

                entity.Property(e => e.FCurrencyId).HasColumnName("fCurrencyID");

                entity.Property(e => e.FDeptFrgn)
                    .HasColumnType("money")
                    .HasColumnName("fDeptFrgn");

                entity.Property(e => e.FDeptLoc)
                    .HasColumnType("money")
                    .HasColumnName("fDeptLoc");

                entity.Property(e => e.FDocDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDocDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FDocId)
                    .IsRequired()
                    .HasMaxLength(300)
                    .HasColumnName("fDocID")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FJournalId).HasColumnName("fJournalID");

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.FSubAcc)
                    .IsRequired()
                    .HasMaxLength(300)
                    .HasColumnName("fSubAcc")
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.FAccount)
                    .WithMany(p => p.TblJournalDtls)
                    .HasForeignKey(d => d.FAccountId)
                    .HasConstraintName("FK_tblJournalDtl_tblAccounts");

                entity.HasOne(d => d.FJournal)
                    .WithMany(p => p.TblJournalDtls)
                    .HasForeignKey(d => d.FJournalId)
                    .HasConstraintName("FK_tblJournalDtl_tblJournalHdr");
            });

            modelBuilder.Entity<TblJournalDtlCostingCenter>(entity =>
            {
                entity.HasKey(e => e.Serial);

                entity.ToTable("tblJournalDtlCostingCenter");

                entity.Property(e => e.CostCenterId).HasColumnName("CostCenterID");

                entity.Property(e => e.JournalDtlId).HasColumnName("JournalDtlID");

                entity.Property(e => e.JournalHdrId).HasColumnName("JournalHdrID");

                entity.Property(e => e.Value).HasColumnType("money");
            });

            modelBuilder.Entity<TblJournalHdr>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblJournalHdr");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.FAccSystem).HasColumnName("fAccSystem");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCompId).HasColumnName("fCompID");

                entity.Property(e => e.FDeleted).HasColumnName("fDeleted");

                entity.Property(e => e.FEditDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fEditDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FEditorMan).HasColumnName("fEditorMan");

                entity.Property(e => e.FEntryDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fEntryDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FEntryId)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fEntryID")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FJournalType).HasColumnName("fJournalType");

                entity.Property(e => e.FNotes)
                    .IsRequired()
                    .HasMaxLength(300)
                    .HasColumnName("fNotes")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FOk).HasColumnName("fOk");

                entity.Property(e => e.FOkDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fOkDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FOkMan).HasColumnName("fOkMan");

                entity.Property(e => e.FSaveDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fSaveDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FSaverMan).HasColumnName("fSaverMan");

                entity.Property(e => e.FTotalC)
                    .HasColumnType("money")
                    .HasColumnName("fTotalC")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FTotalD)
                    .HasColumnType("money")
                    .HasColumnName("fTotalD")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.LomarRp).HasColumnName("LomarRP");

                entity.Property(e => e.ManualId).HasColumnName("ManualID");

                entity.Property(e => e.TransactionTypeId).HasColumnName("TransactionTypeID");

                entity.Property(e => e.UserManualId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("UserManualID")
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.FJournalTypeNavigation)
                    .WithMany(p => p.TblJournalHdrs)
                    .HasForeignKey(d => d.FJournalType)
                    .HasConstraintName("FK_tblJournalHdr_tblJournalType");
            });

            modelBuilder.Entity<TblJournalType>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblJournalType");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FParentId)
                    .HasColumnName("fParentID")
                    .HasDefaultValueSql("(0)");

                entity.Property(e => e.FSerType).HasColumnName("fSerType");

                entity.Property(e => e.FSerial).HasColumnName("fSerial");
            });

            modelBuilder.Entity<TblLabelStyle>(entity =>
            {
                entity.HasKey(e => new { e.StyleId, e.ItemId })
                    .HasName("PK_1111");

                entity.ToTable("tblLabelStyle");

                entity.Property(e => e.StyleId).HasColumnName("StyleID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.FontColor)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("(N'Black')");

                entity.Property(e => e.FontName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("(N'Arial')");

                entity.Property(e => e.FontSize).HasDefaultValueSql("(10)");
            });

            modelBuilder.Entity<TblLang>(entity =>
            {
                entity.HasKey(e => e.FId)
                    .HasName("pk_tblLangs");

                entity.ToTable("tblLangs");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FDeleted).HasColumnName("fDeleted");

                entity.Property(e => e.FName)
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(50)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate");

                entity.Property(e => e.FReplicated).HasColumnName("fReplicated");
            });

            modelBuilder.Entity<TblLanguage>(entity =>
            {
                entity.HasKey(e => e.FId)
                    .HasName("pk_tblLanguages");

                entity.ToTable("tblLanguages");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FDeleted)
                    .HasColumnName("fDeleted")
                    .HasDefaultValueSql("(0)");

                entity.Property(e => e.FName)
                    .HasMaxLength(512)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(512)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FReplicated)
                    .HasColumnName("fReplicated")
                    .HasDefaultValueSql("(0)");

                entity.Property(e => e.Id2)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasColumnName("ID2")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Tree).HasColumnType("image");
            });

            modelBuilder.Entity<TblLevel>(entity =>
            {
                entity.HasKey(e => e.FLevelId);

                entity.ToTable("tblLevel");

                entity.Property(e => e.FLevelId)
                    .ValueGeneratedNever()
                    .HasColumnName("fLevelID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblLevelFunction>(entity =>
            {
                entity.HasKey(e => new { e.FFunctionId, e.FLevelId });

                entity.ToTable("tblLevel_Function");

                entity.Property(e => e.FFunctionId).HasColumnName("fFunctionID");

                entity.Property(e => e.FLevelId).HasColumnName("fLevelID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FDescA)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("fDescA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SqlText)
                    .IsRequired()
                    .HasMaxLength(1024)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SqlTextA)
                    .IsRequired()
                    .HasMaxLength(1024)
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.FFunction)
                    .WithMany(p => p.TblLevelFunctions)
                    .HasForeignKey(d => d.FFunctionId)
                    .HasConstraintName("FK_tblLevel_Function_tblFunction");

                entity.HasOne(d => d.FLevel)
                    .WithMany(p => p.TblLevelFunctions)
                    .HasForeignKey(d => d.FLevelId)
                    .HasConstraintName("FK_tblLevel_Function_tblLevel");
            });

            modelBuilder.Entity<TblLgclassification>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblLGClassifications");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblLggroup>(entity =>
            {
                entity.HasKey(e => e.FId)
                    .HasName("PK_tblLCGroups");

                entity.ToTable("tblLGGroups");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Fname)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FnameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblLgissue>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblLGIssue");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.AccountId).HasColumnName("AccountID");

                entity.Property(e => e.BankAccountId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("BankAccountID")
                    .HasDefaultValueSql("(0)");

                entity.Property(e => e.BankAccountUserCode)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.BankId).HasColumnName("BankID");

                entity.Property(e => e.ClassificationId).HasColumnName("ClassificationID");

                entity.Property(e => e.CoveragePercent).HasColumnName("coveragePercent");

                entity.Property(e => e.Covered).HasColumnName("covered");

                entity.Property(e => e.CurrencyId).HasColumnName("currencyID");

                entity.Property(e => e.CustomerId).HasColumnName("CustomerID");

                entity.Property(e => e.ExpenseAccountId).HasColumnName("ExpenseAccountID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FValue).HasColumnName("fValue");

                entity.Property(e => e.FacilitiesId).HasColumnName("FacilitiesID");

                entity.Property(e => e.FromDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.GroupId).HasColumnName("GroupID");

                entity.Property(e => e.Lgnumber)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("LGNumber")
                    .HasDefaultValueSql("(0)");

                entity.Property(e => e.LocalValue).HasComputedColumnSql("([fValue] * [ExchangeRate])", false);

                entity.Property(e => e.SupplierId).HasColumnName("SupplierID");

                entity.Property(e => e.ToDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.TypeId).HasColumnName("TypeID");
            });

            modelBuilder.Entity<TblLgtype>(entity =>
            {
                entity.HasKey(e => e.FId)
                    .HasName("PK_tblLCTypes");

                entity.ToTable("tblLGTypes");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Fname)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FnameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblLineStyle>(entity =>
            {
                entity.HasKey(e => new { e.StyleId, e.ItemId });

                entity.ToTable("tblLineStyle");

                entity.Property(e => e.StyleId).HasColumnName("StyleID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.Color)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("(N'Black')");

                entity.Property(e => e.Height).HasDefaultValueSql("(2)");

                entity.Property(e => e.Width).HasDefaultValueSql("(10)");
            });

            modelBuilder.Entity<TblModelType>(entity =>
            {
                entity.ToTable("TblModelType");

                entity.HasIndex(e => e.Id, "IX_TblModelType")
                    .IsUnique();

                entity.Property(e => e.CreationDate).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

                entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

                entity.Property(e => e.Name).HasMaxLength(150);

                entity.Property(e => e.NameA).HasMaxLength(150);
            });

            modelBuilder.Entity<TblModelTypeDetail>(entity =>
            {
                entity.HasIndex(e => e.Serial, "IX_TblModelTypeDetails")
                    .IsUnique();

                entity.Property(e => e.CreationDate).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.ImageUrl).HasMaxLength(1000);

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

                entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.NameA).HasMaxLength(100);

                entity.HasOne(d => d.ModelType)
                    .WithMany(p => p.TblModelTypeDetails)
                    .HasForeignKey(d => d.ModelTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TblModelTypeDetails_TblModelTypeDetails");
            });

            modelBuilder.Entity<TblMonitorDeleted>(entity =>
            {
                entity.HasKey(e => e.AutoSerial);

                entity.ToTable("tblMonitorDeleted");

                entity.Property(e => e.AuditDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CashId).HasColumnName("cashID");

                entity.Property(e => e.ContractId).HasColumnName("ContractID");

                entity.Property(e => e.CostCenterId).HasColumnName("CostCenterID");

                entity.Property(e => e.CostCenterId2).HasColumnName("CostCenterID2");

                entity.Property(e => e.CrdtCardApprovalNo)
                    .IsRequired()
                    .HasMaxLength(25)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CreditId).HasColumnName("Credit_ID");

                entity.Property(e => e.DeliveryTerms)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCommercePerc).HasColumnName("fCommercePerc");

                entity.Property(e => e.FCommerceTax).HasColumnName("fCommerceTax");

                entity.Property(e => e.FCompChk).HasColumnName("fCompChk");

                entity.Property(e => e.FCustomerId).HasColumnName("fCustomerID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FDeleted).HasColumnName("fDeleted");

                entity.Property(e => e.FDescription)
                    .IsRequired()
                    .HasMaxLength(512)
                    .HasColumnName("fDescription")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FDifference)
                    .HasColumnType("money")
                    .HasColumnName("fDifference");

                entity.Property(e => e.FDiscVal).HasColumnName("fDiscVal");

                entity.Property(e => e.FDiscount).HasColumnName("fDiscount");

                entity.Property(e => e.FDueDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDueDate")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FExtra)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("fExtra");

                entity.Property(e => e.FGroup).HasColumnName("fGroup");

                entity.Property(e => e.FHdr)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasColumnName("fHDR")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FHour)
                    .HasColumnType("datetime")
                    .HasColumnName("fHour")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FInvClosed).HasColumnName("fInvClosed");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FInvPaid)
                    .HasColumnType("money")
                    .HasColumnName("fInvPaid");

                entity.Property(e => e.FInvPaidLocal).HasColumnName("fInvPaidLocal");

                entity.Property(e => e.FInvRemain)
                    .HasColumnType("money")
                    .HasColumnName("fInvRemain");

                entity.Property(e => e.FInvRemainLocal).HasColumnName("fInvRemainLocal");

                entity.Property(e => e.FInvReturned).HasColumnName("fInvReturned");

                entity.Property(e => e.FInvReturnedLocal).HasColumnName("fInvReturnedLocal");

                entity.Property(e => e.FInvValue)
                    .HasColumnType("money")
                    .HasColumnName("fInvValue");

                entity.Property(e => e.FLocalValue).HasColumnName("fLocalValue");

                entity.Property(e => e.FOverplus)
                    .HasColumnType("money")
                    .HasColumnName("fOverplus");

                entity.Property(e => e.FPathId).HasColumnName("fPathID");

                entity.Property(e => e.FPayed)
                    .HasColumnType("money")
                    .HasColumnName("fPayed");

                entity.Property(e => e.FPhaCompanyId).HasColumnName("fPhaCompanyID");

                entity.Property(e => e.FPlayer).HasColumnName("fPlayer");

                entity.Property(e => e.FPostedNotToStore).HasColumnName("fPostedNotToStore");

                entity.Property(e => e.FPriceType).HasColumnName("fPriceType");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FReplicated).HasColumnName("fReplicated");

                entity.Property(e => e.FSrvcPro).HasColumnName("fSrvcPro");

                entity.Property(e => e.FStoreId).HasColumnName("fStoreID");

                entity.Property(e => e.FSubStoreId).HasColumnName("fSubStoreID");

                entity.Property(e => e.FTax).HasColumnName("fTax");

                entity.Property(e => e.FTaxVal).HasColumnName("fTaxVal");

                entity.Property(e => e.FTotal)
                    .HasColumnType("money")
                    .HasColumnName("fTotal");

                entity.Property(e => e.FTransed).HasColumnName("fTransed");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.FUserId).HasColumnName("fUserID");

                entity.Property(e => e.InvoiceBankName)
                    .IsRequired()
                    .HasColumnType("text")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.JournalId).HasColumnName("JournalID");

                entity.Property(e => e.LctaranOutDocId).HasColumnName("LCTaranOutDocID");

                entity.Property(e => e.OrderNo)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SalesmanId).HasColumnName("SalesmanID");

                entity.Property(e => e.SellOrder).HasColumnName("sellOrder");

                entity.Property(e => e.ShiftId).HasColumnName("ShiftID");

                entity.Property(e => e.VoucherSerial)
                    .IsRequired()
                    .HasMaxLength(25)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblNewsBoard>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblNewsBoard");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.Message)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SendDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<TblPayType>(entity =>
            {
                entity.HasKey(e => e.PayTypeId);

                entity.ToTable("tblPayType");

                entity.Property(e => e.PayTypeId)
                    .ValueGeneratedNever()
                    .HasColumnName("PayTypeID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblPocketOption>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblPocketOptions");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.DescOption).HasMaxLength(200);

                entity.Property(e => e.Link)
                    .HasMaxLength(50)
                    .HasColumnName("link");

                entity.Property(e => e.Options).HasMaxLength(50);

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue).HasMaxLength(50);
            });

            modelBuilder.Entity<TblRebairOption>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblRebairOption");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FName)
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(50)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FPrice)
                    .HasColumnType("money")
                    .HasColumnName("fPrice");
            });

            modelBuilder.Entity<TblRebairOptionDtl>(entity =>
            {
                entity.ToTable("tblRebairOptionDTL");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FName)
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(50)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FPrice)
                    .HasColumnType("money")
                    .HasColumnName("fPrice");
            });

            modelBuilder.Entity<TblSalesOrderDtlgl>(entity =>
            {
                entity.HasKey(e => e.InvoiceOrder);

                entity.ToTable("tblSalesOrderDTLGL");

                entity.HasIndex(e => e.FItemCode, "IX_tblSalesOrderDTLGL_fItemCode");

                entity.HasIndex(e => e.FInvId, "IX_tblSalesOrderDtlGl_fInvID")
                    .HasFillFactor((byte)80);

                entity.Property(e => e.BatchNo)
                    .IsRequired()
                    .HasMaxLength(12)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EmpId).HasColumnName("EmpID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FDisc).HasColumnName("fDisc");

                entity.Property(e => e.FDiscType).HasColumnName("fDiscType");

                entity.Property(e => e.FDiscVal)
                    .HasColumnType("money")
                    .HasColumnName("fDiscVal");

                entity.Property(e => e.FExpDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fExpDate")
                    .HasDefaultValueSql("('12 / 31 / 2500')");

                entity.Property(e => e.FExpDateT)
                    .IsRequired()
                    .HasMaxLength(1)
                    .HasColumnName("fExpDateT")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FIssuePrice).HasColumnName("fIssuePrice");

                entity.Property(e => e.FItemCode).HasColumnName("fItemCode");

                entity.Property(e => e.FItemName)
                    .IsRequired()
                    .HasMaxLength(1)
                    .HasColumnName("fItemName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FItemTax).HasColumnName("fItemTax");

                entity.Property(e => e.FItemTaxValue)
                    .HasColumnName("fItemTaxValue")
                    .HasComputedColumnSql("([fQuantity]*[fItemTax])", false);

                entity.Property(e => e.FLastQuant)
                    .HasColumnName("fLastQuant")
                    .HasComputedColumnSql("([fQuantity]*[fRate])", false);

                entity.Property(e => e.FNet)
                    .HasColumnType("numeric(38, 6)")
                    .HasColumnName("fNet")
                    .HasComputedColumnSql("((CONVERT([decimal](15,4),[fQuantity],(0))*CONVERT([decimal](15,4),[fPrice],(0)))*((1)-CONVERT([decimal](15,3),[fDisc],(0))/(100.00))-CONVERT([decimal](15,3),[fDiscVal],(0)))", false);

                entity.Property(e => e.FParentItem).HasColumnName("fParentItem");

                entity.Property(e => e.FParentUnit).HasColumnName("fParentUnit");

                entity.Property(e => e.FPrice)
                    .HasColumnType("money")
                    .HasColumnName("fPrice");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FRate)
                    .HasColumnType("money")
                    .HasColumnName("fRate");

                entity.Property(e => e.FRest).HasColumnName("fRest");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FUserId).HasColumnName("fUserID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.LastNewCostRate).HasComputedColumnSql("([CostRate]*[frate])", false);

                entity.Property(e => e.ManualTotal).HasComputedColumnSql("([ManualQuantity]*[ManualPrice])", false);

                entity.Property(e => e.ModelId).HasColumnName("ModelID");

                entity.Property(e => e.NewCostRate).HasComputedColumnSql("([CostRate]*[frate])", false);

                entity.Property(e => e.OfferId).HasColumnName("OfferID");

                entity.Property(e => e.ParentUnitId).HasColumnName("ParentUnitID");

                entity.Property(e => e.SeialNo)
                    .IsRequired()
                    .HasMaxLength(1)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SerialNumber)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.TotaQuantityPrice)
                    .HasColumnName("totaQuantityPrice")
                    .HasComputedColumnSql("([fQuantity]*([fPrice]+[fItemTax ]))", false);

                entity.Property(e => e.TotalItemPrice)
                    .HasColumnName("totalItemPrice")
                    .HasComputedColumnSql("([fPrice]+[fItemTax ])", false);

                entity.HasOne(d => d.FInv)
                    .WithMany(p => p.TblSalesOrderDtlgls)
                    .HasForeignKey(d => d.FInvId)
                    .HasConstraintName("FK_tblSalesOrderDTLGL_tblSalesOrderHdr");

                entity.HasOne(d => d.FItemCodeNavigation)
                    .WithMany(p => p.TblSalesOrderDtlgls)
                    .HasForeignKey(d => d.FItemCode)
                    .HasConstraintName("FK_tblSalesOrderDTLGL_tblItems");

                entity.HasOne(d => d.FUnit)
                    .WithMany(p => p.TblSalesOrderDtlgls)
                    .HasForeignKey(d => d.FUnitId)
                    .HasConstraintName("FK_tblSalesOrderDTLGL_tblSlsUnits");

                entity.HasOne(d => d.Feature)
                    .WithMany(p => p.TblSalesOrderDtlgls)
                    .HasForeignKey(d => d.FeatureId)
                    .HasConstraintName("FK_tblSalesOrderDTLGL_ImFeature");
            });

            modelBuilder.Entity<TblSalesOrderHdr>(entity =>
            {
                entity.HasKey(e => e.FInvId);

                entity.ToTable("tblSalesOrderHdr");

                entity.HasIndex(e => e.Serial, "IX_tblSalesOrderHdr_Serial");

                entity.HasIndex(e => e.FDate, "IX_tblSalesOrderHdr_fDate");

                entity.HasIndex(e => e.FType, "IX_tblSalesOrderHdr_fType");

                entity.Property(e => e.FInvId)
                    .ValueGeneratedNever()
                    .HasColumnName("fInvID");

                entity.Property(e => e.BalanceDue).HasComputedColumnSql("([fInvValue]-[PrePaidValue])", false);

                entity.Property(e => e.CashId).HasColumnName("cashID");

                entity.Property(e => e.CashType).HasColumnName("cashType");

                entity.Property(e => e.ContractId)
                    .HasColumnName("ContractID")
                    .HasComment("Merchandizeing Contract");

                entity.Property(e => e.CostCenterId).HasColumnName("CostCenterID");

                entity.Property(e => e.CostCenterId2).HasColumnName("CostCenterID2");

                entity.Property(e => e.CrdtCardApprovalNo)
                    .IsRequired()
                    .HasMaxLength(25)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Credit)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.CreditId).HasColumnName("Credit_ID");

                entity.Property(e => e.Currency).HasDefaultValueSql("((1))");

                entity.Property(e => e.DayId).HasColumnName("DayID");

                entity.Property(e => e.DeliveryDone).HasComment("");

                entity.Property(e => e.DeliveryTerms)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DemandTypeId).HasColumnName("DemandTypeID");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCommercePerc).HasColumnName("fCommercePerc");

                entity.Property(e => e.FCommerceTax).HasColumnName("fCommerceTax");

                entity.Property(e => e.FCompChk).HasColumnName("fCompChk");

                entity.Property(e => e.FCustomerId).HasColumnName("fCustomerID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FDeleted).HasColumnName("fDeleted");

                entity.Property(e => e.FDescription)
                    .IsRequired()
                    .HasMaxLength(512)
                    .HasColumnName("fDescription")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FDifference)
                    .HasColumnType("money")
                    .HasColumnName("fDifference");

                entity.Property(e => e.FDiscVal).HasColumnName("fDiscVal");

                entity.Property(e => e.FDiscount).HasColumnName("fDiscount");

                entity.Property(e => e.FDueDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDueDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FExtra)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("fExtra");

                entity.Property(e => e.FGroup).HasColumnName("fGroup");

                entity.Property(e => e.FHdr)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasColumnName("fHDR")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FHour)
                    .HasColumnType("datetime")
                    .HasColumnName("fHour")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FInvClosed).HasColumnName("fInvClosed");

                entity.Property(e => e.FInvPaid)
                    .HasColumnType("money")
                    .HasColumnName("fInvPaid");

                entity.Property(e => e.FInvPaidLocal).HasColumnName("fInvPaidLocal");

                entity.Property(e => e.FInvRemain)
                    .HasColumnType("money")
                    .HasColumnName("fInvRemain");

                entity.Property(e => e.FInvRemainLocal)
                    .HasColumnName("fInvRemainLocal")
                    .HasComputedColumnSql("([Rate]*[fInvValue]-[fInvPaidLocal])", false);

                entity.Property(e => e.FInvReturned).HasColumnName("fInvReturned");

                entity.Property(e => e.FInvReturnedLocal).HasColumnName("fInvReturnedLocal");

                entity.Property(e => e.FInvValue).HasColumnName("fInvValue");

                entity.Property(e => e.FLocalValue)
                    .HasColumnName("fLocalValue")
                    .HasComputedColumnSql("([Rate]*[fInvValue])", false);

                entity.Property(e => e.FOverplus)
                    .HasColumnType("money")
                    .HasColumnName("fOverplus");

                entity.Property(e => e.FPathId).HasColumnName("fPathID");

                entity.Property(e => e.FPayed)
                    .HasColumnType("money")
                    .HasColumnName("fPayed");

                entity.Property(e => e.FPhaCompanyId).HasColumnName("fPhaCompanyID");

                entity.Property(e => e.FPlayer).HasColumnName("fPlayer");

                entity.Property(e => e.FPostedNotToStore).HasColumnName("fPostedNotToStore");

                entity.Property(e => e.FPriceType).HasColumnName("fPriceType");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FReplicated).HasColumnName("fReplicated");

                entity.Property(e => e.FSrvcPro).HasColumnName("fSrvcPro");

                entity.Property(e => e.FStoreId).HasColumnName("fStoreID");

                entity.Property(e => e.FSubStoreId).HasColumnName("fSubStoreID");

                entity.Property(e => e.FTax).HasColumnName("fTax");

                entity.Property(e => e.FTaxVal).HasColumnName("fTaxVal");

                entity.Property(e => e.FTotal)
                    .HasColumnType("money")
                    .HasColumnName("fTotal");

                entity.Property(e => e.FTransed).HasColumnName("fTransed");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.FUserId).HasColumnName("fUserID");

                entity.Property(e => e.FValue).HasColumnName("fValue");

                entity.Property(e => e.FixStatus).HasDefaultValueSql("((0))");

                entity.Property(e => e.GiftCardNumber)
                    .IsRequired()
                    .HasMaxLength(12)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.GiftCardRemainValue).HasComment("القيمة الحالية للكارت");

                entity.Property(e => e.GiftCardUsedValue).HasComment("القيمة المستخدمة من الكارت في هذه العلمية");

                entity.Property(e => e.GiftCardValue).HasComment("القيمة المسجلة في شاشة تعريف الاصناف");

                entity.Property(e => e.InvoiceBankName)
                    .IsRequired()
                    .HasColumnType("text")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.JournalId).HasColumnName("JournalID");

                entity.Property(e => e.Kadirep)
                    .HasColumnName("kadirep")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.LctaranOutDocId).HasColumnName("LCTaranOutDocID");

                entity.Property(e => e.LocationId).HasColumnName("LocationID");

                entity.Property(e => e.LomarRp).HasColumnName("LomarRP");

                entity.Property(e => e.Lomaroffer)
                    .HasColumnName("lomaroffer")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OrderNo)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValueSql("('')")
                    .HasComment("رقم مسلسل لكل عميل");

                entity.Property(e => e.PrePaidId).HasColumnName("PrePaidID");

                entity.Property(e => e.PrintCount).HasComment("Recipt print count");

                entity.Property(e => e.Rate).HasDefaultValueSql("((1))");

                entity.Property(e => e.ReturnTypeId).HasColumnName("ReturnTypeID");

                entity.Property(e => e.SalesmanId).HasColumnName("SalesmanID");

                entity.Property(e => e.SellOrder)
                    .HasColumnName("sellOrder")
                    .HasComment("رقم امر البيع");

                entity.Property(e => e.ShiftId).HasColumnName("ShiftID");

                entity.Property(e => e.TransDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.VoucherSerial)
                    .IsRequired()
                    .HasMaxLength(25)
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.FCustomer)
                    .WithMany(p => p.TblSalesOrderHdrs)
                    .HasForeignKey(d => d.FCustomerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblSalesOrderHdr_tblCustomers");
            });

            modelBuilder.Entity<TblSleeveOption>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblSleeveOptions");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.DescOption).HasMaxLength(200);

                entity.Property(e => e.Link)
                    .HasMaxLength(50)
                    .HasColumnName("link");

                entity.Property(e => e.Options).HasMaxLength(50);

                entity.Property(e => e.SleeveTypeId).HasColumnName("SleeveTypeID");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue).HasMaxLength(50);
            });

            modelBuilder.Entity<TblSlsCustType>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblSlsCustTypes");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.AccCostCenterId).HasColumnName("AccCostCenterID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FPriceType).HasColumnName("fPriceType");

                entity.Property(e => e.FUsed).HasColumnName("fUsed");
            });

            modelBuilder.Entity<TblSlsItemUnit>(entity =>
            {
                entity.HasKey(e => new { e.FItemId, e.FId });

                entity.ToTable("tblSlsItemUnits");

                entity.HasIndex(e => new { e.FItemId, e.FId }, "Asd")
                    .HasFillFactor((byte)80);

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.FRates).HasColumnName("fRates");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.HasOne(d => d.FItem)
                    .WithMany(p => p.TblSlsItemUnits)
                    .HasForeignKey(d => d.FItemId)
                    .HasConstraintName("FK_tblSlsItemUnits_tblItems");

                entity.HasOne(d => d.FUnit)
                    .WithMany(p => p.TblSlsItemUnits)
                    .HasForeignKey(d => d.FUnitId)
                    .HasConstraintName("FK_tblSlsItemUnits_tblSlsUnits");
            });

            modelBuilder.Entity<TblSlsUnit>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblSlsUnits");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')")
                    .HasComment("");

                entity.Property(e => e.FUsed).HasColumnName("fUsed");
            });

            modelBuilder.Entity<TblStatuUser>(entity =>
            {
                entity.HasKey(e => e.StatusId);

                entity.ToTable("tblStatuUsers");

                entity.Property(e => e.StatusId).HasColumnName("StatusID");

                entity.Property(e => e.StatusName).HasMaxLength(50);
            });

            modelBuilder.Entity<TblStatus>(entity =>
            {
                entity.HasKey(e => e.StatusId);

                entity.ToTable("tblStatus");

                entity.Property(e => e.StatusId)
                    .ValueGeneratedNever()
                    .HasColumnName("StatusID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblStore>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblStores");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.AccId).HasColumnName("AccID");

                entity.Property(e => e.CostingType).HasDefaultValueSql("((1))");

                entity.Property(e => e.FBranchCode).HasColumnName("fBranchCode");

                entity.Property(e => e.FBranchId)
                    .HasColumnName("fBranchID")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.FDeleted).HasColumnName("fDeleted");

                entity.Property(e => e.FDescription)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fDescription")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FHallView).HasColumnName("fHallView");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FReplicated).HasColumnName("fReplicated");

                entity.Property(e => e.FTransed).HasColumnName("fTransed");

                entity.Property(e => e.StoreTypeId).HasColumnName("StoreTypeID");

                entity.Property(e => e.UserCode)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.FBranch)
                    .WithMany(p => p.TblStores)
                    .HasForeignKey(d => d.FBranchId)
                    .HasConstraintName("FK_tblStores_tblBranches");
            });

            modelBuilder.Entity<TblSubAccSystem>(entity =>
            {
                entity.HasKey(e => new { e.FId, e.FSubId })
                    .IsClustered(false);

                entity.ToTable("tblSubAccSystem");

                entity.HasIndex(e => new { e.FId, e.FSubId }, "IX_tblSubAccSystem")
                    .IsClustered()
                    .HasFillFactor((byte)80);

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FSubId)
                    .HasColumnName("fSubID")
                    .HasComment("");

                entity.Property(e => e.FAccountNo).HasColumnName("fAccountNo");

                entity.Property(e => e.FSubName)
                    .IsRequired()
                    .HasMaxLength(80)
                    .HasColumnName("fSubName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FSubNameA)
                    .IsRequired()
                    .HasMaxLength(80)
                    .HasColumnName("fSubNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblSubStore>(entity =>
            {
                entity.HasKey(e => e.FSubStoreCode)
                    .IsClustered(false);

                entity.ToTable("tblSubStores");

                entity.HasIndex(e => e.FSubStoreCode, "IX_tblSubStores")
                    .IsClustered()
                    .HasFillFactor((byte)80);

                entity.Property(e => e.FSubStoreCode)
                    .ValueGeneratedNever()
                    .HasColumnName("fSubStoreCode");

                entity.Property(e => e.FBranchCode).HasColumnName("fBranchCode");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FDeleted).HasColumnName("fDeleted");

                entity.Property(e => e.FDescription)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fDescription")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FReplicated).HasColumnName("fReplicated");

                entity.Property(e => e.FStoreCode).HasColumnName("fStoreCode");

                entity.Property(e => e.FSubStoreName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fSubStoreName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FSubStoreNameA)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fSubStoreNameA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FTransed).HasColumnName("fTransed");

                entity.HasOne(d => d.FStoreCodeNavigation)
                    .WithMany(p => p.TblSubStores)
                    .HasForeignKey(d => d.FStoreCode)
                    .HasConstraintName("FK_tblSubStores_tblStores1");
            });

            modelBuilder.Entity<TblSuppActivity>(entity =>
            {
                entity.HasKey(e => e.SuppActivityId);

                entity.ToTable("tblSuppActivity");

                entity.Property(e => e.SuppActivityId)
                    .ValueGeneratedNever()
                    .HasColumnName("SuppActivityID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblSuppClass>(entity =>
            {
                entity.HasKey(e => e.SuppClassId);

                entity.ToTable("tblSuppClass");

                entity.Property(e => e.SuppClassId)
                    .ValueGeneratedNever()
                    .HasColumnName("SuppClassID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblSuppGroup>(entity =>
            {
                entity.HasKey(e => e.SuppGroupId);

                entity.ToTable("tblSuppGroup");

                entity.Property(e => e.SuppGroupId)
                    .ValueGeneratedNever()
                    .HasColumnName("SuppGroupID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblSuppType>(entity =>
            {
                entity.HasKey(e => e.SuppTypeId);

                entity.ToTable("tblSuppType");

                entity.Property(e => e.SuppTypeId)
                    .ValueGeneratedNever()
                    .HasColumnName("SuppTypeID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblSupplier>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblSuppliers");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.Active).HasDefaultValueSql("((0))");

                entity.Property(e => e.CityId)
                    .HasMaxLength(50)
                    .HasColumnName("CityID")
                    .HasDefaultValueSql("((0))")
                    .HasComment("كود المدينة");

                entity.Property(e => e.CntEmail)
                    .HasMaxLength(100)
                    .HasColumnName("cntEmail")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CntExt)
                    .HasMaxLength(50)
                    .HasColumnName("cntExt")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CntJob)
                    .HasMaxLength(100)
                    .HasColumnName("cntJob")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CntName)
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')")
                    .HasComment("الاسم  الانجليزى لفرد الات");

                entity.Property(e => e.CntNameA)
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')")
                    .HasComment("الاسم العربى لفرد الاتصال");

                entity.Property(e => e.CntPhone)
                    .HasMaxLength(15)
                    .HasColumnName("cntPhone")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CountryId)
                    .HasMaxLength(50)
                    .HasColumnName("CountryID")
                    .HasDefaultValueSql("((0))")
                    .HasComment("كود الدولة");

                entity.Property(e => e.EarnedDiscountAccount).HasDefaultValueSql("((0))");

                entity.Property(e => e.FAddress)
                    .HasMaxLength(150)
                    .HasColumnName("fAddress")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FAllowLimit)
                    .HasColumnName("fAllowLimit")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FBranchId)
                    .HasColumnName("fBranchID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FCity)
                    .HasMaxLength(50)
                    .HasColumnName("fCity")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FDeleted)
                    .HasColumnName("fDeleted")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FDescription)
                    .HasMaxLength(300)
                    .HasColumnName("fDescription")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FEmail)
                    .HasMaxLength(100)
                    .HasColumnName("fEMail")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FFax)
                    .HasMaxLength(50)
                    .HasColumnName("fFax")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FFrieghtCo)
                    .HasMaxLength(100)
                    .HasColumnName("fFrieghtCo")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FFrieghtType)
                    .HasColumnName("fFrieghtType")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FInvTransed)
                    .HasColumnName("fInvTransed")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FMobile)
                    .HasMaxLength(50)
                    .HasColumnName("fMobile")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FName)
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FOpenBlanceType)
                    .HasColumnName("fOpenBlanceType")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FPaymentPeriod)
                    .HasMaxLength(100)
                    .HasColumnName("fPaymentPeriod")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FPaymentType)
                    .HasColumnName("fPaymentType")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FPhone2)
                    .HasMaxLength(50)
                    .HasColumnName("fPhone2")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FPhone3)
                    .HasMaxLength(50)
                    .HasColumnName("fPhone3")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FReplicated)
                    .HasColumnName("fReplicated")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FStartBalance)
                    .HasColumnType("money")
                    .HasColumnName("fStartBalance")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FTelephone)
                    .HasMaxLength(15)
                    .HasColumnName("fTelephone")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FWebSite)
                    .HasMaxLength(50)
                    .HasColumnName("fWebSite")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FZipCode)
                    .HasMaxLength(15)
                    .HasColumnName("fZipCode")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FuelCreditLimit).HasDefaultValueSql("((0))");

                entity.Property(e => e.MainSupplierId)
                    .HasColumnName("MainSupplierID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.MaxCrdtTime).HasDefaultValueSql("((0))");

                entity.Property(e => e.MaxLc)
                    .HasColumnName("MaxLC")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.MaxLg)
                    .HasColumnName("MaxLG")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OpnBlncCurr).HasDefaultValueSql("((0))");

                entity.Property(e => e.Password)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.PriceTypeId)
                    .HasColumnName("PriceTypeID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.SuppActivityId)
                    .HasColumnName("SuppActivityID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.SuppClassId)
                    .HasColumnName("SuppClassID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.SuppGroupId)
                    .HasColumnName("SuppGroupID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.SuppTypeId)
                    .HasColumnName("SuppTypeID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.UigId)
                    .HasColumnName("UIG_ID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.UserCode)
                    .HasMaxLength(30)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UserName)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.VatNo).HasMaxLength(50);
            });

            modelBuilder.Entity<TblSysFlag>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblSysFlags");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FTransflag)
                    .HasColumnName("fTransflag")
                    .HasDefaultValueSql("((0))");
            });

            modelBuilder.Entity<TblTatreezOption>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblTatreezOptions");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.DescOption).HasMaxLength(200);

                entity.Property(e => e.Link)
                    .HasMaxLength(50)
                    .HasColumnName("link");

                entity.Property(e => e.Options).HasMaxLength(50);

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue).HasMaxLength(50);
            });

            modelBuilder.Entity<TblTransInDtl>(entity =>
            {
                entity.HasKey(e => e.Serial);

                entity.ToTable("tblTransInDTL");

                entity.HasIndex(e => e.FItemId, "IX_tblTransInDTL_fItemID");

                entity.HasIndex(e => e.FTransId, "IX_tblTransInDTL_fTransID");

                entity.Property(e => e.BatchNo)
                    .IsRequired()
                    .HasMaxLength(12)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CostRate).HasComment("Last Unit Cost Rate Before");

                entity.Property(e => e.CreditId)
                    .HasColumnName("CreditID")
                    .HasComment("CreditID from LC In");

                entity.Property(e => e.CurrencyId)
                    .HasColumnName("CurrencyID")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.CurrencyRate).HasDefaultValueSql("((1))");

                entity.Property(e => e.EvalDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EvalId).HasColumnName("EvalID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FDisc).HasColumnName("fDisc");

                entity.Property(e => e.FDiscValue).HasColumnName("fDiscValue");

                entity.Property(e => e.FExpDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fExpDate")
                    .HasDefaultValueSql("('12 / 31 / 2500')");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FItemTax).HasColumnName("fItemTax");

                entity.Property(e => e.FItemTaxValue)
                    .HasColumnName("fItemTaxValue")
                    .HasComputedColumnSql("([fQuantity]*[fItemTax])", false);

                entity.Property(e => e.FLabQuantity).HasColumnName("fLabQuantity");

                entity.Property(e => e.FLastQuant)
                    .HasColumnName("fLastQuant")
                    .HasComputedColumnSql("([fQuantity]*[frate])", false);

                entity.Property(e => e.FNet)
                    .HasColumnType("numeric(38, 6)")
                    .HasColumnName("fNet")
                    .HasComputedColumnSql("((CONVERT([decimal](15,4),[fQuantity],0)*CONVERT([decimal](15,4),[fPrice],0))*((1)-CONVERT([decimal](15,3),[fDisc],0)/(100.00))-CONVERT([decimal](15,3),[fDiscValue],0))", false);

                entity.Property(e => e.FPrice)
                    .HasColumnType("money")
                    .HasColumnName("fPrice");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FRate)
                    .HasColumnType("money")
                    .HasColumnName("fRate");

                entity.Property(e => e.FReason)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fReason")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FRest).HasColumnName("fRest");

                entity.Property(e => e.FTransId).HasColumnName("fTransID");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FUserId).HasColumnName("fUserID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.FeatureIdinRequest)
                    .HasColumnName("FeatureIDInRequest")
                    .HasComment("Feature Id in purchase order and Request");

                entity.Property(e => e.FixTypeId).HasColumnName("FixTypeID");

                entity.Property(e => e.LastCostRate).HasComment("Last Unit Cost Rate after");

                entity.Property(e => e.LastNewCostRate).HasComputedColumnSql("([LastCostRate]*[frate])", false);

                entity.Property(e => e.LastRemain).HasComputedColumnSql("([fQuantity]*[frate]-[LastIssued])", false);

                entity.Property(e => e.Lcexpense).HasColumnName("LCExpense");

                entity.Property(e => e.LocalTotal).HasComputedColumnSql("(([fQuantity]*[fPrice])*[CurrencyRate])", false);

                entity.Property(e => e.ModelId).HasColumnName("ModelID");

                entity.Property(e => e.NewCostRate)
                    .HasComputedColumnSql("([CostRate]*[frate])", false)
                    .HasComment("My Unit Cost Rate");

                entity.Property(e => e.NotValid).HasComputedColumnSql("([fLabQuantity]-[fQuantity])", false);

                entity.Property(e => e.PriceWithExpense).HasComputedColumnSql("(([fQuantity]*[fPrice])*[CurrencyRate]+[LCExpense])", false);

                entity.Property(e => e.RequestId).HasColumnName("RequestID");

                entity.Property(e => e.Total).HasComputedColumnSql("([fQuantity]*[fPrice])", false);

                entity.HasOne(d => d.FItem)
                    .WithMany(p => p.TblTransInDtls)
                    .HasForeignKey(d => d.FItemId)
                    .HasConstraintName("FK_tblTransInDTL_tblItems");

                entity.HasOne(d => d.FTrans)
                    .WithMany(p => p.TblTransInDtls)
                    .HasForeignKey(d => d.FTransId)
                    .HasConstraintName("FK_tblTransInDTL_tblTransInHDR");

                entity.HasOne(d => d.FUnit)
                    .WithMany(p => p.TblTransInDtls)
                    .HasForeignKey(d => d.FUnitId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblTransInDTL_tblSlsUnits");

                entity.HasOne(d => d.Feature)
                    .WithMany(p => p.TblTransInDtls)
                    .HasForeignKey(d => d.FeatureId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblTransInDTL_ImFeature");
            });

            modelBuilder.Entity<TblTransInDtlinventory>(entity =>
            {
                entity.HasKey(e => new { e.FTransId, e.FItemId, e.FExpDate, e.FUnitId, e.FeatureId, e.BatchNo, e.FSubStoreId });

                entity.ToTable("tblTransInDTLInventory");

                entity.Property(e => e.FTransId).HasColumnName("fTransID");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FExpDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fExpDate")
                    .HasDefaultValueSql("('12 / 31 / 2500')");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.BatchNo)
                    .HasMaxLength(12)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FSubStoreId).HasColumnName("fSubStoreID");

                entity.Property(e => e.Classid)
                    .HasMaxLength(50)
                    .HasColumnName("classid")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CostRate).HasComment("Last Unit Cost Rate Before");

                entity.Property(e => e.CreditId)
                    .HasColumnName("CreditID")
                    .HasComment("CreditID from LC In");

                entity.Property(e => e.CurrencyId)
                    .HasColumnName("CurrencyID")
                    .HasDefaultValueSql("(1)");

                entity.Property(e => e.CurrencyRate).HasDefaultValueSql("(1)");

                entity.Property(e => e.FDisc).HasColumnName("fDisc");

                entity.Property(e => e.FDiscValue).HasColumnName("fDiscValue");

                entity.Property(e => e.FItemTax).HasColumnName("fItemTax");

                entity.Property(e => e.FItemTaxValue)
                    .HasColumnName("fItemTaxValue")
                    .HasComputedColumnSql("([fQuantity] * [fItemTax])", false);

                entity.Property(e => e.FLabQuantity).HasColumnName("fLabQuantity");

                entity.Property(e => e.FLastQuant)
                    .HasColumnName("fLastQuant")
                    .HasComputedColumnSql("([fQuantity] * [frate])", false);

                entity.Property(e => e.FNet)
                    .HasColumnType("decimal(38, 6)")
                    .HasColumnName("fNet")
                    .HasComputedColumnSql("(convert(decimal(15,3),[fQuantity]) * convert(decimal(15,3),[fPrice]) * (1 - convert(decimal(15,3),[fDisc]) / 100.00) - convert(decimal(15,3),[fDiscValue]) * convert(decimal(15,3),[fQuantity]))", false);

                entity.Property(e => e.FPrice).HasColumnName("fPrice");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.FReason)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fReason")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FRest).HasColumnName("fRest");

                entity.Property(e => e.FUserId).HasColumnName("fUserID");

                entity.Property(e => e.FeatureIdinRequest)
                    .HasColumnName("FeatureIDInRequest")
                    .HasComment("Feature Id in purchase order and Request");

                entity.Property(e => e.Idauto)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("idauto");

                entity.Property(e => e.LastCostRate).HasComment("Last Unit Cost Rate after");

                entity.Property(e => e.LastNewCostRate).HasComputedColumnSql("([LastCostRate] * [frate])", false);

                entity.Property(e => e.LastRemain).HasComputedColumnSql("([fQuantity] * [frate] - [LastIssued])", false);

                entity.Property(e => e.Lcexpense).HasColumnName("LCExpense");

                entity.Property(e => e.LocalTotal).HasComputedColumnSql("([fQuantity] * [fPrice] * [CurrencyRate])", false);

                entity.Property(e => e.NewCostRate)
                    .HasComputedColumnSql("([CostRate] * [frate])", false)
                    .HasComment("My Unit Cost Rate");

                entity.Property(e => e.NotValid).HasComputedColumnSql("([fLabQuantity] - [fQuantity])", false);

                entity.Property(e => e.PriceWithExpense).HasComputedColumnSql("([fQuantity] * [fPrice] * [CurrencyRate] + [LCExpense])", false);

                entity.Property(e => e.RequestId).HasColumnName("RequestID");

                entity.Property(e => e.Total).HasComputedColumnSql("([fQuantity] * [fPrice])", false);

                entity.HasOne(d => d.FTrans)
                    .WithMany(p => p.TblTransInDtlinventories)
                    .HasForeignKey(d => d.FTransId)
                    .HasConstraintName("FK_tblTransInDTLInventory_tblTransInHDRInventory");
            });

            modelBuilder.Entity<TblTransInHdr>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblTransInHDR");

                entity.HasIndex(e => e.FDate, "IX_tblTransInHDR_fDate");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.AccountNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.AddedTaxPercent).HasColumnType("money");

                entity.Property(e => e.AddedTaxValue).HasColumnType("money");

                entity.Property(e => e.BranchId).HasColumnName("BranchID");

                entity.Property(e => e.CashId).HasColumnName("CashID");

                entity.Property(e => e.CreditId).HasColumnName("CreditID");

                entity.Property(e => e.DayId).HasColumnName("DayID");

                entity.Property(e => e.FCustId).HasColumnName("fCustID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(512)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FDiscPerc).HasColumnName("fDiscPerc");

                entity.Property(e => e.FDiscVal)
                    .HasColumnType("money")
                    .HasColumnName("fDiscVal");

                entity.Property(e => e.FDuedate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDuedate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FInvTotal)
                    .HasColumnType("money")
                    .HasColumnName("fInvTotal");

                entity.Property(e => e.FInvValue)
                    .HasColumnType("money")
                    .HasColumnName("fInvValue");

                entity.Property(e => e.FNet)
                    .HasColumnType("money")
                    .HasColumnName("fNet");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FPostedPrice).HasColumnName("fPostedPrice");

                entity.Property(e => e.FPostedToPrice).HasColumnName("fPostedToPrice");

                entity.Property(e => e.FStoreIn).HasColumnName("fStoreIN");

                entity.Property(e => e.FStoreOut).HasColumnName("fStoreOut");

                entity.Property(e => e.FSubStoreIn).HasColumnName("fSubStoreIN");

                entity.Property(e => e.FSubStoreOut).HasColumnName("fSubStoreOut");

                entity.Property(e => e.FSupId).HasColumnName("fSupID");

                entity.Property(e => e.FTax2Perc).HasColumnName("fTax2Perc");

                entity.Property(e => e.FTax2Val)
                    .HasColumnType("money")
                    .HasColumnName("fTax2Val");

                entity.Property(e => e.FTaxPerc).HasColumnName("fTaxPerc");

                entity.Property(e => e.FTaxVal)
                    .HasColumnType("money")
                    .HasColumnName("fTaxVal");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.FUserId).HasColumnName("fUserID");

                entity.Property(e => e.InvId).HasColumnName("InvID");

                entity.Property(e => e.JournalId).HasColumnName("JournalID");

                entity.Property(e => e.LomarRp).HasColumnName("LomarRP");

                entity.Property(e => e.ManOrderId).HasColumnName("ManOrderID");

                entity.Property(e => e.NetValue)
                    .HasColumnType("money")
                    .HasComputedColumnSql("((([fNet]-[fDiscVal])+[fTaxVal])-[fTax2Val])", false);

                entity.Property(e => e.NetValueLocal)
                    .HasColumnType("money")
                    .HasComputedColumnSql("([Rate]*((([fNet]-[fDiscVal])+[fTaxVal])-[fTax2Val]))", false);

                entity.Property(e => e.NumberOfPieces)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.OrderId).HasColumnName("OrderID");

                entity.Property(e => e.OrderNo)
                    .IsRequired()
                    .HasMaxLength(15)
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Rate)
                    .HasColumnType("money")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.ReceivInvoiceId).HasColumnName("ReceivInvoiceID");

                entity.Property(e => e.Repairmanid).HasColumnName("repairmanid");

                entity.Property(e => e.SalesmanId).HasColumnName("SalesmanID");

                entity.Property(e => e.ShippingDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.ShippingNumber)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.StatusId).HasColumnName("StatusID");

                entity.Property(e => e.SupplierReceivingNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SupplimentOrderId).HasColumnName("SupplimentOrderID");

                entity.Property(e => e.TransDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.TransferDocId).HasColumnName("TransferDocID");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.Weight)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblTransInHdrinventory>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblTransInHDRInventory");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.CreditId).HasColumnName("CreditID");

                entity.Property(e => e.FCustId).HasColumnName("fCustID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(512)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FDiscPerc).HasColumnName("fDiscPerc");

                entity.Property(e => e.FDiscVal).HasColumnName("fDiscVal");

                entity.Property(e => e.FDuedate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDuedate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FInvValue).HasColumnName("fInvValue");

                entity.Property(e => e.FNet)
                    .HasColumnType("money")
                    .HasColumnName("fNet");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FPostedPrice).HasColumnName("fPostedPrice");

                entity.Property(e => e.FPostedToPrice).HasColumnName("fPostedToPrice");

                entity.Property(e => e.FStoreIn).HasColumnName("fStoreIN");

                entity.Property(e => e.FStoreOut).HasColumnName("fStoreOut");

                entity.Property(e => e.FSubStoreIn).HasColumnName("fSubStoreIN");

                entity.Property(e => e.FSubStoreOut).HasColumnName("fSubStoreOut");

                entity.Property(e => e.FSupId).HasColumnName("fSupID");

                entity.Property(e => e.FTax2Perc).HasColumnName("fTax2Perc");

                entity.Property(e => e.FTax2Val).HasColumnName("fTax2Val");

                entity.Property(e => e.FTaxPerc).HasColumnName("fTaxPerc");

                entity.Property(e => e.FTaxVal).HasColumnName("fTaxVal");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.FUserId).HasColumnName("fUserID");

                entity.Property(e => e.InvId).HasColumnName("InvID");

                entity.Property(e => e.JournalId).HasColumnName("JournalID");

                entity.Property(e => e.LomarRp).HasColumnName("LomarRP");

                entity.Property(e => e.NetValue).HasComputedColumnSql("([fNet] - [fDiscVal] + [fTaxVal] - [fTax2Val])", false);

                entity.Property(e => e.NetValueLocal).HasComputedColumnSql("([Rate] * ([fNet] - [fDiscVal] + [fTaxVal] - [fTax2Val]))", false);

                entity.Property(e => e.OrderId).HasColumnName("OrderID");

                entity.Property(e => e.OrderNo)
                    .IsRequired()
                    .HasMaxLength(15)
                    .HasDefaultValueSql("(0)");

                entity.Property(e => e.ReceivInvoiceId).HasColumnName("ReceivInvoiceID");

                entity.Property(e => e.SupplimentOrderId).HasColumnName("SupplimentOrderID");

                entity.Property(e => e.TransDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.TransferDocId).HasColumnName("TransferDocID");
            });

            modelBuilder.Entity<TblTransOutBom>(entity =>
            {
                entity.HasKey(e => e.Serial);

                entity.ToTable("tblTransOutBom");

                entity.Property(e => e.FQuantity)
                    .HasColumnType("money")
                    .HasColumnName("fQuantity");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");

                entity.HasOne(d => d.BomSerialNavigation)
                    .WithMany(p => p.TblTransOutBoms)
                    .HasForeignKey(d => d.BomSerial)
                    .HasConstraintName("FK_tblTransOutBom_tblTransOutDTL");

                entity.HasOne(d => d.Item)
                    .WithMany(p => p.TblTransOutBoms)
                    .HasForeignKey(d => d.ItemId)
                    .HasConstraintName("FK_tblTransOutBom_tblItems");
            });

            modelBuilder.Entity<TblTransOutDtl>(entity =>
            {
                entity.HasKey(e => e.FId)
                    .HasName("PK_tblTransOutDTL_1");

                entity.ToTable("tblTransOutDTL");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.BatchNo)
                    .IsRequired()
                    .HasMaxLength(12)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CostCenterId).HasColumnName("CostCenterID");

                entity.Property(e => e.CostValue).HasColumnType("money");

                entity.Property(e => e.FDisc).HasColumnName("fDisc");

                entity.Property(e => e.FDiscVal).HasColumnName("fDiscVal");

                entity.Property(e => e.FExpDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fExpDate")
                    .HasDefaultValueSql("('12 / 31 / 2500')");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FItemTax).HasColumnName("fItemTax");

                entity.Property(e => e.FItemTaxValue)
                    .HasColumnName("fItemTaxValue")
                    .HasComputedColumnSql("([fQuantity]*[fItemTax])", false);

                entity.Property(e => e.FLastQuant)
                    .HasColumnName("fLastQuant")
                    .HasComputedColumnSql("([fQuantity]*[frate])", false);

                entity.Property(e => e.FParentItem).HasColumnName("fParentItem");

                entity.Property(e => e.FParentUnit).HasColumnName("fParentUnit");

                entity.Property(e => e.FPrice).HasColumnName("fPrice");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.FRest).HasColumnName("fRest");

                entity.Property(e => e.FRow).HasColumnName("fRow");

                entity.Property(e => e.FTransId).HasColumnName("fTransID");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FUserId).HasColumnName("fUserID");

                entity.Property(e => e.FabricId).HasColumnName("FabricID");

                entity.Property(e => e.FabricName).HasMaxLength(300);

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.FfabricWidthId).HasColumnName("FFabricWidthID");

                entity.Property(e => e.FtatreezOptionId).HasColumnName("FTatreezOptionID");

                entity.Property(e => e.ItemDesc)
                    .IsRequired()
                    .HasMaxLength(1000)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ItemDescAr)
                    .IsRequired()
                    .HasMaxLength(1000)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.LastNewCostRate).HasComputedColumnSql("([LastCostRate]*[frate])", false);

                entity.Property(e => e.Lomardisc).HasColumnName("lomardisc");

                entity.Property(e => e.Manrawmaterial).HasColumnName("manrawmaterial");

                entity.Property(e => e.Manrawmaterialquant).HasColumnName("manrawmaterialquant");

                entity.Property(e => e.ModelDesc)
                    .IsRequired()
                    .HasMaxLength(1000)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ModelId).HasColumnName("ModelID");

                entity.Property(e => e.NewCostRate).HasComputedColumnSql("([CostRate]*[frate])", false);

                entity.Property(e => e.Nomaterialsales).HasColumnName("nomaterialsales");

                entity.Property(e => e.OfferId).HasColumnName("OfferID");

                entity.Property(e => e.Others).HasColumnName("others");

                entity.Property(e => e.QuantityRemain).HasComputedColumnSql("(([fQuantity]-[QuantityUsed])-[QuantityReturned])", false);

                entity.Property(e => e.Remain).HasComputedColumnSql("([fQuantity]-[Previous])", false);

                entity.Property(e => e.RepairInvoiceOrder).HasColumnName("repairInvoiceOrder");

                entity.Property(e => e.Repairmainprice).HasColumnName("repairmainprice");

                entity.Property(e => e.Returnquantity).HasColumnName("returnquantity");

                entity.Property(e => e.TaskedBefore).HasDefaultValueSql("((0))");

                entity.Property(e => e.ThobeDescription)
                    .IsRequired()
                    .HasMaxLength(4000)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Websize)
                    .HasColumnName("websize")
                    .HasDefaultValueSql("((0))");

                entity.HasOne(d => d.FItem)
                    .WithMany(p => p.TblTransOutDtls)
                    .HasForeignKey(d => d.FItemId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblTransOutDTL_tblItems");

                entity.HasOne(d => d.FTrans)
                    .WithMany(p => p.TblTransOutDtls)
                    .HasForeignKey(d => d.FTransId)
                    .HasConstraintName("FK_tblTransOutDTL_tblTransOutHDR");
            });

            modelBuilder.Entity<TblTransOutDtlemployee>(entity =>
            {
                entity.ToTable("tblTransOutDTLEmployees");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.CompanyId).HasColumnName("CompanyID");

                entity.Property(e => e.CoverallSize)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DeliveredDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DeliveryId).HasColumnName("DeliveryID");

                entity.Property(e => e.EmployeeId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("EmployeeID")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.JacketSize)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Note)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.PantSize)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.PrintedName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ShirtSize)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.TransId).HasColumnName("TransID");

                entity.Property(e => e.VestSize)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<TblTransOutDtlemployeesDelivered>(entity =>
            {
                entity.ToTable("tblTransOutDTLEmployeesDelivered");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.CompanyId).HasColumnName("CompanyID");

                entity.Property(e => e.DeliveredDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DeliveryId).HasColumnName("DeliveryID");

                entity.Property(e => e.DeliveryNote)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EmployeeId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("EmployeeID")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.TransId).HasColumnName("TransID");
            });

            modelBuilder.Entity<TblTransOutDtlmodelTypeDtl>(entity =>
            {
                entity.ToTable("tblTransOutDTLModelTypeDTL");

                entity.Property(e => e.ModelTypeDtlid).HasColumnName("ModelTypeDTLId");

                entity.HasOne(d => d.ModelTypeDtl)
                    .WithMany(p => p.TblTransOutDtlmodelTypeDtls)
                    .HasForeignKey(d => d.ModelTypeDtlid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblTransOutDTLModelTypeDTL_tblTransOutDTLModelTypeDTL");

                entity.HasOne(d => d.TransDtl)
                    .WithMany(p => p.TblTransOutDtlmodelTypeDtls)
                    .HasForeignKey(d => d.TransDtlId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblTransOutDTLModelTypeDTL_tblTransOutDTL");
            });

            modelBuilder.Entity<TblTransOutHdr>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblTransOutHDR");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.AccountNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.AgentId).HasColumnName("AgentID");

                entity.Property(e => e.Brand)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Brovaid)
                    .HasColumnName("brovaid")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CaptainName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CarId).HasColumnName("CarID");

                entity.Property(e => e.CashId).HasColumnName("CashID");

                entity.Property(e => e.CityId).HasColumnName("CityID");

                entity.Property(e => e.Color)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CompanyId).HasColumnName("CompanyID");

                entity.Property(e => e.CostCenterId).HasColumnName("CostCenterID");

                entity.Property(e => e.CustRequest)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DateOut)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DeliveryPlace)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DeliveryServiceId).HasColumnName("DeliveryServiceID");

                entity.Property(e => e.DeliveryServiceValue).HasColumnType("decimal(19, 4)");

                entity.Property(e => e.DeliveryTerms)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DeliveryTime)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DemandSectionId).HasColumnName("DemandSectionID");

                entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");

                entity.Property(e => e.DiscountItem)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EmpId).HasColumnName("EmpID");

                entity.Property(e => e.ExpectedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FBranchIdinvoice).HasColumnName("fBranchIDInvoice");

                entity.Property(e => e.FCommerceTax).HasColumnName("fCommerceTax");

                entity.Property(e => e.FCustId).HasColumnName("fCustID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FDeleted).HasColumnName("fDeleted");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(512)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FEngDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fEngDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FInvValue).HasColumnName("fInvValue");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FPostedOrder).HasColumnName("fPostedOrder");

                entity.Property(e => e.FPriceType).HasColumnName("fPriceType");

                entity.Property(e => e.FStoreIn).HasColumnName("fStoreIN");

                entity.Property(e => e.FStoreOut).HasColumnName("fStoreOut");

                entity.Property(e => e.FSubStoreIn).HasColumnName("fSubStoreIN");

                entity.Property(e => e.FSubStoreOut).HasColumnName("fSubStoreOut");

                entity.Property(e => e.FSupId).HasColumnName("fSupID");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.FUserId).HasColumnName("fUserID");

                entity.Property(e => e.FValue).HasColumnName("fValue");

                entity.Property(e => e.FYear)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fYear")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.HoldingId).HasColumnName("HoldingID");

                entity.Property(e => e.InvoiceBankName)
                    .IsRequired()
                    .HasColumnType("text")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.InvoiceDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.InvoiceDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.InvoiceId).HasColumnName("InvoiceID");

                entity.Property(e => e.IssueNumber)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ItemFid).HasDefaultValueSql("((0))");

                entity.Property(e => e.ItemOfferId).HasColumnName("ItemOfferID");

                entity.Property(e => e.JobOrderId).HasColumnName("JobOrderID");

                entity.Property(e => e.JournalId).HasColumnName("JournalID");

                entity.Property(e => e.KmIn)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("KmIN")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.LaundryServiceValue).HasColumnType("decimal(19, 4)");

                entity.Property(e => e.LicenceNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.LomarRp).HasColumnName("LomarRP");

                entity.Property(e => e.ManOrderId).HasColumnName("ManOrderID");

                entity.Property(e => e.ManOrderTypeId).HasColumnName("ManOrderTypeID");

                entity.Property(e => e.ManStatusId)
                    .HasColumnName("manStatusID")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.Manbranch).HasColumnName("manbranch");

                entity.Property(e => e.Manrepairout).HasColumnName("manrepairout");

                entity.Property(e => e.Model)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.MotorNo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.OfferId).HasColumnName("OfferID");

                entity.Property(e => e.PaymentType)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.PlateNumber)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.PostedDate).HasColumnType("datetime");

                entity.Property(e => e.PrePaidId).HasColumnName("PrePaidID");

                entity.Property(e => e.ProductionOperationsTypeId).HasColumnName("ProductionOperationsTypeID");

                entity.Property(e => e.ProfitValue).HasComputedColumnSql("(((([fInvValue]-[LabourCost])-[MaterialCost])-[CaptainComm])-[SubContractor])", false);

                entity.Property(e => e.ReasonId).HasColumnName("ReasonID");

                entity.Property(e => e.Repairdelivery).HasColumnName("repairdelivery");

                entity.Property(e => e.Repairjoborderid).HasColumnName("repairjoborderid");

                entity.Property(e => e.Repairstatus).HasColumnName("repairstatus");

                entity.Property(e => e.RequestedDeliveryDate).HasColumnType("datetime");

                entity.Property(e => e.ServiceId).HasColumnName("ServiceID");

                entity.Property(e => e.SizeManId).HasColumnName("SizeManID");

                entity.Property(e => e.SpecialOfferId).HasColumnName("SpecialOfferID");

                entity.Property(e => e.SponserId).HasColumnName("SponserID");

                entity.Property(e => e.StatusId).HasColumnName("StatusID");

                entity.Property(e => e.TimeIn)
                    .HasColumnType("datetime")
                    .HasColumnName("TimeIN")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.TimeOut)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.TransDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.TransIssuCode)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.TransIssuDate1)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.TransIssuDate2)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.TypeId).HasColumnName("TypeID");

                entity.Property(e => e.UserDocId).HasColumnName("UserDocID");

                entity.Property(e => e.ValidUntil)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Vin)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.FCust)
                    .WithMany(p => p.TblTransOutHdrs)
                    .HasForeignKey(d => d.FCustId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblTransOutHDR_fCustID");

                entity.HasOne(d => d.Holding)
                    .WithMany(p => p.TblTransOutHdrs)
                    .HasForeignKey(d => d.HoldingId)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<TblTransOutHdrlog>(entity =>
            {
                entity.ToTable("tblTransOutHDRLog");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.FId).HasColumnName("fID");
            });

            modelBuilder.Entity<TblTransOutMan>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblTransOutMan");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(512)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FExpDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fExpDate")
                    .HasDefaultValueSql("('12 / 31 / 2500')");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FTransDtlId).HasColumnName("fTransDtlID");

                entity.Property(e => e.FValue).HasColumnName("fValue");

                entity.Property(e => e.FValueInvoice).HasColumnName("fValueInvoice");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.PropertyId).HasColumnName("PropertyID");

                entity.HasOne(d => d.FTransDtl)
                    .WithMany(p => p.TblTransOutMen)
                    .HasForeignKey(d => d.FTransDtlId)
                    .HasConstraintName("FK_tblTransOutMan_tblTransOutHDR");

                entity.HasOne(d => d.Property)
                    .WithMany(p => p.TblTransOutMen)
                    .HasForeignKey(d => d.PropertyId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblTransOutMan_manItemProperty");
            });

            modelBuilder.Entity<TblTransOutManProfile>(entity =>
            {
                entity.ToTable("tblTransOutManProfiles");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.ProfileName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.TransId).HasColumnName("TransID");
            });

            modelBuilder.Entity<TblTransReturnDtl>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblTransReturnDTL");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.TransId).HasColumnName("TransID");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");

                entity.HasOne(d => d.Feature)
                    .WithMany(p => p.TblTransReturnDtls)
                    .HasForeignKey(d => d.FeatureId)
                    .HasConstraintName("FK_tblTransReturnDTL_ImFeature");

                entity.HasOne(d => d.Item)
                    .WithMany(p => p.TblTransReturnDtls)
                    .HasForeignKey(d => d.ItemId)
                    .HasConstraintName("FK_tblTransReturnDTL_tblItems");

                entity.HasOne(d => d.Trans)
                    .WithMany(p => p.TblTransReturnDtls)
                    .HasForeignKey(d => d.TransId)
                    .HasConstraintName("FK_tblTransReturnDTL_tblTransReturnHDR");

                entity.HasOne(d => d.Unit)
                    .WithMany(p => p.TblTransReturnDtls)
                    .HasForeignKey(d => d.UnitId)
                    .HasConstraintName("FK_tblTransReturnDTL_tblSlsUnits");
            });

            modelBuilder.Entity<TblTransReturnDtlCosting>(entity =>
            {
                entity.HasKey(e => new { e.FTransId, e.TransInid, e.StoreId, e.FItemId, e.FExpDate, e.FeatureId });

                entity.ToTable("tblTransReturnDtlCosting");

                entity.Property(e => e.FTransId).HasColumnName("fTransID");

                entity.Property(e => e.TransInid).HasColumnName("TransINID");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FExpDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fExpDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.FLastQuantity)
                    .HasColumnName("fLastQuantity")
                    .HasComputedColumnSql("([Quantity]*[Rate])", false);

                entity.Property(e => e.TotalCost).HasComment("الكمية في التكلفة");

                entity.HasOne(d => d.FTrans)
                    .WithMany(p => p.TblTransReturnDtlCostings)
                    .HasForeignKey(d => d.FTransId)
                    .HasConstraintName("FK_tblTransReturnDtlCosting_tblTransReturnHDR");
            });

            modelBuilder.Entity<TblTransReturnHdr>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblTransReturnHDR");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.BranchId).HasColumnName("BranchID");

                entity.Property(e => e.CashId).HasColumnName("CashID");

                entity.Property(e => e.CustomerId).HasColumnName("CustomerID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.JournalId).HasColumnName("JournalID");

                entity.Property(e => e.ReturnTypeId).HasColumnName("ReturnTypeID");

                entity.Property(e => e.StoreIn).HasColumnName("StoreIN");

                entity.Property(e => e.SubStoreIn).HasColumnName("SubStoreIN");

                entity.Property(e => e.TransDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<TblTransferDtl>(entity =>
            {
                entity.HasKey(e => e.InvoiceOrder);

                entity.ToTable("tblTransferDTL");

                entity.HasIndex(e => e.FItemId, "IX_tblTransferDTL_fItemID");

                entity.HasIndex(e => e.FTransId, "IX_tblTransferDTL_fTransID");

                entity.Property(e => e.AnotherUnit)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.BatchNo)
                    .IsRequired()
                    .HasMaxLength(12)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Damagepercent).HasColumnName("damagepercent");

                entity.Property(e => e.FDisc).HasColumnName("fDisc");

                entity.Property(e => e.FExpDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fExpDate")
                    .HasDefaultValueSql("('12 / 31 / 2500')");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FItemTax).HasColumnName("fItemTax");

                entity.Property(e => e.FLastQuant)
                    .HasColumnName("fLastQuant")
                    .HasComputedColumnSql("([fQuantity] * [fRate])", false);

                entity.Property(e => e.FLastRemain)
                    .HasColumnName("fLastRemain")
                    .HasComputedColumnSql("(([fQuantity] - [Previous]) * [fRate])", false);

                entity.Property(e => e.FPrice).HasColumnName("fPrice");

                entity.Property(e => e.FPriceRent).HasColumnName("fPriceRent");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.FTransId).HasColumnName("fTransID");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FUserId).HasColumnName("fUserID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.NewCostRateIn).HasComputedColumnSql("([CostRateIn] * [fRate])", false);

                entity.Property(e => e.NewCostRateOut).HasComputedColumnSql("([CostRateOut] * [fRate])", false);

                entity.Property(e => e.Previous).HasComment("السابق");

                entity.Property(e => e.Remain)
                    .HasComputedColumnSql("([fQuantity] - [Previous])", false)
                    .HasComment("الحالي");

                entity.Property(e => e.RemainReturned)
                    .HasComputedColumnSql("([fQuantity] - [PreviousReturned])", false)
                    .HasComment("الحالي");

                entity.Property(e => e.RentItemStatusId).HasColumnName("RentItemStatusID");

                entity.HasOne(d => d.FItem)
                    .WithMany(p => p.TblTransferDtls)
                    .HasForeignKey(d => d.FItemId)
                    .HasConstraintName("FK_tblTransferDTL_tblItems");

                entity.HasOne(d => d.FTrans)
                    .WithMany(p => p.TblTransferDtls)
                    .HasForeignKey(d => d.FTransId)
                    .HasConstraintName("FK_tblTransferDTL_tblTransferHDR");

                entity.HasOne(d => d.FUnit)
                    .WithMany(p => p.TblTransferDtls)
                    .HasForeignKey(d => d.FUnitId)
                    .HasConstraintName("FK_tblTransferDTL_tblSlsUnits");

                entity.HasOne(d => d.Feature)
                    .WithMany(p => p.TblTransferDtls)
                    .HasForeignKey(d => d.FeatureId)
                    .HasConstraintName("FK_tblTransferDTL_ImFeature");
            });

            modelBuilder.Entity<TblTransferHdr>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblTransferHDR");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.ClosingReason)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ContractId).HasColumnName("ContractID");

                entity.Property(e => e.ContractNumber)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.CostingCenterId).HasColumnName("CostingCenterID");

                entity.Property(e => e.CustomerId).HasColumnName("CustomerID");

                entity.Property(e => e.DocReceiveId).HasColumnName("DocReceiveID");

                entity.Property(e => e.DocTransferId).HasColumnName("DocTransferID");

                entity.Property(e => e.FCommercePerc).HasColumnName("fCommercePerc");

                entity.Property(e => e.FCommerceTax).HasColumnName("fCommerceTax");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("fDesc")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FDiscVal).HasColumnName("fDiscVal");

                entity.Property(e => e.FDiscount).HasColumnName("fDiscount");

                entity.Property(e => e.FInvValue).HasColumnName("fInvValue");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FReserved).HasColumnName("fReserved");

                entity.Property(e => e.FStoreIn).HasColumnName("fStoreIN");

                entity.Property(e => e.FStoreOut).HasColumnName("fStoreOut");

                entity.Property(e => e.FSubStoreIn).HasColumnName("fSubStoreIN");

                entity.Property(e => e.FSubStoreOut).HasColumnName("fSubStoreOut");

                entity.Property(e => e.FTax).HasColumnName("fTax");

                entity.Property(e => e.FTaxVal).HasColumnName("fTaxVal");

                entity.Property(e => e.FTotal).HasColumnName("fTotal");

                entity.Property(e => e.FUserId).HasColumnName("fUserID");

                entity.Property(e => e.FromDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.JournalId).HasColumnName("JournalID");

                entity.Property(e => e.LastInvoicedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.LomarRp).HasColumnName("LomarRP");

                entity.Property(e => e.ManOrderId).HasColumnName("manOrderID");

                entity.Property(e => e.Manrepid).HasColumnName("manrepid");

                entity.Property(e => e.PaymentAccountId).HasColumnName("PaymentAccountID");

                entity.Property(e => e.ReasonId).HasColumnName("ReasonID");

                entity.Property(e => e.RentStatusId).HasColumnName("RentStatusID");

                entity.Property(e => e.RequestNo).HasColumnName("RequestNO");

                entity.Property(e => e.Returnid).HasColumnName("returnid");

                entity.Property(e => e.SalesmanId).HasColumnName("SalesmanID");

                entity.Property(e => e.StatusId)
                    .HasColumnName("StatusID")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.ToDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.TransDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Transrepairstatus).HasColumnName("transrepairstatus");

                entity.Property(e => e.TypeId).HasColumnName("TypeID");
            });

            modelBuilder.Entity<TblTrialBlnc>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblTrialBlnc");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FAccId).HasColumnName("fAccID");

                entity.Property(e => e.FAccName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fAccName");

                entity.Property(e => e.FCredit)
                    .HasColumnType("money")
                    .HasColumnName("fCredit");

                entity.Property(e => e.FDebit)
                    .HasColumnType("money")
                    .HasColumnName("fDebit");

                entity.Property(e => e.FDocId)
                    .IsRequired()
                    .HasMaxLength(300)
                    .HasColumnName("fDocID")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.FValue)
                    .HasColumnType("money")
                    .HasColumnName("fValue");
            });

            modelBuilder.Entity<TblZarzoorOption>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblZarzoorOptions");

                entity.Property(e => e.FId)
                    .ValueGeneratedNever()
                    .HasColumnName("fID");

                entity.Property(e => e.DescOption).HasMaxLength(200);

                entity.Property(e => e.Link)
                    .HasMaxLength(50)
                    .HasColumnName("link");

                entity.Property(e => e.Options).HasMaxLength(50);

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue).HasMaxLength(50);
            });

            modelBuilder.Entity<Tblbranchstoresetting>(entity =>
            {
                entity.ToTable("TBLBRANCHSTORESETTING");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Branchid).HasColumnName("BRANCHID");

                entity.Property(e => e.Cashid).HasColumnName("CASHID");

                entity.Property(e => e.Ccid).HasColumnName("CCID");

                entity.Property(e => e.Cobonaccount).HasColumnName("COBONACCOUNT");

                entity.Property(e => e.Customeraccount).HasColumnName("CUSTOMERACCOUNT");

                entity.Property(e => e.Customsid).HasColumnName("CUSTOMSID");

                entity.Property(e => e.Customssid).HasColumnName("CUSTOMSSID");

                entity.Property(e => e.Discountaccount).HasColumnName("DISCOUNTACCOUNT");

                entity.Property(e => e.Kadilogin).HasColumnName("KADILOGIN");

                entity.Property(e => e.Manbranchline).HasColumnName("MANBRANCHLINE");

                entity.Property(e => e.Manbranchsstore).HasColumnName("MANBRANCHSSTORE");

                entity.Property(e => e.Manbranchstore).HasColumnName("MANBRANCHSTORE");

                entity.Property(e => e.Manfactoryline).HasColumnName("MANFACTORYLINE");

                entity.Property(e => e.Manfactoryoperationsstore).HasColumnName("MANFACTORYOPERATIONSSTORE");

                entity.Property(e => e.Manfactoryoperationstore).HasColumnName("MANFACTORYOPERATIONSTORE");

                entity.Property(e => e.Manfactorysstore).HasColumnName("MANFACTORYSSTORE");

                entity.Property(e => e.Manfactorystore).HasColumnName("MANFACTORYSTORE");

                entity.Property(e => e.Outmaterial).HasColumnName("outmaterial");

                entity.Property(e => e.Readymadesid).HasColumnName("READYMADESID");

                entity.Property(e => e.Readymadessid).HasColumnName("READYMADESSID");

                entity.Property(e => e.Repairaccount).HasColumnName("REPAIRACCOUNT");

                entity.Property(e => e.Repairacostaccount).HasColumnName("REPAIRACOSTACCOUNT");

                entity.Property(e => e.Repairdiscountaccount).HasColumnName("REPAIRDISCOUNTACCOUNT");

                entity.Property(e => e.Repairsid).HasColumnName("REPAIRSID");

                entity.Property(e => e.Repairssid).HasColumnName("REPAIRSSID");

                entity.Property(e => e.Returnaccount).HasColumnName("RETURNACCOUNT");

                entity.Property(e => e.Returnreadyaccount).HasColumnName("RETURNREADYACCOUNT");

                entity.Property(e => e.Returnsid).HasColumnName("RETURNSID");

                entity.Property(e => e.Returnssid).HasColumnName("RETURNSSID");

                entity.Property(e => e.Saleacostaccount).HasColumnName("SALEACOSTACCOUNT");

                entity.Property(e => e.Salesaccount).HasColumnName("SALESACCOUNT");

                entity.Property(e => e.Showroomsid).HasColumnName("SHOWROOMSID");

                entity.Property(e => e.Showroomssid).HasColumnName("SHOWROOMSSID");

                entity.Property(e => e.Storecustomaccount).HasColumnName("STORECUSTOMACCOUNT");

                entity.Property(e => e.Storereadymadeaccount).HasColumnName("STOREREADYMADEACCOUNT");

                entity.Property(e => e.Storerepairaccount).HasColumnName("STOREREPAIRACCOUNT");

                entity.Property(e => e.Usermail)
                    .HasMaxLength(100)
                    .HasColumnName("USERMAIL");

                entity.Property(e => e.Usermailname)
                    .HasMaxLength(100)
                    .HasColumnName("USERMAILNAME");
            });

            modelBuilder.Entity<Tblcopy>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("tblcopy");

                entity.Property(e => e.FId).HasColumnName("fId");

                entity.Property(e => e.Fname)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.FnameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.InvId).HasColumnName("InvID");
            });

            modelBuilder.Entity<Tblgrouphdr>(entity =>
            {
                entity.HasKey(e => e.Groupid);

                entity.ToTable("TBLGROUPHDRS");

                entity.Property(e => e.Groupid).HasColumnName("GROUPID");

                entity.Property(e => e.Decription)
                    .HasMaxLength(50)
                    .HasColumnName("DECRIPTION");

                entity.Property(e => e.Descriptionarabic)
                    .HasMaxLength(50)
                    .HasColumnName("DESCRIPTIONARABIC");

                entity.Property(e => e.Groupname)
                    .HasMaxLength(50)
                    .HasColumnName("GROUPNAME");

                entity.Property(e => e.Groupnamearabic)
                    .HasMaxLength(50)
                    .HasColumnName("GROUPNAMEARABIC");
            });

            modelBuilder.Entity<Tblgrouppermission>(entity =>
            {
                entity.HasKey(e => e.Grouppermissionid);

                entity.ToTable("TBLGROUPPERMISSION");

                entity.Property(e => e.Grouppermissionid).HasColumnName("GROUPPERMISSIONID");

                entity.Property(e => e.Groupid).HasColumnName("GROUPID");

                entity.Property(e => e.Permissionid).HasColumnName("PERMISSIONID");
            });

            modelBuilder.Entity<Tblmail>(entity =>
            {
                entity.ToTable("tblmail");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.Mailbody).HasColumnName("mailbody");

                entity.Property(e => e.Mailcc)
                    .HasMaxLength(500)
                    .HasColumnName("mailcc");

                entity.Property(e => e.Mailfrom)
                    .HasMaxLength(100)
                    .HasColumnName("mailfrom");

                entity.Property(e => e.Mailname)
                    .HasMaxLength(100)
                    .HasColumnName("mailname");

                entity.Property(e => e.Mailto)
                    .HasMaxLength(300)
                    .HasColumnName("mailto");

                entity.Property(e => e.Mailuser).HasColumnName("mailuser");

                entity.Property(e => e.Status).HasColumnName("status");

                entity.Property(e => e.Subject).HasMaxLength(300);
            });

            modelBuilder.Entity<Tbloldthobe>(entity =>
            {
                entity.HasKey(e => e.Fid);

                entity.ToTable("TBLOLDTHOBE");

                entity.Property(e => e.Fid).HasColumnName("fid");

                entity.Property(e => e.Countold).HasColumnName("countold");
            });

            modelBuilder.Entity<Tbloldthobe1>(entity =>
            {
                entity.ToTable("TBLOLDTHOBES");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Countold).HasColumnName("COUNTOLD");

                entity.Property(e => e.FId).HasColumnName("fID");
            });

            modelBuilder.Entity<Tblpagesfield>(entity =>
            {
                entity.ToTable("TBLPAGESFIELD");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Headid)
                    .HasColumnName("HEADID")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.Radlabelnamecode)
                    .HasMaxLength(255)
                    .HasColumnName("RADLABELNAMECODE");

                entity.Property(e => e.Status)
                    .HasColumnName("STATUS")
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.Textname)
                    .HasMaxLength(255)
                    .HasColumnName("TEXTNAME")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Textnamea)
                    .HasMaxLength(255)
                    .HasColumnName("TEXTNAMEA")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Textnamecode)
                    .HasMaxLength(255)
                    .HasColumnName("TEXTNAMECODE")
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Typeobject)
                    .HasMaxLength(255)
                    .HasColumnName("TYPEOBJECT")
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<Tblpermission>(entity =>
            {
                entity.HasKey(e => e.Permissionid);

                entity.ToTable("TBLPERMISSION");

                entity.Property(e => e.Permissionid).HasColumnName("PERMISSIONID");

                entity.Property(e => e.Description)
                    .HasMaxLength(50)
                    .HasColumnName("DESCRIPTION");

                entity.Property(e => e.Headid).HasColumnName("HEADID");

                entity.Property(e => e.Permissionname)
                    .HasMaxLength(50)
                    .HasColumnName("PERMISSIONNAME");

                entity.Property(e => e.Statusid).HasColumnName("STATUSID");
            });

            modelBuilder.Entity<Tblpermissionhead>(entity =>
            {
                entity.HasKey(e => e.Headid);

                entity.ToTable("TBLPERMISSIONHEAD");

                entity.Property(e => e.Headid)
                    .ValueGeneratedNever()
                    .HasColumnName("HEADID");

                entity.Property(e => e.Headname)
                    .HasMaxLength(200)
                    .HasColumnName("HEADNAME");

                entity.Property(e => e.Headnamea)
                    .HasMaxLength(200)
                    .HasColumnName("HEADNAMEA");

                entity.Property(e => e.Headparentid).HasColumnName("HEADPARENTID");

                entity.Property(e => e.Headurl)
                    .HasMaxLength(200)
                    .HasColumnName("HEADURL");

                entity.Property(e => e.Sname).HasMaxLength(50);

                entity.Property(e => e.Statusid)
                    .HasColumnName("STATUSID")
                    .HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<Tblpermissionpagedtl>(entity =>
            {
                entity.HasKey(e => e.Dtlid);

                entity.ToTable("TBLPERMISSIONPAGEDTL");

                entity.Property(e => e.Dtlid).HasColumnName("DTLID");

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.Property(e => e.Tblpagesfieldid).HasColumnName("TBLPAGESFIELDID");

                entity.Property(e => e.Tblpermissionheadid).HasColumnName("TBLPERMISSIONHEADID");
            });

            modelBuilder.Entity<Tbluser>(entity =>
            {
                entity.HasKey(e => e.Userid);

                entity.ToTable("TBLUSERS");

                entity.Property(e => e.Userid).HasColumnName("USERID");

                entity.Property(e => e.BranchId).HasColumnName("BranchID");

                entity.Property(e => e.CommissionPercent)
                    .HasColumnType("decimal(18, 2)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DiscountValue)
                    .HasColumnType("decimal(18, 2)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");

                entity.Property(e => e.FullName).HasMaxLength(100);

                entity.Property(e => e.Groupid).HasColumnName("GROUPID");

                entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

                entity.Property(e => e.Kadiid).HasColumnName("KADIID");

                entity.Property(e => e.Lang).HasDefaultValueSql("((0))");

                entity.Property(e => e.Lastlogintime)
                    .HasColumnType("datetime")
                    .HasColumnName("LASTLOGINTIME");

                entity.Property(e => e.Password)
                    .HasMaxLength(50)
                    .HasColumnName("PASSWORD");

                entity.Property(e => e.Statusid).HasColumnName("STATUSID");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.Userdiscount).HasColumnName("USERDISCOUNT");

                entity.Property(e => e.Username)
                    .HasMaxLength(50)
                    .HasColumnName("USERNAME");

                entity.Property(e => e.Userprepaid).HasColumnName("USERPREPAID");
            });

            modelBuilder.Entity<ThobeAccessory>(entity =>
            {
                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");
            });

            modelBuilder.Entity<ThobeComponent>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Cost).HasColumnType("decimal(19, 4)");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ThobeLengthLevelType>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.XmlValue)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<ThobeLogo>(entity =>
            {
                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");
            });

            modelBuilder.Entity<ThobeModelOption>(entity =>
            {
                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Link)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");
            });

            modelBuilder.Entity<ThobeSize>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.DoubleWidth).HasColumnType("decimal(19, 2)");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.NormalWidth).HasColumnType("decimal(19, 2)");
            });

            modelBuilder.Entity<TotalSalesReturn>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("TotalSalesReturn");

                entity.Property(e => e.Colect).HasColumnName("colect");

                entity.Property(e => e.Cust).HasColumnName("cust");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FPlayer).HasColumnName("fPlayer");

                entity.Property(e => e.Ret).HasColumnName("ret");
            });

            modelBuilder.Entity<UniformProductionWorkersOrder>(entity =>
            {
                entity.HasKey(e => e.TransId);

                entity.ToTable("UniformProductionWorkersOrder");

                entity.Property(e => e.TransId)
                    .ValueGeneratedNever()
                    .HasColumnName("TransID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.OrderDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.PostedDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<UniformProductionWorkersOrderDtl>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("UniformProductionWorkersOrderDtl");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ItemProducedId).HasColumnName("ItemProducedID");

                entity.Property(e => e.TransId).HasColumnName("TransID");

                entity.Property(e => e.WorkerId).HasColumnName("WorkerID");
            });

            modelBuilder.Entity<UnitsConversion>(entity =>
            {
                entity.ToTable("UnitsConversion");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ConversionRate).HasColumnType("decimal(19, 4)");
            });

            modelBuilder.Entity<UserBankAccount>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.BanckAccountId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("BanckAccountID");

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<UserBranch>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.BranchId).HasColumnName("BranchID");

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<UserCash>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("UserCash");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.CashId).HasColumnName("CashID");

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<UserPrivilege>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.PageId).HasColumnName("PageID");

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<UserStore>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.UserId).HasColumnName("UserID");
            });

            modelBuilder.Entity<Useritemgroup>(entity =>
            {
                entity.HasKey(e => e.UigId);

                entity.ToTable("USERITEMGROUP");

                entity.Property(e => e.UigId).HasColumnName("UIG_ID");

                entity.Property(e => e.CostAccountId)
                    .HasColumnName("CostAccountID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CustomerAccountId)
                    .HasColumnName("CustomerAccountID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DeliveryMessage).HasMaxLength(500);

                entity.Property(e => e.DiscountAccountId)
                    .HasColumnName("DiscountAccountID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.RepairAccouuntId)
                    .HasColumnName("RepairAccouuntID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.RepairCcostAccountId)
                    .HasColumnName("RepairCcostAccountID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.RepairDiscountAccountId)
                    .HasColumnName("RepairDiscountAccountID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ReturnAccountId)
                    .HasColumnName("ReturnAccountID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.SalesAccountId)
                    .HasColumnName("SalesAccountID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.UigImgM)
                    .HasMaxLength(50)
                    .HasColumnName("UIG_IMG_M");

                entity.Property(e => e.UigImgS)
                    .HasMaxLength(50)
                    .HasColumnName("UIG_IMG_S");

                entity.Property(e => e.UigName)
                    .HasMaxLength(50)
                    .HasColumnName("UIG_NAME");

                entity.Property(e => e.UigSms)
                    .HasMaxLength(50)
                    .HasColumnName("UIG_SMS");

                entity.Property(e => e.UigSmsActiv).HasColumnName("UIG_SMS_ACTIV");

                entity.Property(e => e.UigSmsAd)
                    .HasMaxLength(50)
                    .HasColumnName("UIG_SMS_AD");

                entity.Property(e => e.UigSmsDtl)
                    .HasMaxLength(400)
                    .HasColumnName("UIG_SMS_DTL");

                entity.Property(e => e.VataccountId)
                    .HasColumnName("VATAccountID")
                    .HasDefaultValueSql("((0))");
            });

            modelBuilder.Entity<Useritemgroupbranch>(entity =>
            {
                entity.HasKey(e => e.UigbId);

                entity.ToTable("USERITEMGROUPBRANCH");

                entity.Property(e => e.UigbId).HasColumnName("UIGB_ID");

                entity.Property(e => e.UigbBranchid).HasColumnName("UIGB_BRANCHID");

                entity.Property(e => e.UigbUigid).HasColumnName("UIGB_UIGID");
            });

            modelBuilder.Entity<Useritemgroupdtl>(entity =>
            {
                entity.HasKey(e => e.UigdId);

                entity.ToTable("USERITEMGROUPDTL");

                entity.Property(e => e.UigdId)
                    .ValueGeneratedNever()
                    .HasColumnName("UIGD_ID");

                entity.Property(e => e.UgidItemgroup).HasColumnName("UGID_ITEMGROUP");

                entity.Property(e => e.UgidStatus).HasColumnName("UGID_STATUS");

                entity.Property(e => e.UigdUigId).HasColumnName("UIGD_UIG_ID");
            });

            modelBuilder.Entity<UsersBranch>(entity =>
            {
                entity.HasKey(e => e.FId);

                entity.ToTable("UsersBranch");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.Active).HasColumnName("active");

                entity.Property(e => e.Branchid).HasColumnName("branchid");

                entity.Property(e => e.Userid).HasColumnName("userid");
            });

            modelBuilder.Entity<VDistCompareSupperV>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vDistCompareSupperV");

                entity.Property(e => e.ActQntysUm).HasColumnName("ActQntysUM");

                entity.Property(e => e.EmpId).HasColumnName("empID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FYear).HasColumnName("fYear");

                entity.Property(e => e.ItemId).HasColumnName("itemID");

                entity.Property(e => e.ItemName).HasMaxLength(255);

                entity.Property(e => e.ItemNameA).HasMaxLength(100);

                entity.Property(e => e.Period).HasColumnName("period");

                entity.Property(e => e.PlnPrice).HasColumnName("plnPrice");

                entity.Property(e => e.PlnQuentity).HasColumnName("plnQuentity");

                entity.Property(e => e.SupervisorId).HasColumnName("supervisorID");

                entity.Property(e => e.SupperVname)
                    .HasMaxLength(50)
                    .HasColumnName("SupperVName");

                entity.Property(e => e.SupperVnameA)
                    .HasMaxLength(50)
                    .HasColumnName("SupperVNameA");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");

                entity.Property(e => e.UnitName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.UnitNameA)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<VDstActual>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vDstActual");

                entity.Property(e => e.ActPriceSum).HasColumnType("money");

                entity.Property(e => e.ActQntysUm).HasColumnName("ActQntysUM");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FItemCode).HasColumnName("fItemCode");

                entity.Property(e => e.FPlayer).HasColumnName("fPlayer");

                entity.Property(e => e.FTypeId).HasColumnName("fTypeID");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");
            });

            modelBuilder.Entity<VDstCompareCust>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vDstCompareCust");

                entity.Property(e => e.ActQntysUm).HasColumnName("ActQntysUM");

                entity.Property(e => e.CustTypeName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.CustTypeNameA)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FYear).HasColumnName("fYear");

                entity.Property(e => e.ItemId).HasColumnName("itemID");

                entity.Property(e => e.ItemName).HasMaxLength(255);

                entity.Property(e => e.ItemNameA).HasMaxLength(100);

                entity.Property(e => e.ItemValue).HasColumnName("itemValue");

                entity.Property(e => e.Period).HasColumnName("period");

                entity.Property(e => e.PlanId).HasColumnName("PlanID");

                entity.Property(e => e.Quantity).HasColumnName("quantity");

                entity.Property(e => e.SlsCustTypeId).HasColumnName("slsCustTypeID");

                entity.Property(e => e.UnitId).HasColumnName("unitID");

                entity.Property(e => e.UnitName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.UnitNameA)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<VDstPlan>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vDstPlan");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FYear).HasColumnName("fYear");

                entity.Property(e => e.ItemId).HasColumnName("itemID");

                entity.Property(e => e.ItemValue).HasColumnName("itemValue");

                entity.Property(e => e.Period).HasColumnName("period");

                entity.Property(e => e.Quantity).HasColumnName("quantity");

                entity.Property(e => e.SlsCustTypeId).HasColumnName("slsCustTypeID");

                entity.Property(e => e.UnitId).HasColumnName("unitID");
            });

            modelBuilder.Entity<VDstPlanSl>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vDstPlanSls");

                entity.Property(e => e.EmpId).HasColumnName("empID");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FYear).HasColumnName("fYear");

                entity.Property(e => e.ItemId).HasColumnName("itemID");

                entity.Property(e => e.ItemValue).HasColumnName("itemValue");

                entity.Property(e => e.Period).HasColumnName("period");

                entity.Property(e => e.Quantity).HasColumnName("quantity");

                entity.Property(e => e.SupervisorId).HasColumnName("supervisorID");

                entity.Property(e => e.UnitId).HasColumnName("unitID");
            });

            modelBuilder.Entity<VDwfCheckMatchedVacancy>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("V_DWF_CheckMatchedVacancies");
            });

            modelBuilder.Entity<VDwfgmappingApproval>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("V_DWFGMappingApprovals");

                entity.Property(e => e.ApprovalExtraDescription)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.ApprovalId).HasColumnName("ApprovalID");

                entity.Property(e => e.DocumentId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DocumentID");

                entity.Property(e => e.DocumentType)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Dwfgid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DWFGID");

                entity.Property(e => e.Dwfstatus).HasColumnName("DWFStatus");

                entity.Property(e => e.EmployeeArabicName).HasMaxLength(50);

                entity.Property(e => e.EmployeeJob)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.EmployeeName).HasMaxLength(50);

                entity.Property(e => e.EmployeearabicJob).HasMaxLength(50);

                entity.Property(e => e.EntryDate).HasColumnType("datetime");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.TrxId).HasColumnName("TrxID");
            });

            modelBuilder.Entity<VDwfgmappingLoan>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("V_DWFGMappingLoans");

                entity.Property(e => e.DocumentId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DocumentID");

                entity.Property(e => e.DocumentType)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Dwfgid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DWFGID");

                entity.Property(e => e.Dwfstatus).HasColumnName("DWFStatus");

                entity.Property(e => e.EmployeeArabicName).HasMaxLength(50);

                entity.Property(e => e.EmployeeJob)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.EmployeeName).HasMaxLength(50);

                entity.Property(e => e.EmployeearabicJob).HasMaxLength(50);

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FirstDate).HasColumnType("datetime");

                entity.Property(e => e.Guarantor)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.InstValue).HasColumnType("money");

                entity.Property(e => e.LastDate).HasColumnType("datetime");

                entity.Property(e => e.LoanId).HasColumnName("LoanID");

                entity.Property(e => e.LoanVal).HasColumnType("money");

                entity.Property(e => e.Notes)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.TrxId).HasColumnName("TrxID");
            });

            modelBuilder.Entity<VDwfgmappingMission>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("V_DWFGMappingMissions");

                entity.Property(e => e.ApplyPolicy)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.DateTimeFrom).HasColumnType("datetime");

                entity.Property(e => e.DateTimeTo).HasColumnType("datetime");

                entity.Property(e => e.DocumentId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DocumentID");

                entity.Property(e => e.DocumentType)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Dwfgid)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DWFGID");

                entity.Property(e => e.Dwfstatus).HasColumnName("DWFStatus");

                entity.Property(e => e.EmployeeArabicName).HasMaxLength(50);

                entity.Property(e => e.EmployeeJob)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.EmployeeName).HasMaxLength(50);

                entity.Property(e => e.EmployeearabicJob).HasMaxLength(50);

                entity.Property(e => e.EmployeesId).HasColumnName("EmployeesID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(255)
                    .HasColumnName("fDesc");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.TrxId).HasColumnName("TrxID");
            });

            modelBuilder.Entity<VDwfgmappingPermission>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("V_DWFGMappingPermissions");

                entity.Property(e => e.ApplyPolicy)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.DateTimeFrom).HasColumnType("datetime");

                entity.Property(e => e.DateTimeTo).HasColumnType("datetime");

                entity.Property(e => e.DocumentId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DocumentID");

                entity.Property(e => e.DocumentType)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Dwfgid)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DWFGID");

                entity.Property(e => e.Dwfstatus).HasColumnName("DWFStatus");

                entity.Property(e => e.EmployeeArabicName).HasMaxLength(50);

                entity.Property(e => e.EmployeeJob)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.EmployeeName).HasMaxLength(50);

                entity.Property(e => e.EmployeearabicJob).HasMaxLength(50);

                entity.Property(e => e.EmployeesId).HasColumnName("EmployeesID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(255)
                    .HasColumnName("fDesc");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.TrxId).HasColumnName("TrxID");
            });

            modelBuilder.Entity<VDwfgmappingVacancy>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("V_DWFGMappingVacancies");

                entity.Property(e => e.DocumentId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DocumentID");

                entity.Property(e => e.DocumentType)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Dwfgid)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DWFGID");

                entity.Property(e => e.Dwfstatus).HasColumnName("DWFStatus");

                entity.Property(e => e.DwfstatusDescription)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("DWFStatusDescription");

                entity.Property(e => e.EmployeeArabicName).HasMaxLength(50);

                entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");

                entity.Property(e => e.EmployeeJob)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.EmployeeName).HasMaxLength(50);

                entity.Property(e => e.EmployeearabicJob).HasMaxLength(50);

                entity.Property(e => e.FDate1)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate1");

                entity.Property(e => e.FDate2)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate2");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fDesc");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.TrxId).HasColumnName("TrxID");

                entity.Property(e => e.VacTypeId).HasColumnName("VacTypeID");

                entity.Property(e => e.VacTypeName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Vacrate)
                    .HasMaxLength(4)
                    .IsUnicode(false);

                entity.Property(e => e.VacrateA)
                    .HasMaxLength(4)
                    .IsUnicode(false);

                entity.Property(e => e.VactypeNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<VOrderEmployee>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("V_OrderEmployees");

                entity.Property(e => e.ActualEndDate).HasColumnType("datetime");

                entity.Property(e => e.ActualLabourValue).HasColumnType("money");

                entity.Property(e => e.ActualMaterialDescription)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.ActualMaterialDescriptionA)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.ActualMaterialValue).HasColumnType("money");

                entity.Property(e => e.ActualTotalOrderValue).HasColumnType("money");

                entity.Property(e => e.BuldingName).HasMaxLength(50);

                entity.Property(e => e.BuldingNameA).HasMaxLength(50);

                entity.Property(e => e.Duration)
                    .HasMaxLength(6)
                    .IsUnicode(false);

                entity.Property(e => e.DurationA)
                    .HasMaxLength(5)
                    .IsUnicode(false);

                entity.Property(e => e.EmployeeArabicName).HasMaxLength(50);

                entity.Property(e => e.EmployeeId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("EmployeeID");

                entity.Property(e => e.EmployeeName).HasMaxLength(50);

                entity.Property(e => e.EndDate).HasColumnType("datetime");

                entity.Property(e => e.ExtraOrderDescription)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.ExtraOrderDescriptionA)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.FBuildingId).HasColumnName("fBuildingID");

                entity.Property(e => e.FCost)
                    .HasColumnType("money")
                    .HasColumnName("fCost");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FDemand)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDemand");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("fDesc");

                entity.Property(e => e.FExecDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fExecDate");

                entity.Property(e => e.FFeild1)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("fFeild1");

                entity.Property(e => e.FFeild2)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("fFeild2");

                entity.Property(e => e.FFeild3)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("fFeild3");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FImpoId).HasColumnName("fImpoID");

                entity.Property(e => e.FLoadingId).HasColumnName("fLoadingID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FRefuse)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fRefuse");

                entity.Property(e => e.FServDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fServDate");

                entity.Property(e => e.FServDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fServDesc");

                entity.Property(e => e.FServProvId).HasColumnName("fServProvID");

                entity.Property(e => e.FServiceId).HasColumnName("fServiceID");

                entity.Property(e => e.FStateId).HasColumnName("fStateID");

                entity.Property(e => e.FSupplierId).HasColumnName("fSupplierID");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.Fduration)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.FdurationValue)
                    .HasMaxLength(57)
                    .IsUnicode(false);

                entity.Property(e => e.FdurationValueA)
                    .HasMaxLength(57)
                    .IsUnicode(false);

                entity.Property(e => e.FnameA)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.Frate)
                    .HasMaxLength(2)
                    .IsUnicode(false);

                entity.Property(e => e.LabourValue).HasColumnType("money");

                entity.Property(e => e.LastOrderDemand).HasColumnType("datetime");

                entity.Property(e => e.LoadingName).HasMaxLength(50);

                entity.Property(e => e.LoadingNameA).HasMaxLength(50);

                entity.Property(e => e.MaterialDescription)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.MaterialDescriptionA)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.MaterialValue).HasColumnType("money");

                entity.Property(e => e.OrderHourShare).HasColumnType("numeric(20, 2)");

                entity.Property(e => e.OrderStatus)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.OrderStatusValue)
                    .HasMaxLength(12)
                    .IsUnicode(false);

                entity.Property(e => e.OrderStatusValueA)
                    .HasMaxLength(12)
                    .IsUnicode(false);

                entity.Property(e => e.Periority)
                    .HasMaxLength(7)
                    .IsUnicode(false);

                entity.Property(e => e.PeriorityA)
                    .HasMaxLength(6)
                    .IsUnicode(false);

                entity.Property(e => e.ServiceName).HasMaxLength(50);

                entity.Property(e => e.ServiceNameA).HasMaxLength(50);

                entity.Property(e => e.SupplierName).HasMaxLength(50);

                entity.Property(e => e.SupplierNameA).HasMaxLength(50);

                entity.Property(e => e.TotalOrderValue).HasColumnType("money");

                entity.Property(e => e.UnitName).HasMaxLength(50);

                entity.Property(e => e.UnitNameA).HasMaxLength(50);
            });

            modelBuilder.Entity<VOrderStatus>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("V_OrderStatus");

                entity.Property(e => e.Duration)
                    .HasMaxLength(6)
                    .IsUnicode(false);

                entity.Property(e => e.DurationA)
                    .HasMaxLength(5)
                    .IsUnicode(false);

                entity.Property(e => e.FCost)
                    .HasColumnType("money")
                    .HasColumnName("fCost");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FExecDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fExecDate");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.Fdemand)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fdemand");

                entity.Property(e => e.FdurationValue)
                    .HasMaxLength(57)
                    .IsUnicode(false);

                entity.Property(e => e.FdurationValueA)
                    .HasMaxLength(57)
                    .IsUnicode(false);

                entity.Property(e => e.FnameA)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.LastOrderDemand).HasColumnType("datetime");

                entity.Property(e => e.LoadingName).HasMaxLength(50);

                entity.Property(e => e.LoadingNameA).HasMaxLength(50);

                entity.Property(e => e.OrderStatus)
                    .HasMaxLength(12)
                    .IsUnicode(false);

                entity.Property(e => e.OrderStatusId)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("OrderStatusID")
                    .IsFixedLength(true);

                entity.Property(e => e.OrderStatusValueA)
                    .HasMaxLength(12)
                    .IsUnicode(false);

                entity.Property(e => e.Periority)
                    .HasMaxLength(7)
                    .IsUnicode(false);

                entity.Property(e => e.PeriorityA)
                    .HasMaxLength(6)
                    .IsUnicode(false);

                entity.Property(e => e.SupplierName).HasMaxLength(50);

                entity.Property(e => e.SupplierNameA).HasMaxLength(50);
            });

            modelBuilder.Entity<VOrdersQuery>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("V_OrdersQuery");

                entity.Property(e => e.ActualEndDate).HasColumnType("datetime");

                entity.Property(e => e.ActualLabourValue).HasColumnType("money");

                entity.Property(e => e.ActualMaterialDescription)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.ActualMaterialDescriptionA)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.ActualMaterialValue).HasColumnType("money");

                entity.Property(e => e.ActualTotalOrderValue).HasColumnType("money");

                entity.Property(e => e.BuldingName).HasMaxLength(50);

                entity.Property(e => e.BuldingNameA).HasMaxLength(50);

                entity.Property(e => e.Duration)
                    .HasMaxLength(6)
                    .IsUnicode(false);

                entity.Property(e => e.DurationA)
                    .HasMaxLength(5)
                    .IsUnicode(false);

                entity.Property(e => e.EndDate).HasColumnType("datetime");

                entity.Property(e => e.ExtraOrderDescription)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.ExtraOrderDescriptionA)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.FBuildingId).HasColumnName("fBuildingID");

                entity.Property(e => e.FCost)
                    .HasColumnType("money")
                    .HasColumnName("fCost");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FDemand)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDemand");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("fDesc");

                entity.Property(e => e.FExecDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fExecDate");

                entity.Property(e => e.FFeild1)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("fFeild1");

                entity.Property(e => e.FFeild2)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("fFeild2");

                entity.Property(e => e.FFeild3)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("fFeild3");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FImpoId).HasColumnName("fImpoID");

                entity.Property(e => e.FLoadingId).HasColumnName("fLoadingID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FRefuse)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fRefuse");

                entity.Property(e => e.FServDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fServDate");

                entity.Property(e => e.FServDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fServDesc");

                entity.Property(e => e.FServProvId).HasColumnName("fServProvID");

                entity.Property(e => e.FServiceId).HasColumnName("fServiceID");

                entity.Property(e => e.FStateId).HasColumnName("fStateID");

                entity.Property(e => e.FSupplierId).HasColumnName("fSupplierID");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.Fduration)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.FdurationValue)
                    .HasMaxLength(57)
                    .IsUnicode(false);

                entity.Property(e => e.FdurationValueA)
                    .HasMaxLength(57)
                    .IsUnicode(false);

                entity.Property(e => e.FnameA)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.Frate)
                    .HasMaxLength(2)
                    .IsUnicode(false);

                entity.Property(e => e.LabourValue).HasColumnType("money");

                entity.Property(e => e.LastOrderDemand).HasColumnType("datetime");

                entity.Property(e => e.LoadingName).HasMaxLength(50);

                entity.Property(e => e.LoadingNameA).HasMaxLength(50);

                entity.Property(e => e.MaterialDescription)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.MaterialDescriptionA)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.MaterialValue).HasColumnType("money");

                entity.Property(e => e.OrderStatus)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.OrderStatusValue)
                    .HasMaxLength(12)
                    .IsUnicode(false);

                entity.Property(e => e.OrderStatusValueA)
                    .HasMaxLength(12)
                    .IsUnicode(false);

                entity.Property(e => e.Periority)
                    .HasMaxLength(7)
                    .IsUnicode(false);

                entity.Property(e => e.PeriorityA)
                    .HasMaxLength(6)
                    .IsUnicode(false);

                entity.Property(e => e.ServiceName).HasMaxLength(50);

                entity.Property(e => e.ServiceNameA).HasMaxLength(50);

                entity.Property(e => e.SupplierName).HasMaxLength(50);

                entity.Property(e => e.SupplierNameA).HasMaxLength(50);

                entity.Property(e => e.TotalOrderValue).HasColumnType("money");

                entity.Property(e => e.UnitName).HasMaxLength(50);

                entity.Property(e => e.UnitNameA).HasMaxLength(50);
            });

            modelBuilder.Entity<VPrjHistory>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vPrjHistory");

                entity.Property(e => e.ContractId).HasColumnName("ContractID");

                entity.Property(e => e.DPCust).HasColumnName("D_P_Cust");

                entity.Property(e => e.DPExec).HasColumnName("D_P_Exec");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("fNameA");
            });

            modelBuilder.Entity<VcustItem>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VCustItem");

                entity.Property(e => e.EntityId).HasColumnName("EntityID");

                entity.Property(e => e.FName)
                    .HasMaxLength(255)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(100)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FPayDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fPayDate");

                entity.Property(e => e.FPayValue).HasColumnName("fPayValue");

                entity.Property(e => e.Type).HasColumnName("type");
            });

            modelBuilder.Entity<VewAamaalCustAccount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewAamaalCustAccount");

                entity.Property(e => e.Credit).HasColumnType("money");

                entity.Property(e => e.Debit).HasColumnType("money");

                entity.Property(e => e.FContId).HasColumnName("fContID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fDesc");

                entity.Property(e => e.InstDate).HasColumnType("datetime");

                entity.Property(e => e.TypeId).HasColumnName("TypeID");
            });

            modelBuilder.Entity<VewAccBalance>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewAccBalance");

                entity.Property(e => e.Credt).HasColumnType("money");

                entity.Property(e => e.Debt).HasColumnType("money");

                entity.Property(e => e.FAccountId).HasColumnName("fAccountID");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FEntryDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fEntryDate");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");
            });

            modelBuilder.Entity<VewAccBlncByCc>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewAccBlncByCC");

                entity.Property(e => e.CostCenterId).HasColumnName("CostCenterID");

                entity.Property(e => e.FAccountId).HasColumnName("fAccountID");

                entity.Property(e => e.FCrdtLoc)
                    .HasColumnType("numeric(19, 4)")
                    .HasColumnName("fCrdtLoc");

                entity.Property(e => e.FDeptLoc)
                    .HasColumnType("numeric(19, 4)")
                    .HasColumnName("fDeptLoc");

                entity.Property(e => e.FEntryDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fEntryDate");
            });

            modelBuilder.Entity<VewAllContractInstallment>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewAllContractInstallment");

                entity.Property(e => e.FBuildingId).HasColumnName("fBuildingID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FRemain)
                    .HasColumnType("money")
                    .HasColumnName("fRemain");

                entity.Property(e => e.FType)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("fType");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");
            });

            modelBuilder.Entity<VewBalanceSheet>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewBalanceSheet");

                entity.Property(e => e.Credt).HasColumnType("money");

                entity.Property(e => e.Debt).HasColumnType("money");

                entity.Property(e => e.FAccountId).HasColumnName("fAccountID");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FEntryDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fEntryDate");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");
            });

            modelBuilder.Entity<VewBankBalance>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewBankBalance");

                entity.Property(e => e.BankAccountId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("BankAccountID");

                entity.Property(e => e.CurrId).HasColumnName("CurrID");

                entity.Property(e => e.CurrenBalance)
                    .HasColumnType("money")
                    .HasColumnName("currenBalance");

                entity.Property(e => e.DuDate).HasColumnType("datetime");

                entity.Property(e => e.FBankId).HasColumnName("fBankID");

                entity.Property(e => e.SumOfoutChechs).HasColumnName("SumOFOutChechs");
            });

            modelBuilder.Entity<VewBdgExpected>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewBdgExpected");

                entity.Property(e => e.FYear).HasColumnName("fYear");

                entity.Property(e => e.TermId).HasColumnName("TermID");
            });

            modelBuilder.Entity<VewBdgTermAcc>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewBdgTermAcc");

                entity.Property(e => e.AccId).HasColumnName("AccID");

                entity.Property(e => e.FCrdtLoc)
                    .HasColumnType("money")
                    .HasColumnName("fCrdtLoc");

                entity.Property(e => e.FDeptLoc)
                    .HasColumnType("money")
                    .HasColumnName("fDeptLoc");

                entity.Property(e => e.FMonth).HasColumnName("fMonth");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FState).HasColumnName("fState");

                entity.Property(e => e.FYear).HasColumnName("fYear");

                entity.Property(e => e.TermId).HasColumnName("TermID");
            });

            modelBuilder.Entity<VewBncCardsInBinGov>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewBncCardsInBinGov");

                entity.Property(e => e.Asd).HasColumnName("asd");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fNameA");

                entity.Property(e => e.TotleCount).HasColumnName("totleCount");
            });

            modelBuilder.Entity<VewBranchesJornal>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewBranchesJornals");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FJournalId).HasColumnName("fJournalID");
            });

            modelBuilder.Entity<VewCarHistory>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewCarHistory");

                entity.Property(e => e.CarId).HasColumnName("CarID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fDesc");

                entity.Property(e => e.ProcessId).HasColumnName("ProcessID");

                entity.Property(e => e.Reason)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.StatsId).HasColumnName("StatsID");
            });

            modelBuilder.Entity<VewCashAccBalance>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewCashAccBalance");

                entity.Property(e => e.AccNo)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("AccNO");

                entity.Property(e => e.BankId).HasColumnName("BankID");

                entity.Property(e => e.CustId).HasColumnName("CustID");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCashId).HasColumnName("fCashID");

                entity.Property(e => e.FCurId).HasColumnName("fCurID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FLocalValue)
                    .HasColumnType("money")
                    .HasColumnName("fLocalValue");

                entity.Property(e => e.FNote)
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnName("fNote");

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.FValue)
                    .HasColumnType("money")
                    .HasColumnName("fValue");

                entity.Property(e => e.SuppId).HasColumnName("SuppID");

                entity.Property(e => e.TransId).HasColumnName("TransID");
            });

            modelBuilder.Entity<VewCashTran>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewCashTrans");

                entity.Property(e => e.BranchId).HasColumnName("BranchID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");
            });

            modelBuilder.Entity<VewCashTransDtl>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewCashTransDtl");

                entity.Property(e => e.AuditDate).HasColumnType("datetime");

                entity.Property(e => e.BranchId).HasColumnName("BranchID");

                entity.Property(e => e.CashId).HasColumnName("CashID");

                entity.Property(e => e.Cc).HasColumnName("CC");

                entity.Property(e => e.CostCenterId).HasColumnName("CostCenterID");

                entity.Property(e => e.CostCenterId2).HasColumnName("CostCenterID2");

                entity.Property(e => e.CreditLocalValue).HasColumnType("money");

                entity.Property(e => e.CreditValue).HasColumnType("money");

                entity.Property(e => e.CurrencyId).HasColumnName("CurrencyID");

                entity.Property(e => e.CustId).HasColumnName("CustID");

                entity.Property(e => e.DebtLocalValue).HasColumnType("money");

                entity.Property(e => e.DebtValue).HasColumnType("money");

                entity.Property(e => e.FBillNo)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("fBillNo");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.Gl).HasColumnName("GL");

                entity.Property(e => e.JournalId).HasColumnName("JournalID");

                entity.Property(e => e.LomarRp).HasColumnName("LomarRP");

                entity.Property(e => e.Notes)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Receiver)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.SuppId).HasColumnName("SuppID");

                entity.Property(e => e.TypeId).HasColumnName("TypeID");
            });

            modelBuilder.Entity<VewCashierCash>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewCashierCash");

                entity.Property(e => e.CloseCash).HasColumnType("money");

                entity.Property(e => e.CrdtCardApprovalNo)
                    .IsRequired()
                    .HasMaxLength(25);

                entity.Property(e => e.CreditReturnedValue).HasColumnType("money");

                entity.Property(e => e.DayId).HasColumnName("DayID");

                entity.Property(e => e.EmpId).HasColumnName("EmpID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FDescription)
                    .IsRequired()
                    .HasMaxLength(512)
                    .HasColumnName("fDescription");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FValue).HasColumnName("fValue");

                entity.Property(e => e.ReturnedValue).HasColumnType("money");

                entity.Property(e => e.ShiftId).HasColumnName("ShiftID");

                entity.Property(e => e.TypeId).HasColumnName("TypeID");
            });

            modelBuilder.Entity<VewCashierCashTotal>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewCashierCashTotal");

                entity.Property(e => e.CloseCash).HasColumnType("money");

                entity.Property(e => e.EmpId).HasColumnName("EmpID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.ReturnedValue).HasColumnType("money");
            });

            modelBuilder.Entity<VewCc>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewCC");

                entity.Property(e => e.AccId).HasColumnName("AccID");

                entity.Property(e => e.AccName)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.AccNameA).HasMaxLength(255);

                entity.Property(e => e.BranchId).HasColumnName("BranchID");

                entity.Property(e => e.BranchName).HasMaxLength(40);

                entity.Property(e => e.BranchNameA).HasMaxLength(40);

                entity.Property(e => e.CcId).HasColumnName("ccID");

                entity.Property(e => e.CcName)
                    .IsRequired()
                    .HasMaxLength(255)
                    .HasColumnName("ccName");

                entity.Property(e => e.CcNameA)
                    .IsRequired()
                    .HasMaxLength(255)
                    .HasColumnName("ccNameA");

                entity.Property(e => e.FAccType).HasColumnName("fAccType");

                entity.Property(e => e.FCrdtFrgn)
                    .HasColumnType("numeric(19, 4)")
                    .HasColumnName("fCrdtFrgn");

                entity.Property(e => e.FCrdtLoc)
                    .HasColumnType("numeric(19, 4)")
                    .HasColumnName("fCrdtLoc");

                entity.Property(e => e.FDeptFrgn)
                    .HasColumnType("numeric(19, 4)")
                    .HasColumnName("fDeptFrgn");

                entity.Property(e => e.FDeptLoc)
                    .HasColumnType("numeric(19, 4)")
                    .HasColumnName("fDeptLoc");

                entity.Property(e => e.FDocId)
                    .IsRequired()
                    .HasMaxLength(300)
                    .HasColumnName("fDocID");

                entity.Property(e => e.FEntryDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fEntryDate");

                entity.Property(e => e.FLink).HasColumnName("fLink");

                entity.Property(e => e.FOk).HasColumnName("fOk");

                entity.Property(e => e.FValue)
                    .HasColumnType("money")
                    .HasColumnName("fValue");

                entity.Property(e => e.JournalDtlId).HasColumnName("JournalDtlID");

                entity.Property(e => e.JournalHdrId).HasColumnName("JournalHdrID");
            });

            modelBuilder.Entity<VewCcBlnc>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vew_CC_Blnc");

                entity.Property(e => e.AccId).HasColumnName("AccID");

                entity.Property(e => e.Cc1).HasColumnName("CC1");

                entity.Property(e => e.Cc2).HasColumnName("CC2");

                entity.Property(e => e.Credit).HasColumnType("money");

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.Depit).HasColumnType("money");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(512);

                entity.Property(e => e.DocId).HasColumnName("DocID");

                entity.Property(e => e.FTransed).HasColumnName("fTransed");
            });

            modelBuilder.Entity<VewCcDtl>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vew_CC_Dtl");

                entity.Property(e => e.BranchId).HasColumnName("BranchID");

                entity.Property(e => e.CompId).HasColumnName("CompID");

                entity.Property(e => e.CostCenterId).HasColumnName("CostCenterID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(255)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(255)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FValue).HasColumnName("fValue");

                entity.Property(e => e.JournalDtlId).HasColumnName("JournalDtlID");

                entity.Property(e => e.JournalHdrId).HasColumnName("JournalHdrID");

                entity.Property(e => e.Parent).HasColumnName("parent");
            });

            modelBuilder.Entity<VewCheckCard>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewCheckCard");

                entity.Property(e => e.AccountId).HasColumnName("AccountID");

                entity.Property(e => e.BankAccountId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("BankAccountID");

                entity.Property(e => e.CheckId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("CheckID");

                entity.Property(e => e.CurrId).HasColumnName("CurrID");

                entity.Property(e => e.CustomerId).HasColumnName("CustomerID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.DueDate).HasColumnType("datetime");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FLocalValue).HasColumnName("fLocalValue");

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.FValue)
                    .HasColumnType("money")
                    .HasColumnName("fValue");

                entity.Property(e => e.IssueBank)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.PrePaidId).HasColumnName("PrePaidID");

                entity.Property(e => e.TransId).HasColumnName("TransID");

                entity.Property(e => e.WalletId).HasColumnName("WalletID");
            });

            modelBuilder.Entity<VewCheckWallet>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewCheckWallet");

                entity.Property(e => e.AccountId).HasColumnName("AccountID");

                entity.Property(e => e.BankAccountId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("BankAccountID");

                entity.Property(e => e.CheckId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("CheckID");

                entity.Property(e => e.CurrId).HasColumnName("CurrID");

                entity.Property(e => e.CustomerId).HasColumnName("CustomerID");

                entity.Property(e => e.DueDate).HasColumnType("datetime");

                entity.Property(e => e.FLocalValue).HasColumnName("fLocalValue");

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.FValue)
                    .HasColumnType("money")
                    .HasColumnName("fValue");

                entity.Property(e => e.IssueBank)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.PrePaidId).HasColumnName("PrePaidID");

                entity.Property(e => e.WalletId).HasColumnName("WalletID");
            });

            modelBuilder.Entity<VewCrDatesItemsExp>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewCR_DatesItemsExp");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FitemDtlId).HasColumnName("fitemDtlID");
            });

            modelBuilder.Entity<VewCrExpense>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewCR_Expenses");

                entity.Property(e => e.CurBranchId).HasColumnName("curBranchID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");
            });

            modelBuilder.Entity<VewCrReturn>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewCR_Return");

                entity.Property(e => e.CurBranchId).HasColumnName("curBranchID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");
            });

            modelBuilder.Entity<VewCrSale>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewCR_Sales");

                entity.Property(e => e.CurBranchId).HasColumnName("curBranchID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");
            });

            modelBuilder.Entity<VewCrSalesBranch>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewCR_SalesBranches");

                entity.Property(e => e.CurBranchId).HasColumnName("curBranchID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");
            });

            modelBuilder.Entity<VewCrSalesReturn>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewCR_Sales_Return");

                entity.Property(e => e.CurBranchId).HasColumnName("curBranchID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");
            });

            modelBuilder.Entity<VewCrSalesReturnBranch>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewCR_Sales_ReturnBranches");

                entity.Property(e => e.CurBranchId).HasColumnName("curBranchID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");
            });

            modelBuilder.Entity<VewCrSalesReturnExpense>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewCR_Sales_Return_Expenses");

                entity.Property(e => e.CurBranchId).HasColumnName("curBranchID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");
            });

            modelBuilder.Entity<VewCustAccount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewCustAccount");

                entity.Property(e => e.CustId).HasColumnName("CustID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(512);

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.MainCustomerId).HasColumnName("MainCustomerID");
            });

            modelBuilder.Entity<VewCustAccountSalesOrder>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewCustAccountSalesOrder");

                entity.Property(e => e.CustId).HasColumnName("CustID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");
            });

            modelBuilder.Entity<VewCustOutStanding>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewCustOutStanding");

                entity.Property(e => e.FCustomerId).HasColumnName("fCustomerID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.Notes)
                    .IsRequired()
                    .HasMaxLength(512);
            });

            modelBuilder.Entity<VewEmpsA>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewEmpsA");

                entity.Property(e => e.BloodType)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Branch).HasMaxLength(40);

                entity.Property(e => e.ContractEnd).HasColumnType("datetime");

                entity.Property(e => e.Departmet).HasMaxLength(50);

                entity.Property(e => e.Experience)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.FAcountNo)
                    .HasMaxLength(20)
                    .HasColumnName("fAcountNo");

                entity.Property(e => e.FAddress)
                    .HasMaxLength(80)
                    .HasColumnName("fAddress");

                entity.Property(e => e.FBank)
                    .HasMaxLength(15)
                    .HasColumnName("fBank");

                entity.Property(e => e.FBirth)
                    .HasColumnType("datetime")
                    .HasColumnName("fBirth");

                entity.Property(e => e.FDescription)
                    .HasMaxLength(120)
                    .HasColumnName("fDescription");

                entity.Property(e => e.FDisc)
                    .HasColumnType("money")
                    .HasColumnName("fDisc");

                entity.Property(e => e.FEmpNameA1)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fEmpNameA1");

                entity.Property(e => e.FGender).HasColumnName("fGender");

                entity.Property(e => e.FGross)
                    .HasColumnType("money")
                    .HasColumnName("fGross");

                entity.Property(e => e.FHiring)
                    .HasColumnType("datetime")
                    .HasColumnName("fHiring");

                entity.Property(e => e.FHrInsuranceOffice)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fHrInsuranceOffice");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FIdno)
                    .HasMaxLength(25)
                    .HasColumnName("fIDNo");

                entity.Property(e => e.FJob)
                    .HasMaxLength(50)
                    .HasColumnName("fJob");

                entity.Property(e => e.FName)
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(50)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FNet)
                    .HasColumnType("money")
                    .HasColumnName("fNet");

                entity.Property(e => e.FPlayer).HasColumnName("fPlayer");

                entity.Property(e => e.FSalaryType)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fSalaryType");

                entity.Property(e => e.FSrvcPro).HasColumnName("fSrvcPro");

                entity.Property(e => e.FStatus)
                    .HasMaxLength(15)
                    .HasColumnName("fStatus");

                entity.Property(e => e.FTax)
                    .HasColumnType("money")
                    .HasColumnName("fTax");

                entity.Property(e => e.FTelephone)
                    .HasMaxLength(20)
                    .HasColumnName("fTelephone");

                entity.Property(e => e.FTelephone2)
                    .HasMaxLength(20)
                    .HasColumnName("fTelephone2");

                entity.Property(e => e.FTelephone3)
                    .HasMaxLength(20)
                    .HasColumnName("fTelephone3");

                entity.Property(e => e.Graduation).HasColumnType("datetime");

                entity.Property(e => e.IdIssuer)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("ID_Issuer");

                entity.Property(e => e.InsuranceNo)
                    .IsRequired()
                    .HasMaxLength(12);

                entity.Property(e => e.IqamaDate1).HasColumnType("datetime");

                entity.Property(e => e.IqamaDate2).HasColumnType("datetime");

                entity.Property(e => e.IqamaId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("IqamaID");

                entity.Property(e => e.IsuranceDate).HasColumnType("datetime");

                entity.Property(e => e.MartialStatus).HasMaxLength(20);

                entity.Property(e => e.Nationality).HasMaxLength(50);

                entity.Property(e => e.NominationType).HasMaxLength(20);

                entity.Property(e => e.PassportDate1).HasColumnType("datetime");

                entity.Property(e => e.PassportDate2).HasColumnType("datetime");

                entity.Property(e => e.PassportId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("PassportID");

                entity.Property(e => e.PassportIssue)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Qualification)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<VewEmpsE>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewEmpsE");

                entity.Property(e => e.BloodType)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Branch).HasMaxLength(40);

                entity.Property(e => e.ContractEnd).HasColumnType("datetime");

                entity.Property(e => e.Departmet).HasMaxLength(50);

                entity.Property(e => e.Experience)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.FAcountNo)
                    .HasMaxLength(20)
                    .HasColumnName("fAcountNo");

                entity.Property(e => e.FAddress)
                    .HasMaxLength(80)
                    .HasColumnName("fAddress");

                entity.Property(e => e.FBank)
                    .HasMaxLength(15)
                    .HasColumnName("fBank");

                entity.Property(e => e.FBirth)
                    .HasColumnType("datetime")
                    .HasColumnName("fBirth");

                entity.Property(e => e.FDescription)
                    .HasMaxLength(120)
                    .HasColumnName("fDescription");

                entity.Property(e => e.FDisc)
                    .HasColumnType("money")
                    .HasColumnName("fDisc");

                entity.Property(e => e.FEmpNameA1)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fEmpNameA1");

                entity.Property(e => e.FGender).HasColumnName("fGender");

                entity.Property(e => e.FGross)
                    .HasColumnType("money")
                    .HasColumnName("fGross");

                entity.Property(e => e.FHiring)
                    .HasColumnType("datetime")
                    .HasColumnName("fHiring");

                entity.Property(e => e.FHrInsuranceOffice)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fHrInsuranceOffice");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FIdno)
                    .HasMaxLength(25)
                    .HasColumnName("fIDNo");

                entity.Property(e => e.FJob)
                    .HasMaxLength(50)
                    .HasColumnName("fJob");

                entity.Property(e => e.FName)
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(50)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FNet)
                    .HasColumnType("money")
                    .HasColumnName("fNet");

                entity.Property(e => e.FPlayer).HasColumnName("fPlayer");

                entity.Property(e => e.FSalaryType)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fSalaryType");

                entity.Property(e => e.FSrvcPro).HasColumnName("fSrvcPro");

                entity.Property(e => e.FStatus)
                    .HasMaxLength(15)
                    .HasColumnName("fStatus");

                entity.Property(e => e.FTax)
                    .HasColumnType("money")
                    .HasColumnName("fTax");

                entity.Property(e => e.FTelephone)
                    .HasMaxLength(20)
                    .HasColumnName("fTelephone");

                entity.Property(e => e.FTelephone2)
                    .HasMaxLength(20)
                    .HasColumnName("fTelephone2");

                entity.Property(e => e.FTelephone3)
                    .HasMaxLength(20)
                    .HasColumnName("fTelephone3");

                entity.Property(e => e.Graduation).HasColumnType("datetime");

                entity.Property(e => e.IdIssuer)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("ID_Issuer");

                entity.Property(e => e.InsuranceNo)
                    .IsRequired()
                    .HasMaxLength(12);

                entity.Property(e => e.IqamaDate1).HasColumnType("datetime");

                entity.Property(e => e.IqamaDate2).HasColumnType("datetime");

                entity.Property(e => e.IqamaId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("IqamaID");

                entity.Property(e => e.IsuranceDate).HasColumnType("datetime");

                entity.Property(e => e.MartialStatus).HasMaxLength(20);

                entity.Property(e => e.Nationality).HasMaxLength(50);

                entity.Property(e => e.NominationType).HasMaxLength(20);

                entity.Property(e => e.PassportDate1).HasColumnType("datetime");

                entity.Property(e => e.PassportDate2).HasColumnType("datetime");

                entity.Property(e => e.PassportId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("PassportID");

                entity.Property(e => e.PassportIssue)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Qualification)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<VewFaAssetStory>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewFaAssetStory");

                entity.Property(e => e.AssetDtlId).HasColumnName("AssetDtlID");

                entity.Property(e => e.Description)
                    .HasMaxLength(150)
                    .UseCollation("Arabic_CI_AI");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.Fpost).HasColumnName("fpost");

                entity.Property(e => e.TransId).HasColumnName("TransID");

                entity.Property(e => e.TypeId).HasColumnName("typeID");
            });

            modelBuilder.Entity<VewFaAssetsPlace>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewFaAssetsPlaces");

                entity.Property(e => e.AssetDtlId).HasColumnName("AssetDtlID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .UseCollation("Arabic_CI_AI");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .UseCollation("Arabic_CI_AI");

                entity.Property(e => e.PlaceId).HasColumnName("PlaceID");

                entity.Property(e => e.Type).HasColumnName("type");
            });

            modelBuilder.Entity<VewFaAssetsValAddAndDeadly>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewFaAssetsValAddAndDeadly");

                entity.Property(e => e.AssetDtlId).HasColumnName("AssetDtlID");

                entity.Property(e => e.DeptValue).HasColumnType("money");

                entity.Property(e => e.FPeriodId).HasColumnName("fPeriodID");
            });

            modelBuilder.Entity<VewFaDepValueByGroup>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewFaDepValueByGroups");

                entity.Property(e => e.DateFrom).HasColumnType("datetime");

                entity.Property(e => e.DateTo).HasColumnType("datetime");

                entity.Property(e => e.DepValue).HasColumnType("money");

                entity.Property(e => e.FGroupId).HasColumnName("fGroupID");
            });

            modelBuilder.Entity<VewFaMaintenanceByGroup>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewFaMaintenanceByGroups");

                entity.Property(e => e.FGroupId).HasColumnName("fGroupID");

                entity.Property(e => e.Fdate)
                    .HasColumnType("datetime")
                    .HasColumnName("fdate");
            });

            modelBuilder.Entity<VewFaTotalDepSummary>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewFaTotalDepSummary");

                entity.Property(e => e.AssetDtlId).HasColumnName("AssetDtlID");

                entity.Property(e => e.Dep).HasColumnName("dep%");

                entity.Property(e => e.DepInPeriod)
                    .HasColumnType("money")
                    .HasColumnName("depInPeriod");

                entity.Property(e => e.DepPeforPeriod).HasColumnName("depPeforPeriod");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .UseCollation("Arabic_CI_AI");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .UseCollation("Arabic_CI_AI");

                entity.Property(e => e.FPeriodId).HasColumnName("fPeriodID");

                entity.Property(e => e.Total).HasColumnType("numeric(2, 2)");
            });

            modelBuilder.Entity<VewFinancialbudgetByDtl>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewFinancialbudgetByDtls");

                entity.Property(e => e.Abril).HasColumnType("money");

                entity.Property(e => e.AccId).HasColumnName("AccID");

                entity.Property(e => e.AccName)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.AccNameA).HasMaxLength(255);

                entity.Property(e => e.Aug).HasColumnType("money");

                entity.Property(e => e.Decm).HasColumnType("money");

                entity.Property(e => e.FMonth).HasColumnName("fMonth");

                entity.Property(e => e.FState).HasColumnName("fState");

                entity.Property(e => e.FYear).HasColumnName("fYear");

                entity.Property(e => e.Feb).HasColumnType("money");

                entity.Property(e => e.Jan).HasColumnType("money");

                entity.Property(e => e.July).HasColumnType("money");

                entity.Property(e => e.Jun).HasColumnType("money");

                entity.Property(e => e.Mars).HasColumnType("money");

                entity.Property(e => e.May).HasColumnType("money");

                entity.Property(e => e.Nov).HasColumnType("money");

                entity.Property(e => e.Oct).HasColumnType("money");

                entity.Property(e => e.Sep).HasColumnType("money");

                entity.Property(e => e.TermId).HasColumnName("TermID");

                entity.Property(e => e.TermName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.TermNameA)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<VewFinancialbudgetByGroup>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewFinancialbudgetByGroups");

                entity.Property(e => e.AccId).HasColumnName("AccID");

                entity.Property(e => e.Actual).HasColumnType("money");

                entity.Property(e => e.FMonth).HasColumnName("fMonth");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FState).HasColumnName("fState");

                entity.Property(e => e.FYear).HasColumnName("fYear");

                entity.Property(e => e.PreviousActualYear).HasColumnType("money");

                entity.Property(e => e.TermId).HasColumnName("TermID");
            });

            modelBuilder.Entity<VewHrAccount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewHrAccounts");

                entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.SectionId).HasColumnName("SectionID");

                entity.Property(e => e.Total).HasColumnName("total");
            });

            modelBuilder.Entity<VewIncomeStatement>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewIncomeStatement");

                entity.Property(e => e.Credt).HasColumnType("money");

                entity.Property(e => e.Debt).HasColumnType("money");

                entity.Property(e => e.FAccountId).HasColumnName("fAccountID");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FEntryDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fEntryDate");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");
            });

            modelBuilder.Entity<VewInv>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewInvs");

                entity.Property(e => e.Discount).HasColumnType("money");

                entity.Property(e => e.FCustomerId).HasColumnName("fCustomerID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FDescription)
                    .IsRequired()
                    .HasMaxLength(512)
                    .HasColumnName("fDescription");

                entity.Property(e => e.FDiscVal).HasColumnName("fDiscVal");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FPathId).HasColumnName("fPathID");

                entity.Property(e => e.FPlayer).HasColumnName("fPlayer");
            });

            modelBuilder.Entity<VewInvReturn>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewInvReturn");

                entity.Property(e => e.FCustomerId).HasColumnName("fCustomerID");

                entity.Property(e => e.FDiscount).HasColumnName("fDiscount");

                entity.Property(e => e.FInvValue).HasColumnName("fInvValue");

                entity.Property(e => e.FItemTax).HasColumnName("fItemTax");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FPrice)
                    .HasColumnType("money")
                    .HasColumnName("fPrice");

                entity.Property(e => e.FTax).HasColumnName("fTax");

                entity.Property(e => e.FTotal)
                    .HasColumnType("money")
                    .HasColumnName("fTotal");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.InvDateR).HasColumnType("datetime");

                entity.Property(e => e.InvDates).HasColumnType("datetime");
            });

            modelBuilder.Entity<VewItemBalance>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewItemBalances");

                entity.Property(e => e.BatchNo)
                    .IsRequired()
                    .HasMaxLength(12);

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FExpDate).HasColumnName("fExpDate");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FStoreId).HasColumnName("fStoreID");

                entity.Property(e => e.FSubStoreId).HasColumnName("fSubStoreID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");
            });

            modelBuilder.Entity<VewItemCard>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewItemCard");

                entity.Property(e => e.CustomerId).HasColumnName("CustomerID");

                entity.Property(e => e.Exp1).HasColumnName("exp1");

                entity.Property(e => e.Exp2).HasColumnName("exp2");

                entity.Property(e => e.FExpDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fExpDate");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FRates).HasColumnName("fRates");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.QopeningBalance).HasColumnName("QOpeningBalance");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.SubStoreId).HasColumnName("SubStoreID");

                entity.Property(e => e.TransDate).HasColumnType("datetime");

                entity.Property(e => e.TransDate2).HasColumnType("datetime");

                entity.Property(e => e.TransId).HasColumnName("TransID");

                entity.Property(e => e.TransId2).HasColumnName("TransID2");
            });

            modelBuilder.Entity<VewItemCardExpDate>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewItemCardExpDate");

                entity.Property(e => e.FExpDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fExpDate");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.SubStoreId).HasColumnName("SubStoreID");

                entity.Property(e => e.TransDate).HasColumnType("datetime");

                entity.Property(e => e.TransId).HasColumnName("TransID");
            });

            modelBuilder.Entity<VewItemCardItemAnalysis>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewItemCardItemAnalysis");

                entity.Property(e => e.BatchNo)
                    .IsRequired()
                    .HasMaxLength(12);

                entity.Property(e => e.CustomerId).HasColumnName("CustomerID");

                entity.Property(e => e.FExpDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fExpDate");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.Qin).HasColumnName("QIn");

                entity.Property(e => e.QopeningBalance).HasColumnName("QOpeningBalance");

                entity.Property(e => e.Qout).HasColumnName("QOut");

                entity.Property(e => e.Qreturn).HasColumnName("QReturn");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.SubStoreId).HasColumnName("SubStoreID");

                entity.Property(e => e.TransDate).HasColumnType("datetime");

                entity.Property(e => e.TransDateTime).HasColumnType("datetime");

                entity.Property(e => e.TransId).HasColumnName("TransID");
            });

            modelBuilder.Entity<VewItemCardQuantity>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewItemCardQuantity");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.SubStoreId).HasColumnName("SubStoreID");
            });

            modelBuilder.Entity<VewItemCardRoute>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewItemCardRoute");

                entity.Property(e => e.CustomerId).HasColumnName("customerID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(512);

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.Store).HasColumnName("STORE");

                entity.Property(e => e.TransDate).HasColumnType("datetime");

                entity.Property(e => e.TransId).HasColumnName("TransID");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");
            });

            modelBuilder.Entity<VewItemCardSireal>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewItemCardSireal");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FStoreId).HasColumnName("fStoreID");

                entity.Property(e => e.FSubStoreId).HasColumnName("fSubStoreID");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.Sn)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("SN");
            });

            modelBuilder.Entity<VewItemCardStore>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewItemCardStore");

                entity.Property(e => e.CustomerId).HasColumnName("customerID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(512);

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.Store).HasColumnName("STORE");

                entity.Property(e => e.TransDate).HasColumnType("datetime");

                entity.Property(e => e.TransId).HasColumnName("TransID");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");
            });

            modelBuilder.Entity<VewItemCardStoreQuant>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewItemCardStoreQuant");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.SubStoreId).HasColumnName("SubStoreID");
            });

            modelBuilder.Entity<VewItemCardStoreQuantDiff>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewItemCardStoreQuantDiff");

                entity.Property(e => e.CardQminusStoreQ).HasColumnName("CardQMinusStoreQ");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.SubStoreId).HasColumnName("SubStoreID");
            });

            modelBuilder.Entity<VewItemCardValue>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewItemCardValue");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.TransDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<VewItemStock>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewItemStock");

                entity.Property(e => e.BatchNo)
                    .IsRequired()
                    .HasMaxLength(12);

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FRates).HasColumnName("fRates");

                entity.Property(e => e.FSubStoreId).HasColumnName("fSubStoreID");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");
            });

            modelBuilder.Entity<VewItemStore>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewItemStore");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FMaxVal)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("fMaxVal");

                entity.Property(e => e.FMinVal)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("fMinVal");

                entity.Property(e => e.FStoreId).HasColumnName("fStoreID");
            });

            modelBuilder.Entity<VewItemsSalesBack>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewItemsSalesBack");

                entity.Property(e => e.AvgBackPrice).HasColumnType("money");

                entity.Property(e => e.AvgSalesPrice).HasColumnType("money");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.GroupId).HasColumnName("GroupID");

                entity.Property(e => e.ItemName).HasMaxLength(255);

                entity.Property(e => e.UniteName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<VewItemsStoresSubStore>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewItemsStoresSubStores");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.SubStoreId).HasColumnName("SubStoreID");
            });

            modelBuilder.Entity<VewItemsStoresSubStoresQnt>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewItemsStoresSubStoresQnt");

                entity.Property(e => e.BatchNo)
                    .IsRequired()
                    .HasMaxLength(12);

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.SubStoreId).HasColumnName("SubStoreID");
            });

            modelBuilder.Entity<VewJournalCc>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewJournalCC");

                entity.Property(e => e.CostCenterId).HasColumnName("CostCenterID");

                entity.Property(e => e.CreditValueFrn).HasColumnType("money");

                entity.Property(e => e.DebtValueFrn).HasColumnType("money");

                entity.Property(e => e.FAccountId).HasColumnName("fAccountID");

                entity.Property(e => e.FCurrencyId).HasColumnName("fCurrencyID");

                entity.Property(e => e.FEntryDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fEntryDate");

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.JournalDtlId).HasColumnName("JournalDtlID");

                entity.Property(e => e.JournalHdrId).HasColumnName("JournalHdrID");
            });

            modelBuilder.Entity<VewMrsEmpBalance>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewMrsEmpBalance");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");
            });

            modelBuilder.Entity<VewOcheckCard>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewOCheckCard");

                entity.Property(e => e.AccountId).HasColumnName("AccountID");

                entity.Property(e => e.BankAccountId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("BankAccountID");

                entity.Property(e => e.CheckId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("CheckID");

                entity.Property(e => e.CurrId).HasColumnName("CurrID");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.DueDate).HasColumnType("datetime");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FLocalValue).HasColumnName("fLocalValue");

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.FValue)
                    .HasColumnType("money")
                    .HasColumnName("fValue");

                entity.Property(e => e.IssueBank)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.PrePaidId).HasColumnName("PrePaidID");

                entity.Property(e => e.SupplierId).HasColumnName("SupplierID");

                entity.Property(e => e.TransId).HasColumnName("TransID");

                entity.Property(e => e.WalletId).HasColumnName("WalletID");
            });

            modelBuilder.Entity<VewOcheckWallet>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewOCheckWallet");

                entity.Property(e => e.AccountId).HasColumnName("AccountID");

                entity.Property(e => e.BankAccountId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("BankAccountID");

                entity.Property(e => e.CheckId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("CheckID");

                entity.Property(e => e.CurrId).HasColumnName("CurrID");

                entity.Property(e => e.DueDate).HasColumnType("datetime");

                entity.Property(e => e.FLocalValue).HasColumnName("fLocalValue");

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.FValue)
                    .HasColumnType("money")
                    .HasColumnName("fValue");

                entity.Property(e => e.IssueBank)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.PrePaidId).HasColumnName("PrePaidID");

                entity.Property(e => e.SupplierId).HasColumnName("SupplierID");

                entity.Property(e => e.WalletId).HasColumnName("WalletID");
            });

            modelBuilder.Entity<VewOffersOnInv>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewOffersOnInvs");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FType).HasColumnName("fType");
            });

            modelBuilder.Entity<VewOrderItem>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewOrderItems");

                entity.Property(e => e.FGroupId).HasColumnName("fGroupID");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");
            });

            modelBuilder.Entity<VewPhysicalCountArabi>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewPhysicalCount_Arabi");

                entity.Property(e => e.FGroupId).HasColumnName("fGroupID");

                entity.Property(e => e.FSupplierId).HasColumnName("fSupplierID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.Price).HasColumnType("money");
            });

            modelBuilder.Entity<VewPlayerAccount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewPlayerAccount");

                entity.Property(e => e.DocDate).HasColumnType("datetime");

                entity.Property(e => e.FDescription)
                    .IsRequired()
                    .HasMaxLength(512)
                    .HasColumnName("fDescription");

                entity.Property(e => e.FTransed).HasColumnName("fTransed");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.PlayerId).HasColumnName("PlayerID");

                entity.Property(e => e.TypeName)
                    .IsRequired()
                    .HasMaxLength(26)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<VewPlayerAccountQuantity>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewPlayerAccountQuantity");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(512);

                entity.Property(e => e.DocDate).HasColumnType("datetime");

                entity.Property(e => e.DocId).HasColumnName("DocID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.PlayerId).HasColumnName("PlayerID");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");
            });

            modelBuilder.Entity<VewPriceList>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewPriceList");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.PackagePrice).HasColumnType("money");

                entity.Property(e => e.UnitPrice).HasColumnType("money");
            });

            modelBuilder.Entity<VewPurchaseOrderQuery>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewPurchaseOrderQuery");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.OrderDate).HasColumnType("datetime");

                entity.Property(e => e.SupplierCode).HasColumnName("supplierCode");

                entity.Property(e => e.UnitId).HasColumnName("unitID");
            });

            modelBuilder.Entity<VewSalesManComission>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewSalesManComission");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FPlayer).HasColumnName("fPlayer");
            });

            modelBuilder.Entity<VewSalesMenPlan>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewSalesMenPlan");

                entity.Property(e => e.AsType)
                    .IsRequired()
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("asType");

                entity.Property(e => e.FMonthFrom)
                    .HasColumnType("datetime")
                    .HasColumnName("fMonthFrom");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(50)
                    .HasColumnName("fNameA");

                entity.Property(e => e.PlanValue).HasColumnName("Plan value");
            });

            modelBuilder.Entity<VewSalesOrderQuery>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewSalesOrderQuery");

                entity.Property(e => e.CustId).HasColumnName("CustID");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("fDesc");

                entity.Property(e => e.FInvValue).HasColumnName("fInvValue");

                entity.Property(e => e.FLastQuant).HasColumnName("fLastQuant");

                entity.Property(e => e.Fpost).HasColumnName("fpost");

                entity.Property(e => e.Ftype).HasColumnName("ftype");

                entity.Property(e => e.SellOrderDate).HasMaxLength(50);

                entity.Property(e => e.SellOrderId).HasColumnName("SellOrderID");

                entity.Property(e => e.SellStatus).HasColumnName("sellStatus");

                entity.Property(e => e.SumStockQuantity).HasColumnName("sumStockQuantity");
            });

            modelBuilder.Entity<VewSellingPrice>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewSellingPrices");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("fNameA");
            });

            modelBuilder.Entity<VewSoldItem>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewSoldItem");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FStoreId).HasColumnName("fStoreID");

                entity.Property(e => e.FSubStoreId).HasColumnName("fSubStoreID");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");
            });

            modelBuilder.Entity<VewStockByUnit>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewStockByUnits");

                entity.Property(e => e.ExpDate).HasMaxLength(10);

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.SubStoreId).HasColumnName("SubStoreID");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");
            });

            modelBuilder.Entity<VewStockCost>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewStockCost");

                entity.Property(e => e.CostItem).HasColumnName("Cost_Item");

                entity.Property(e => e.CostQnt).HasColumnName("Cost_Qnt");

                entity.Property(e => e.CostStore).HasColumnName("Cost_Store");

                entity.Property(e => e.StoreItem).HasColumnName("Store_Item");

                entity.Property(e => e.StoreQnt).HasColumnName("Store_Qnt");

                entity.Property(e => e.StoreStore).HasColumnName("Store_Store");
            });

            modelBuilder.Entity<VewStoreTran>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewStoreTrans");

                entity.Property(e => e.BatchNo)
                    .IsRequired()
                    .HasMaxLength(12);

                entity.Property(e => e.CityId).HasColumnName("CityID");

                entity.Property(e => e.DemandId).HasColumnName("DemandID");

                entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");

                entity.Property(e => e.Descriptions)
                    .IsRequired()
                    .HasMaxLength(512);

                entity.Property(e => e.FCustId).HasColumnName("fCustID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(512)
                    .HasColumnName("fDesc");

                entity.Property(e => e.FExpDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fExpDate");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FStoreIn).HasColumnName("fStoreIN");

                entity.Property(e => e.FStoreOut).HasColumnName("fStoreOut");

                entity.Property(e => e.FSubStoreIn).HasColumnName("fSubStoreIN");

                entity.Property(e => e.FSubStoreOut).HasColumnName("fSubStoreOut");

                entity.Property(e => e.FSupId).HasColumnName("fSupID");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.Price)
                    .HasColumnType("money")
                    .HasColumnName("price");

                entity.Property(e => e.PurcDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<VewStoresRoute>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewStoresRoutes");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FDeleted).HasColumnName("fDeleted");

                entity.Property(e => e.FId)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("fID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fNameA");

                entity.Property(e => e.UserCode)
                    .IsRequired()
                    .HasMaxLength(30);
            });

            modelBuilder.Entity<VewSuppAccount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewSuppAccount");

                entity.Property(e => e.Description).HasMaxLength(512);

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.MainSupplierId).HasColumnName("MainSupplierID");

                entity.Property(e => e.Rate).HasColumnType("money");

                entity.Property(e => e.SuppId).HasColumnName("SuppID");

                entity.Property(e => e.TransInId).HasColumnName("TransInID");
            });

            modelBuilder.Entity<VewSuppAccountLcc>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewSuppAccountLcc");

                entity.Property(e => e.Description).HasMaxLength(512);

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.MainSupplierId).HasColumnName("MainSupplierID");

                entity.Property(e => e.Rate).HasColumnType("money");

                entity.Property(e => e.SuppId).HasColumnName("SuppID");

                entity.Property(e => e.TransInId).HasColumnName("TransInID");

                entity.Property(e => e.ValueCrdtFrgn).HasColumnType("money");

                entity.Property(e => e.ValueCrdtLocal).HasColumnType("money");
            });

            modelBuilder.Entity<VewSuppAccountorg>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewSuppAccountorg");

                entity.Property(e => e.Description).HasMaxLength(512);

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.MainSupplierId).HasColumnName("MainSupplierID");

                entity.Property(e => e.Rate).HasColumnType("money");

                entity.Property(e => e.SuppId).HasColumnName("SuppID");

                entity.Property(e => e.TransInId).HasColumnName("TransInID");
            });

            modelBuilder.Entity<VewTotDiscount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewTotDiscount");

                entity.Property(e => e.FItemCode).HasColumnName("fItemCode");
            });

            modelBuilder.Entity<VewTransInOut>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewTransInOut");

                entity.Property(e => e.FCustId).HasColumnName("fCustID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("fDesc");

                entity.Property(e => e.FExpDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fExpDate");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FStoreIn).HasColumnName("fStoreIN");

                entity.Property(e => e.FStoreOut).HasColumnName("fStoreOut");

                entity.Property(e => e.FSubStoreIn).HasColumnName("fSubStoreIN");

                entity.Property(e => e.FSubStoreOut).HasColumnName("fSubStoreOut");

                entity.Property(e => e.FSupId).HasColumnName("fSupID");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.QuantityIn).HasColumnName("QuantityIN");
            });

            modelBuilder.Entity<VewVac>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VewVac");

                entity.Property(e => e.EmpId).HasColumnName("EmpID");

                entity.Property(e => e.FDate1)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate1");

                entity.Property(e => e.FDate2)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate2");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(50)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FRemain).HasColumnName("fRemain");

                entity.Property(e => e.FValue).HasColumnName("fValue");

                entity.Property(e => e.VavName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<VewWorkOrder>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewWorkOrder");

                entity.Property(e => e.CustomerId).HasColumnName("CustomerID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FInvValue).HasColumnName("fInvValue");

                entity.Property(e => e.OrderId).HasColumnName("OrderID");
            });

            modelBuilder.Entity<VewbncCrdsInSection>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewbncCrdsInSections");

                entity.Property(e => e.CardsNumber).HasColumnName("Cards Number");

                entity.Property(e => e.DstLevel1).HasColumnName("dstLevel1");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("fNameA");
            });

            modelBuilder.Entity<VewfrtFileStatement>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vewfrtFileStatement");

                entity.Property(e => e.Arabicname)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.DocDate).HasColumnType("datetime");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<ViewArt>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewArt");

                entity.Property(e => e.ContractId).HasColumnName("ContractID");

                entity.Property(e => e.DocDate).HasColumnType("datetime");

                entity.Property(e => e.FilmId).HasColumnName("FilmID");

                entity.Property(e => e.TypeId).HasColumnName("TypeID");
            });

            modelBuilder.Entity<ViewAsstesDtl>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewAsstesDtl");

                entity.Property(e => e.BuyAssetId).HasColumnName("BuyAssetID");

                entity.Property(e => e.DValue).HasColumnName("dValue");

                entity.Property(e => e.EndDepDate).HasColumnType("datetime");

                entity.Property(e => e.FBarcode)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fBarcode");

                entity.Property(e => e.FCategory).HasColumnName("fCategory");

                entity.Property(e => e.FEmp).HasColumnName("fEmp");

                entity.Property(e => e.FGroup).HasColumnName("fGroup");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FIp)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("fIP");

                entity.Property(e => e.FLocation).HasColumnName("fLocation");

                entity.Property(e => e.FMac)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("fMac");

                entity.Property(e => e.FModel)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fModel")
                    .UseCollation("Arabic_CI_AI");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName")
                    .UseCollation("Arabic_CI_AI");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA")
                    .UseCollation("Arabic_CI_AI");

                entity.Property(e => e.FNotes)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("fNotes");

                entity.Property(e => e.FPcName)
                    .IsRequired()
                    .HasMaxLength(30)
                    .HasColumnName("fPcName");

                entity.Property(e => e.FPo)
                    .HasMaxLength(20)
                    .HasColumnName("fPO")
                    .UseCollation("Arabic_CI_AI");

                entity.Property(e => e.FStores).HasColumnName("fStores");

                entity.Property(e => e.FSupplier).HasColumnName("fSupplier");

                entity.Property(e => e.FWarranty).HasColumnName("fWarranty");

                entity.Property(e => e.PurchasingDate).HasColumnType("datetime");

                entity.Property(e => e.StateId).HasColumnName("StateID");
            });

            modelBuilder.Entity<ViewBldOwnerStatement>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewBldOwnerStatement");

                entity.Property(e => e.CustId).HasColumnName("CustID");

                entity.Property(e => e.FBuildingId).HasColumnName("fBuildingID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FOwnerId).HasColumnName("fOwnerID");

                entity.Property(e => e.FRemain).HasColumnName("fRemain");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FVal).HasColumnName("fVal");

                entity.Property(e => e.InstId).HasColumnName("InstID");

                entity.Property(e => e.Paid)
                    .HasColumnType("money")
                    .HasColumnName("paid");
            });

            modelBuilder.Entity<ViewCashierCreditCardType>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewCashierCreditCardType");

                entity.Property(e => e.EmpId).HasColumnName("EmpID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");
            });

            modelBuilder.Entity<ViewCashierRegister>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewCashierRegister");

                entity.Property(e => e.CurBranchId).HasColumnName("curBranchID");

                entity.Property(e => e.DayId).HasColumnName("DayID");

                entity.Property(e => e.DocDate).HasColumnType("datetime");

                entity.Property(e => e.DocId).HasColumnName("DocID");

                entity.Property(e => e.EmpId).HasColumnName("EmpID");

                entity.Property(e => e.PaymentTypeId).HasColumnName("PaymentTypeID");

                entity.Property(e => e.ShiftId).HasColumnName("ShiftID");

                entity.Property(e => e.TypeId).HasColumnName("TypeID");
            });

            modelBuilder.Entity<ViewDiscountByBranch>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewDiscountByBranch");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.ItemDiscVal).HasColumnType("money");
            });

            modelBuilder.Entity<ViewIssueDocument>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewIssueDocument");

                entity.Property(e => e.AgentId).HasColumnName("AgentID");

                entity.Property(e => e.CustoemrId).HasColumnName("CustoemrID");

                entity.Property(e => e.DocDate).HasColumnType("datetime");

                entity.Property(e => e.FStoreOut).HasColumnName("fStoreOut");

                entity.Property(e => e.FSubStoreOut).HasColumnName("fSubStoreOut");

                entity.Property(e => e.IssueDoc).ValueGeneratedOnAdd();

                entity.Property(e => e.Qtotal).HasColumnName("QTotal");
            });

            modelBuilder.Entity<ViewItemAnalysis>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewItemAnalysis");

                entity.Property(e => e.BatchNo)
                    .IsRequired()
                    .HasMaxLength(12);

                entity.Property(e => e.FExpDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fExpDate");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.Qpurchase).HasColumnName("QPurchase");

                entity.Property(e => e.Qreturn).HasColumnName("QReturn");

                entity.Property(e => e.Qsales).HasColumnName("QSales");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");

                entity.Property(e => e.SubStoreId).HasColumnName("SubStoreID");

                entity.Property(e => e.TransDate).HasColumnType("datetime");

                entity.Property(e => e.TransId).HasColumnName("TransID");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");
            });

            modelBuilder.Entity<ViewItemAnalysisold>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewItemAnalysisold");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.Qpurchase).HasColumnName("QPurchase");

                entity.Property(e => e.Qreturn).HasColumnName("QReturn");

                entity.Property(e => e.Qsales).HasColumnName("QSales");
            });

            modelBuilder.Entity<ViewLc>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewLC");

                entity.Property(e => e.CreditAmount).HasColumnName("Credit_Amount");

                entity.Property(e => e.CreditBankId).HasColumnName("Credit_BankId");

                entity.Property(e => e.CreditDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Credit_Date");

                entity.Property(e => e.CreditDuran).HasColumnName("Credit_Duran");

                entity.Property(e => e.CreditId).HasColumnName("Credit_Id");

                entity.Property(e => e.CreditMethod).HasColumnName("Credit_Method");

                entity.Property(e => e.CreditNumber)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasColumnName("Credit_Number");

                entity.Property(e => e.CreditStatus).HasColumnName("Credit_Status");

                entity.Property(e => e.CreditSupplierId).HasColumnName("Credit_SupplierId");

                entity.Property(e => e.CreditType).HasColumnName("Credit_Type");

                entity.Property(e => e.CustomerId).HasColumnName("CustomerID");

                entity.Property(e => e.KindId).HasColumnName("KindID");
            });

            modelBuilder.Entity<ViewMaintinanceItemInvoice>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewMaintinanceItemInvoice");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.OrderId).HasColumnName("OrderID");
            });

            modelBuilder.Entity<ViewProdIssuedCost>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewProdIssuedCost");

                entity.Property(e => e.AddQ).HasColumnName("addQ");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ProdOrderUserId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("ProdOrderUserID");

                entity.Property(e => e.Qstandard).HasColumnName("QStandard");
            });

            modelBuilder.Entity<ViewRawnk>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewRawnk");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.TypeNameA)
                    .IsRequired()
                    .HasMaxLength(21)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ViewReturnReasonDetail>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewReturnReasonDetails");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCustomerId).HasColumnName("fCustomerID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(512)
                    .HasColumnName("fDesc");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FPrice).HasColumnName("fPrice");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FValue)
                    .HasColumnType("money")
                    .HasColumnName("fValue");

                entity.Property(e => e.ReasonId).HasColumnName("ReasonID");

                entity.Property(e => e.ReturnDocId).HasColumnName("ReturnDocID");
            });

            modelBuilder.Entity<ViewReturnReasonSummary>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewReturnReasonSummary");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCustomerId).HasColumnName("fCustomerID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FDesc)
                    .IsRequired()
                    .HasMaxLength(512)
                    .HasColumnName("fDesc");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FLocalValue).HasColumnName("fLocalValue");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.ReasonId).HasColumnName("ReasonID");

                entity.Property(e => e.ReturnDocId).HasColumnName("ReturnDocID");

                entity.Property(e => e.ReturnInvoiceValue).HasColumnType("decimal(20, 2)");

                entity.Property(e => e.ReturnInvoiceValueLocal).HasColumnType("decimal(20, 2)");
            });

            modelBuilder.Entity<ViewSale>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewSales");

                entity.Property(e => e.CustId).HasColumnName("CustID");

                entity.Property(e => e.CustName)
                    .IsRequired()
                    .HasMaxLength(75);

                entity.Property(e => e.CustNameA)
                    .IsRequired()
                    .HasMaxLength(75);

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.Salestax).HasColumnName("SALESTAX");

                entity.Property(e => e.Type)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.TypeA)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<ViewSalesBranch>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewSalesBranches");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCustomerId).HasColumnName("fCustomerID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FGroupId).HasColumnName("fGroupID");

                entity.Property(e => e.FItemCode).HasColumnName("fItemCode");
            });

            modelBuilder.Entity<ViewSalesByMonth>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewSalesByMonth");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCustomerId).HasColumnName("fCustomerID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FGroupId).HasColumnName("fGroupID");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FQuantityPercent).HasColumnName("fQuantityPercent");
            });

            modelBuilder.Entity<ViewSalesCommission>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewSalesCommission");

                entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FDisc).HasColumnName("fDisc");

                entity.Property(e => e.FDiscVal)
                    .HasColumnType("money")
                    .HasColumnName("fDiscVal");

                entity.Property(e => e.FDiscount).HasColumnName("fDiscount");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FItemCode).HasColumnName("fItemCode");

                entity.Property(e => e.FPrice)
                    .HasColumnType("money")
                    .HasColumnName("fPrice");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");
            });

            modelBuilder.Entity<ViewSalesTax>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewSalesTax");

                entity.Property(e => e.FCommerceTax).HasColumnName("fCommerceTax");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FDiscVal).HasColumnName("fDiscVal");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FInvValue).HasColumnName("fInvValue");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(75)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FTaxVal).HasColumnName("fTaxVal");

                entity.Property(e => e.FTotal)
                    .HasColumnType("money")
                    .HasColumnName("fTotal");
            });

            modelBuilder.Entity<ViewTaskHistory>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewTaskHistory");

                entity.Property(e => e.BigJobName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.CarId).HasColumnName("CarID");

                entity.Property(e => e.EmpId).HasColumnName("EmpID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.HistoryDate).HasColumnType("datetime");

                entity.Property(e => e.JobOrderId).HasColumnName("JobOrderID");
            });

            modelBuilder.Entity<ViewTotalPurchase>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewTotalPurchase");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.FRates).HasColumnName("fRates");

                entity.Property(e => e.FSupId).HasColumnName("fSupID");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.QuantityIn).HasColumnName("QuantityIN");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");
            });

            modelBuilder.Entity<ViewTotalSalesPayment>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewTotalSalesPayment");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.TotalCustomerCashPaymentAr)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("TotalCustomerCashPaymentAR");

                entity.Property(e => e.TotalCustomerCashPaymentPos).HasColumnName("TotalCustomerCashPaymentPOS");

                entity.Property(e => e.TotalCustomerCreditPaymentAr)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("TotalCustomerCreditPaymentAR");

                entity.Property(e => e.TotalCustomerCreditPaymentPos).HasColumnName("TotalCustomerCreditPaymentPOS");

                entity.Property(e => e.TotalSalesPos).HasColumnName("TotalSalesPOS");
            });

            modelBuilder.Entity<ViewVisit>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("viewVisits");

                entity.Property(e => e.CustId).HasColumnName("CustID");

                entity.Property(e => e.DtlId).HasColumnName("DtlID");

                entity.Property(e => e.EmpId).HasColumnName("EmpID");

                entity.Property(e => e.FPost).HasColumnName("fPost");

                entity.Property(e => e.Notes)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.PlanId).HasColumnName("PlanID");

                entity.Property(e => e.SalesOrderId).HasColumnName("SalesOrderID");

                entity.Property(e => e.VisitDate).HasColumnType("datetime");

                entity.Property(e => e.VisitId).HasColumnName("VisitID");

                entity.Property(e => e.VisitTypeId).HasColumnName("VisitTypeID");
            });

            modelBuilder.Entity<ViewallItem>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VIEWAllItems");

                entity.Property(e => e.FGroupId).HasColumnName("fGroupID");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FStoreId).HasColumnName("fStoreID");

                entity.Property(e => e.FSubStoreId).HasColumnName("fSubStoreID");
            });

            modelBuilder.Entity<ViewbankAccountFacilityTransaction>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VIEWBankAccountFacilityTransaction");

                entity.Property(e => e.BankAccountFacilityId).HasColumnName("BankAccountFacilityID");

                entity.Property(e => e.FAccNo)
                    .HasMaxLength(50)
                    .HasColumnName("fAccNo");

                entity.Property(e => e.FBankId).HasColumnName("fBankID");

                entity.Property(e => e.FCurId).HasColumnName("fCurID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FId)
                    .HasMaxLength(50)
                    .HasColumnName("fID");

                entity.Property(e => e.FValue).HasColumnName("fValue");

                entity.Property(e => e.TypeId).HasColumnName("TypeID");
            });

            modelBuilder.Entity<ViewbldGenerateInvoice>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("ViewbldGenerateInvoice");

                entity.Property(e => e.ContractId).HasColumnName("ContractID");

                entity.Property(e => e.CustId).HasColumnName("CustID");

                entity.Property(e => e.FBuildingId).HasColumnName("fBuildingID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FRemain)
                    .HasColumnType("money")
                    .HasColumnName("fRemain");

                entity.Property(e => e.FType)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("fType");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FVal)
                    .HasColumnType("money")
                    .HasColumnName("fVal");

                entity.Property(e => e.InstId).HasColumnName("InstID");
            });

            modelBuilder.Entity<Viewcashier>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VIEWCashier");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FValue).HasColumnName("fValue");
            });

            modelBuilder.Entity<Viewcosting>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VIEWCosting");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FPosted).HasColumnName("fPosted");

                entity.Property(e => e.FStoreOut).HasColumnName("fStoreOut");

                entity.Property(e => e.FSubStoreOut).HasColumnName("fSubStoreOut");

                entity.Property(e => e.FType).HasColumnName("fType");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");
            });

            modelBuilder.Entity<ViewhelpSalesByItemPrice>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VIEWHelpSalesByItemPrice");

                entity.Property(e => e.FItemCode).HasColumnName("fItemCode");

                entity.Property(e => e.FPrice)
                    .HasColumnType("money")
                    .HasColumnName("fPrice");
            });

            modelBuilder.Entity<ViewimItemUnitFeature>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VIEWImItemUnitFeature");

                entity.Property(e => e.FBarCode)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fBarCode");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");
            });

            modelBuilder.Entity<ViewlabourCost>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VIEWLabourCost");
            });

            modelBuilder.Entity<ViewmanCompareItemProduced>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VIEWmanCompareItemProduced");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FQuantityProduced).HasColumnName("fQuantityProduced");

                entity.Property(e => e.FQuantityRejected).HasColumnName("fQuantityRejected");

                entity.Property(e => e.ItemProducedId).HasColumnName("ItemProducedID");

                entity.Property(e => e.OrderId).HasColumnName("OrderID");

                entity.Property(e => e.StatusId).HasColumnName("StatusID");
            });

            modelBuilder.Entity<ViewmanCompareItemUsed>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VIEWmanCompareItemUsed");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.OrderId).HasColumnName("OrderID");

                entity.Property(e => e.Qadd).HasColumnName("QAdd");

                entity.Property(e => e.Qdiff).HasColumnName("QDiff");

                entity.Property(e => e.Qretunred).HasColumnName("QRetunred");

                entity.Property(e => e.Qstandard).HasColumnName("QStandard");

                entity.Property(e => e.Qused).HasColumnName("QUsed");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");
            });

            modelBuilder.Entity<ViewmanCostofItemUsed>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VIEWmanCostofItemUsed");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.ItemProducedId).HasColumnName("ItemProducedID");

                entity.Property(e => e.OrderId).HasColumnName("OrderID");

                entity.Property(e => e.Qused).HasColumnName("QUsed");

                entity.Property(e => e.UnitId).HasColumnName("UnitID");
            });

            modelBuilder.Entity<ViewmanSalesOrder>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VIEWManSalesOrder");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCustId).HasColumnName("fCustID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FInvValue).HasColumnName("fInvValue");
            });

            modelBuilder.Entity<ViewmanStepCost>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VIEWmanStepCost");

                entity.Property(e => e.BDone).HasColumnName("bDone");

                entity.Property(e => e.Barcode)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.FromTime).HasColumnType("datetime");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.OrderId).HasColumnName("OrderID");

                entity.Property(e => e.StepId).HasColumnName("StepID");

                entity.Property(e => e.ToTime).HasColumnType("datetime");
            });

            modelBuilder.Entity<Viewrent>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VIEWRent");

                entity.Property(e => e.ContractDate).HasColumnType("datetime");

                entity.Property(e => e.ContractId).HasColumnName("ContractID");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FPriceRent).HasColumnName("fPriceRent");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ReturnDate).HasColumnType("datetime");

                entity.Property(e => e.ReturnDocId).HasColumnName("ReturnDocID");
            });

            modelBuilder.Entity<ViewsalesByItemPrice>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VIEWSalesByItemPrice");

                entity.Property(e => e.FItemCode).HasColumnName("fItemCode");

                entity.Property(e => e.FPrice)
                    .HasColumnType("money")
                    .HasColumnName("fPrice");
            });

            modelBuilder.Entity<ViewzeroItemHelp>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VIEWZeroItemHelp");

                entity.Property(e => e.ActiveComponentId).HasColumnName("ActiveComponentID");

                entity.Property(e => e.CatalogNo)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.FActive).HasColumnName("fActive");

                entity.Property(e => e.FBarCode)
                    .HasMaxLength(15)
                    .HasColumnName("fBarCode");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FCanDiscounted).HasColumnName("fCanDiscounted");

                entity.Property(e => e.FConditionPhotoPath)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fConditionPhotoPath");

                entity.Property(e => e.FConditionPhotoPath2)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fConditionPhotoPath2");

                entity.Property(e => e.FConditionPhotoPath3)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fConditionPhotoPath3");

                entity.Property(e => e.FCustody).HasColumnName("fCustody");

                entity.Property(e => e.FCustomerId).HasColumnName("fCustomerID");

                entity.Property(e => e.FDeleted).HasColumnName("fDeleted");

                entity.Property(e => e.FDescription)
                    .HasMaxLength(1024)
                    .HasColumnName("fDescription");

                entity.Property(e => e.FDiscMoney).HasColumnName("fDiscMoney");

                entity.Property(e => e.FDiscPercent).HasColumnName("fDiscPercent");

                entity.Property(e => e.FDiscTakeItem).HasColumnName("fDiscTakeItem");

                entity.Property(e => e.FDiscTakeMony).HasColumnName("fDiscTakeMony");

                entity.Property(e => e.FDiscount)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("fDiscount");

                entity.Property(e => e.FEmpId).HasColumnName("fEmpID");

                entity.Property(e => e.FExrtaCost)
                    .HasColumnType("money")
                    .HasColumnName("fExrtaCost");

                entity.Property(e => e.FGroupId).HasColumnName("fGroupID");

                entity.Property(e => e.FGrouped).HasColumnName("fGrouped");

                entity.Property(e => e.FHasExpireDate).HasColumnName("fHasExpireDate");

                entity.Property(e => e.FHighPoint).HasColumnName("fHighPoint");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FId2)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasColumnName("fID2");

                entity.Property(e => e.FIdSupplier)
                    .HasMaxLength(50)
                    .HasColumnName("fIdSupplier");

                entity.Property(e => e.FImportConditions)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fImportConditions");

                entity.Property(e => e.FImportConditions2)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fImportConditions2");

                entity.Property(e => e.FImportConditions3)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasColumnName("fImportConditions3");

                entity.Property(e => e.FItmAlt1).HasColumnName("fItmAlt1");

                entity.Property(e => e.FItmAlt2).HasColumnName("fItmAlt2");

                entity.Property(e => e.FItmAlt3).HasColumnName("fItmAlt3");

                entity.Property(e => e.FLocation).HasColumnName("fLocation");

                entity.Property(e => e.FMaxSales).HasColumnName("fMaxSales");

                entity.Property(e => e.FMinExpDays).HasColumnName("fMinExpDays");

                entity.Property(e => e.FName)
                    .HasMaxLength(255)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(255)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FNature).HasColumnName("fNature");

                entity.Property(e => e.FNonCountable).HasColumnName("fNonCountable");

                entity.Property(e => e.FOpenningBalance).HasColumnName("fOpenningBalance");

                entity.Property(e => e.FPackagePrice)
                    .HasColumnType("money")
                    .HasColumnName("fPackagePrice");

                entity.Property(e => e.FQuant).HasColumnName("fQuant");

                entity.Property(e => e.FReOrderPoint).HasColumnName("fReOrderPoint");

                entity.Property(e => e.FRepDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fRepDate");

                entity.Property(e => e.FReplicated).HasColumnName("fReplicated");

                entity.Property(e => e.FSaftyPoint).HasColumnName("fSaftyPoint");

                entity.Property(e => e.FService).HasColumnName("fService");

                entity.Property(e => e.FSupplierId).HasColumnName("fSupplierID");

                entity.Property(e => e.FTax)
                    .HasColumnType("decimal(18, 0)")
                    .HasColumnName("fTax");

                entity.Property(e => e.FTransAction).HasColumnName("fTransAction");

                entity.Property(e => e.FTransed).HasColumnName("fTransed");

                entity.Property(e => e.FUnitPrice)
                    .HasColumnType("money")
                    .HasColumnName("fUnitPrice");

                entity.Property(e => e.FUnitType)
                    .HasMaxLength(20)
                    .HasColumnName("fUnitType");

                entity.Property(e => e.FWeight)
                    .HasMaxLength(30)
                    .HasColumnName("fWeight");

                entity.Property(e => e.Factory)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.FactoryId).HasColumnName("FactoryID");

                entity.Property(e => e.HasSn).HasColumnName("HasSN");

                entity.Property(e => e.ItemPicPath)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.Nickname)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Origin)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.OriginId).HasColumnName("OriginID");

                entity.Property(e => e.PageNo)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.PartNo)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.ProdTypeId).HasColumnName("ProdTypeID");

                entity.Property(e => e.Purchaseprice).HasColumnType("money");

                entity.Property(e => e.ScalarValueA)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.ScalarValueE)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.SectionId).HasColumnName("SectionID");

                entity.Property(e => e.Size)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Sorting)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.UnifiedId).HasColumnName("UnifiedID");
            });

            modelBuilder.Entity<VwAgentStatment>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwAgentStatment");

                entity.Property(e => e.AgentId).HasColumnName("AgentID");

                entity.Property(e => e.Credit).HasColumnName("credit");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.Id).HasColumnName("ID");
            });

            modelBuilder.Entity<VwCostForStoreOne>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwCostForStoreOne");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FItemCode).HasColumnName("fItemCode");
            });

            modelBuilder.Entity<VwGlFinalList>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwGlFinalList");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .HasMaxLength(50)
                    .HasColumnName("fNameA");

                entity.Property(e => e.SumCbefore)
                    .HasColumnType("money")
                    .HasColumnName("SumCBefore");

                entity.Property(e => e.SumCtrans)
                    .HasColumnType("money")
                    .HasColumnName("SumCTrans");

                entity.Property(e => e.SumDbefore)
                    .HasColumnType("money")
                    .HasColumnName("SumDBefore");

                entity.Property(e => e.SumDtrans)
                    .HasColumnType("money")
                    .HasColumnName("SumDTrans");
            });

            modelBuilder.Entity<VwItemBalance>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwItemBalances");

                entity.Property(e => e.FExpDate).HasColumnName("fExpDate");

                entity.Property(e => e.FQuantity).HasColumnName("fQuantity");

                entity.Property(e => e.GroupId).HasColumnName("GroupID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");
            });

            modelBuilder.Entity<VwItemsUnit>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwItemsUnits");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FRate).HasColumnName("fRate");

                entity.Property(e => e.FRates).HasColumnName("fRates");
            });

            modelBuilder.Entity<VwNegativeBalance>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwNegativeBalance");

                entity.Property(e => e.FId).HasColumnName("fID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");
            });

            modelBuilder.Entity<VwReorderPoint>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwReorderPoint");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");

                entity.Property(e => e.StoreId).HasColumnName("StoreID");
            });

            modelBuilder.Entity<VwSalesByCust>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VwSalesByCust");

                entity.Property(e => e.CustId).HasColumnName("CustID");

                entity.Property(e => e.CustName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.CustType).HasMaxLength(50);

                entity.Property(e => e.Dist).HasMaxLength(150);

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");
            });

            modelBuilder.Entity<VwStockByItem>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwStockByItem");

                entity.Property(e => e.ItemId).HasColumnName("ItemID");
            });

            modelBuilder.Entity<VwTotalCost>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwTotalCost");

                entity.Property(e => e.FCostRate).HasColumnName("fCostRate");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");
            });

            modelBuilder.Entity<VwTotalPurchase>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwTotalPurchases");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FSupId).HasColumnName("fSupID");
            });

            modelBuilder.Entity<VwTotalSale>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwTotalSales");

                entity.Property(e => e.FCustomerId).HasColumnName("fCustomerID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FItemCode).HasColumnName("fItemCode");

                entity.Property(e => e.FPathId).HasColumnName("fPathID");

                entity.Property(e => e.UnitPrice).HasColumnType("money");
            });

            modelBuilder.Entity<VwTotalSalesHabib>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwTotalSalesHabib");

                entity.Property(e => e.BranchId).HasColumnName("BranchID");

                entity.Property(e => e.FCustomerId).HasColumnName("fCustomerID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FItemCode).HasColumnName("fItemCode");

                entity.Property(e => e.FPathId).HasColumnName("fPathID");

                entity.Property(e => e.SupplierId).HasColumnName("SupplierID");

                entity.Property(e => e.UnitPrice).HasColumnType("money");
            });

            modelBuilder.Entity<VwTotalSalesSupp>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwTotalSalesSupp");

                entity.Property(e => e.FCustomerId).HasColumnName("fCustomerID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FItemCode).HasColumnName("fItemCode");
            });

            modelBuilder.Entity<VwTotalSalesWithReturn>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwTotalSalesWithReturn");

                entity.Property(e => e.BranchId).HasColumnName("BranchID");

                entity.Property(e => e.FCustomerId).HasColumnName("fCustomerID");

                entity.Property(e => e.FDate)
                    .HasColumnType("datetime")
                    .HasColumnName("fDate");

                entity.Property(e => e.FInvId).HasColumnName("fInvID");

                entity.Property(e => e.FItemCode).HasColumnName("fItemCode");

                entity.Property(e => e.FPathId).HasColumnName("fPathID");

                entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            });

            modelBuilder.Entity<VwTransReturn>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vwTransReturn");

                entity.Property(e => e.AvailabeQuantity).HasColumnName("Availabe Quantity");

                entity.Property(e => e.BatchNo)
                    .IsRequired()
                    .HasMaxLength(12);

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(512);

                entity.Property(e => e.DocCode).HasColumnName("Doc. Code");

                entity.Property(e => e.ExpiryDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Expiry Date");

                entity.Property(e => e.FIdSupplier)
                    .HasMaxLength(50)
                    .HasColumnName("fIdSupplier");

                entity.Property(e => e.FItemTax).HasColumnName("fItemTax");

                entity.Property(e => e.FName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fName");

                entity.Property(e => e.FNameA)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fNameA");

                entity.Property(e => e.FPrice).HasColumnName("fPrice");

                entity.Property(e => e.FStoreIn).HasColumnName("fStoreIN");

                entity.Property(e => e.FSubStoreIn).HasColumnName("fSubStoreIN");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.FromStore)
                    .HasMaxLength(40)
                    .HasColumnName("From Store");

                entity.Property(e => e.FromSubStore)
                    .HasMaxLength(40)
                    .HasColumnName("From Sub Store");

                entity.Property(e => e.ItemId).HasColumnName("Item ID");

                entity.Property(e => e.ItemName)
                    .HasMaxLength(255)
                    .HasColumnName("Item Name");

                entity.Property(e => e.MeasureUnit)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("Measure Unit");

                entity.Property(e => e.RetDocCode).HasColumnName("Ret. Doc. Code");

                entity.Property(e => e.StoreReturn).HasMaxLength(40);

                entity.Property(e => e.SubStoreRetuen).HasMaxLength(40);

                entity.Property(e => e.ToStore)
                    .HasMaxLength(40)
                    .HasColumnName("To Store");

                entity.Property(e => e.ToSubStore)
                    .HasMaxLength(40)
                    .HasColumnName("To Sub Store");

                entity.Property(e => e.إلىالمخزن)
                    .HasMaxLength(40)
                    .HasColumnName("إلى المخزن");

                entity.Property(e => e.إلىالمخزنالفرعى)
                    .HasMaxLength(40)
                    .HasColumnName("إلى المخزن الفرعى");

                entity.Property(e => e.اسمالصنف)
                    .HasMaxLength(255)
                    .HasColumnName("اسم الصنف");

                entity.Property(e => e.منالمخزنالفرعى)
                    .HasMaxLength(40)
                    .HasColumnName("من المخزن الفرعى");

                entity.Property(e => e.منالمخـزن)
                    .HasMaxLength(40)
                    .HasColumnName("من المخـزن");

                entity.Property(e => e.وحدةالقياس)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("وحدة القياس");
            });

            modelBuilder.Entity<VwinOutSummationQuantity>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VWInOutSummationQuantity");

                entity.Property(e => e.FBarCode)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fBarCode");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.QuantityIn).HasColumnName("QuantityIN");
            });

            modelBuilder.Entity<VwinOutSummationQuantityArabi>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VWInOutSummationQuantity_Arabi");

                entity.Property(e => e.FBarCode)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fBarCode");

                entity.Property(e => e.FBranchId).HasColumnName("fBranchID");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");
            });

            modelBuilder.Entity<VwinOutSummationQuantityInventory>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VWInOutSummationQuantityInventory");

                entity.Property(e => e.FBarCode)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("fBarCode");

                entity.Property(e => e.FItemId).HasColumnName("fItemID");

                entity.Property(e => e.FUnitId).HasColumnName("fUnitID");

                entity.Property(e => e.FeatureId).HasColumnName("FeatureID");

                entity.Property(e => e.QuantityIn).HasColumnName("QuantityIN");
            });

            modelBuilder.Entity<VwitemAvarageCost>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VWItemAvarageCost");

                entity.Property(e => e.FitemId).HasColumnName("fitemID");
            });

            modelBuilder.Entity<WeavingType>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");
            });

            modelBuilder.Entity<WithdrawType>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ArabicName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.EnglishName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('')");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);


        public IEnumerable<dynamic> GetDynamicResult(string commandText, params SqlParameter[] parameters)
        {
            // Get the connection from DbContext
            var connection = this.Database.GetDbConnection();

            // Open the connection if isn't open
            if (connection.State != System.Data.ConnectionState.Open)
                connection.Open();

            using (var command = connection.CreateCommand())
            {
                command.CommandText = commandText;
                command.Connection = connection;

                if (parameters?.Length > 0)
                {
                    foreach (var parameter in parameters)
                    {
                        command.Parameters.Add(parameter);
                    }
                }

                using (var dataReader = command.ExecuteReader())
                {
                    // List for column names
                    var names = new List<string>();

                    if (dataReader.HasRows)
                    {
                        // Add column names to list
                        for (var i = 0; i < dataReader.VisibleFieldCount; i++)
                        {
                            names.Add(dataReader.GetName(i));
                        }

                        while (dataReader.Read())
                        {
                            // Create the dynamic result for each row
                            var result = new ExpandoObject() as IDictionary<string, object>;

                            foreach (var name in names)
                            {
                                // Add key-value pair
                                // key = column name
                                // value = column value
                                result.Add(name, dataReader[name]);
                            }

                            yield return result;
                        }
                    }
                }
            }
        }
    }
}

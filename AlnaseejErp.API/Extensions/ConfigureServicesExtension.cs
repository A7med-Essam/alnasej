using AlnaseejErp.Core.MapperConfiguration;
using AlnaseejErp.Core.Repositories.AccountingManagement;
using AlnaseejErp.Core.Repositories.Administration;
using AlnaseejErp.Core.Repositories.InventoryManagement;
using AlnaseejErp.Core.Repositories.MainSystem;
using AlnaseejErp.Core.Repositories.OfferManagement;
using AlnaseejErp.Core.Repositories.ProductionManagement;
using AlnaseejErp.Core.Repositories.ProductManagement;
using AlnaseejErp.Core.Repositories.SalesManagment;
using AlnaseejErp.Core.Services.AccountingManagement;
using AlnaseejErp.Core.Services.AccountingManagement.Abstraction;
using AlnaseejErp.Core.Services.AccountingManagement.Implementation;
using AlnaseejErp.Core.Services.AccountingManagement.ListOfValues.Abstraction;
using AlnaseejErp.Core.Services.AccountingManagement.ListOfValues.Implementation;
using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Core.Services.Administration.Implementation;
using AlnaseejErp.Core.Services.Administration.ListOfValues.Abstraction;
using AlnaseejErp.Core.Services.Administration.ListOfValues.Implementation;
using AlnaseejErp.Core.Services.AuthService.Abstraction;
using AlnaseejErp.Core.Services.AuthService.Implementation;
using AlnaseejErp.Core.Services.InventoryManagement;
using AlnaseejErp.Core.Services.InventoryManagement.Abstraction;
using AlnaseejErp.Core.Services.InventoryManagement.Implementation;
using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Core.Services.MainSystem.Implementation;
using AlnaseejErp.Core.Services.MultiVendor.Abstraction;
using AlnaseejErp.Core.Services.MultiVendor.Implementation;
using AlnaseejErp.Core.Services.OfferManagement.Abstraction;
using AlnaseejErp.Core.Services.OfferManagement.Implementation;
using AlnaseejErp.Core.Services.ProductionManagment.Abstraction;
using AlnaseejErp.Core.Services.ProductionManagment.Implementation;
using AlnaseejErp.Core.Services.ProductManagement.Abstraction;
using AlnaseejErp.Core.Services.ProductManagement.Implementation;
using AlnaseejErp.Core.Services.SalesManagement.Implementation;
using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Core.Services.SalesManagment.Implementation;
using AlnaseejErp.Core.Services.SalesReports.Abstraction;
using AlnaseejErp.Core.Services.SalesReports.Implementation;
using AlnaseejErp.Domain.Abstraction.AccountingManagement;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Abstraction.OfferManagment;
using AlnaseejErp.Domain.Abstraction.OfferMangment;
using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Domain.MultiVendorEntities;
using AlnaseejErp.Shared.RequestAndResponse;
using AlnaseejErp.Shared.UnitOfWork;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Reflection;
using System.Text;

namespace AlnaseejErp.API.Extensions
{
    public static class ConfigureServicesExtension
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services,
            IConfiguration configuration)
        {
            services.DatabaseConfig(configuration);
            services.RegisterRepositories();
            services.RegisterServices();
            services.AuthenticationConfig(configuration);
            services.RegisterHttpClient();
            services.AddAutoMapper(Assembly.GetAssembly(typeof(MapperConfig)));
            services.AddSwaggerConfig(configuration);
            services.AddCors();
            return services;
        }

        private static void AuthenticationConfig(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey =
                        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:JwtSecretKey"])),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });
        }

        private static void DatabaseConfig(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<DbContext, ERP_TestContext>();
            services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork<ERP_TestContext>));


            services.AddDbContext<ERP_TestContext>(options =>
            {
                options.UseSqlServer(configuration["ConnectionStrings:SqlServerConnectionString"]);
            });
            services.AddDbContext<MultiVendorContext>(options =>
            {
                //options.UseSqlServer(configuration["ConnectionStrings:SqlServerConnectionStringMultiVendor"]);
            });

        }

        private static void RegisterRepositories(this IServiceCollection services)
        {
            services.AddTransient<IUserGroupsRepository, UserGroupsRepository>();
            services.AddTransient<IUsersRepository, UsersRepository>();
            services.AddTransient<IUserStoresRepository, UserStoresRepository>();
            services.AddTransient<IStoreRepository, StoreRepository>();
            services.AddTransient<ISPAdministrationRepository, SPAdministrationRepository>();
            services.AddTransient<IUserBranchesRepository, UserBranchesRepository>();
            services.AddTransient<ITblPagesFieldRepository, TblPagesFieldRepository>();
            services.AddTransient<IPermissionHeadRepository, PermissionHeadRepository>();
            services.AddTransient<IGroupPermissionRepository, GroupPermissionRepository>();
            services.AddTransient<IModelPriceSettingRepository, ModelPriceSettingRepository>();
            services.AddTransient<IUserCashRepository, UserCashRepository>();
            services.AddTransient<IUserBankAccountRepository, UserBankAccountRepository>();
            services.AddTransient<IUserPrivilegeRepository, UserPrivilegeRepository>();
            services.AddTransient<ICountryRepository, CountryRepository>();
            services.AddTransient<ICityRepository, CityRepository>();
            services.AddTransient<ICompanyRepository, CompanyRepository>();
            services.AddTransient<IBranchesRepository, BranchesRepository>();
            services.AddTransient<ICustomerRepository, CustomerRepository>();
            services.AddTransient<ILocationRepository, LocationRepository>();
            services.AddTransient<IItemRepository, ItemRepository>();
            services.AddTransient<IItemTypeRepository, ItemTypeRepository>();
            services.AddTransient<IImItemUnitFeatureRepository, ImItemUnitFeatureRepository>();
            services.AddTransient<ISPMainSystemRepository, SPMainSystemRepository>();
            services.AddTransient<IDepartmentRepository, DepartmentRepository>();
            services.AddTransient<IRepository<EmbroideryPriceSettingsDto>, Repository<EmbroideryPriceSettingsDto>>();
            services.AddTransient<IStateRepository, StateRepository>();
            services.AddTransient<ISupplierRepository, SupplierRepository>();
            services.AddTransient<ICompanySettingRepository, CompanySettingRepository>();
            services.AddTransient<IEmployeeRepository, EmployeeRepository>();
            services.AddTransient<IMeasurementUnitRepository, MeasurementUnitRepository>();
            services.AddTransient<IUnitsConversionRepository, UnitsConversionRepository>();
            services.AddTransient<IUserItemGroupRepository, UserItemGroupRepository>();
            services.AddTransient<IGroupRepository, GroupRepository>();
            services.AddTransient<ITransInHdrRepository, TransInHdrRepository>();
            services.AddTransient<ITransInHdlRepository, TransInHdlRepository>();
            services.AddTransient<ISPInventoryManagementRepository, SPInventoryManagementRepository>();
            services.AddTransient<IGroupRepository, GroupRepository>();
            services.AddTransient<INationalityRepository, NationalityRepository>();
            services.AddTransient<INominationTypeRepository, NominationTypeRepository>();
            services.AddTransient<ISocialStatusRepository, SocialStatusRepository>();
            services.AddTransient<IAccountRepository, AccountRepository>();
            services.AddTransient<ICostingTypeRepository, CostingTypeRepository>();
            services.AddTransient<IStoreTypeRepository, StoreTypeRepository>();
            services.AddTransient<ISectionRepository, SectionRepository>();
            services.AddTransient<IWithdrawTypeRepository, WithdrawTypeRepository>();
            services.AddTransient<ICostRepository, CostRepository>();
            services.AddTransient<IInventoryHdrRepository, InventoryHdrRepository>();
            services.AddTransient<IInventoryDtlRepository, InventoryDtlRepository>();
            services.AddTransient<IItemsStoresRepository, ItemsStoresRepository>();
            services.AddTransient<IOfferTypeRepository, OfferTypeRepository>();
            services.AddTransient<IOfferReasonRepository, OfferReasonRepository>();
            services.AddTransient<IItemsOfferRepository, ItemsOfferRepository>();
            services.AddTransient<IGroupOfferRepository, GroupOfferRepository>();
            services.AddTransient<IManItemForProductionDtlRepostiory, ManItemForProductionDtlRepostiory>();
            services.AddTransient<IProductionLineRepository, ProductionLineRepository>();
            services.AddTransient<IManCostRepository, ManCostRepository>();
            services.AddTransient<IManItemForProductionRepository, ManItemForProductionRepository>();
            services.AddTransient<IManOrderHdrRecieveRepository, ManOrderHdrReceiveRepository>();
            services.AddTransient<IButtonOptionsRepository, ButtonOptionsRepository>();
            services.AddTransient<ICollaroptionsRepository, CollaroptionsRepository>();
            services.AddTransient<IHashwaoptionsRepository, HashwaoptionsRepository>();
            services.AddTransient<IKabakOptionRepository, KabakOptionsRepository>();
            services.AddTransient<IPocketOptionRepository, PocketOptionsRepository>();
            services.AddTransient<IProductionOperationsTypeRepository, ProductionOperationsTypeRepository>();
            services.AddTransient<IProductionSettingRepository, ProductionSettingRepository>();
            services.AddTransient<IProductionWorkerCategoryRepository, ProductionWorkerCategoryRepository>();
            services.AddTransient<IProductionOperationRepository, ProductionOperationRepository>();
            services.AddTransient<IProductionWorkerRepository, ProductionWorkerRepository>();
            services.AddTransient<IProductionLineRepository, ProductionLineRepository>();
            services.AddTransient<IProductionOperationWorkerRepository, ProductionOperationWorkerRepository>();
            services.AddTransient<IManCostRepository, ManCostRepository>();
            services.AddTransient<ISalesReportServices, SalesReportServices>();
            services.AddTransient<ISidePocketOptionsRepository, SidePocketOptionsRepository>();
            services.AddTransient<ISleeveJabzourOptionsRepository, SleeveJabzourOptionsRepository>();
            services.AddTransient<ISleeveOptionsRepository, SleeveOptionsRepository>();
            services.AddTransient<ITaktakOptionRepository, TaktakOptionsRepository>();
            services.AddTransient<IThobeAccessoryRepository, ThobeAccessoryRepository>();
            services.AddTransient<IZarzoorOptionRepository, ZarzoorOptionsRepository>();
            services.AddTransient<ISalesOrderTypesRepository, SalesOrderTypesRepository>();
            services.AddTransient<IManItemPropertyRepository, ManItemPropertyRepository>();
            services.AddTransient<ISizeManSearchDtlRepository, SizeManSearchDtlRepository>();
            services.AddTransient<ISizeManSearchRepository, SizeManSearchRepository>();
            services.AddTransient<IThobeSizesRepository, ThobeSizesRepository>();
            services.AddTransient<IItemRepository, ItemOptionsRepository>();
            services.AddTransient<ITatreezOptionsRepository, TatreezeOptionsRepository>();
            services.AddTransient<IModelTypeRepository, ModelTypeRepository>();
            services.AddTransient<IModelTypeDetailRepository, ModelTypeDetailRepository>();
            services.AddTransient<ISPProductionReportsRepository, SPProductionReportsRepository>();
            services.AddTransient<IProductionReportsServices, ProductionReportsServices>();
            services.AddTransient<ISPInventoryRepository, SPInventoryRepository>();
            services.AddTransient<IAccountSystemRepository, AccountSystemRepository>();
            services.AddTransient<ISubAccountSystemRepository, SubAccountSystemRepository>();
            services.AddTransient<ICurrencyRepository, CurrencyRepository>();
            services.AddTransient<IJournalHdrRepository, JournalHdrRepository>();
            services.AddTransient<IJournalTypeRepository, JournalTypeRepository>();
            services.AddTransient<IJournalDtlRepository, JournalDtlRepository>();
            services.AddTransient<ISpProductManagementRepository, SpProductManagementRepository>();
            services.AddTransient<ISpSelectCustomMadeOrderRawQuantity, SpSelectCustomMadeOrderRawQuantity>();
            services.AddTransient<IManItemForProductionRepository, ManItemForProductionRepository>();
            services.AddTransient<IManItemForProductionDtlRepostiory, ManItemForProductionDtlRepostiory>();
            services.AddTransient<ITransferHdrRepository, TransferHdrRepository>();
            services.AddTransient<IGLSettingsRepository, GLSettingsRepository>();
            services.AddTransient<ITransferDtlRepository, TransferDtlRepository>();
            services.AddTransient<IProductionWorkersOrderRepository, ProductionWorkersOrderRepository>();
            services.AddTransient<ISubStoreRepository, SubStoreRepository>();
            services.AddTransient<IManCostRepository, ManCostRepository>();
            services.AddTransient<IManItemProductionCostRepostiory, ManItemProductionCostRepostiory>();
            services.AddTransient<ISp_tblTransOutHdrSalesOrderInvoiceRepository, SP_tblTransOutHdrSalesOrderInvoiceRepository>();
            services.AddTransient<ISp_tblTransOutDTL_SelectEmbroideryRepository, SP_tblTransOutDtl_SelectEmbroideryRepository>();
            services.AddTransient<ICachTypeRepository, CachTypeRepository>();
            services.AddTransient<ISPSalesManagementRepository, SPSalesManagementRepository>();
            services.AddTransient<ISalesOrdersHdrRepository, SalesOrdersHdrRepository>();
            services.AddTransient<IArApPrePaidRepository, ArApPrePaidRepository>();
            services.AddTransient<ICashRepository, CashRepository>();
            services.AddTransient<ICashTransRepository, CashTransRepository>();
            services.AddTransient<ITransReturnHDRRepository, TransReturnHDRRepository>();
            services.AddTransient<ITransReturnDtlRepository, TransReturnDtlRepository>();
            services.AddTransient<ISalesOrdersReadyDtlRepository, SalesOrdersReadyDtlRepository>();
            services.AddTransient<ITransOutHdrRepository, TransOutHdrRepository>();
            services.AddTransient<ITransOutDtlRepository, TransOutDtlRepository>();
            services.AddTransient<ITransOutBomRepository, TransOutBomRepository>();
            services.AddTransient<IManRawMaterialRepository, ManRawMaterialRepository>();
            services.AddTransient<IManOrderHdrRepository, ManOrderHdrRepository>();
            services.AddTransient<IManOrderDtlRepository, ManOrderDtlRepository>();
            services.AddTransient<IManOrderDtlBarcodeRepository, ManOrderDtlBarcodeRepository>();
            services.AddTransient<IProductionOrderStatusRepository, ProductionOrderStatusRepository>();
            services.AddTransient<IProductionSettingRepository, ProductionSettingRepository>();
            services.AddTransient<IManItemForProductionDtlRepository, ManItemForProductionDtlRepository>();
            services.AddTransient<ISPProductionManagementRepository, SPProductionManagementRepository>();
            services.AddTransient<ISP_ProductionWorkers_SelectByOrderIDRepository, SP_ProductionWorkers_SelectByOrderIDRepository>();
            services.AddTransient<ISP_OrderItemsProduced_ByOrderIDRepository, SP_OrderItemsProduced_ByOrderIDRepository>();
            services.AddTransient<IArApNotificationRepository, ArApNotificationRepository>();
            services.AddTransient<IFabricTypeRepository, FabricTypeRepository>();
            services.AddTransient<ITransOutManRepository, TransOutManRepository>();
            services.AddTransient<ISPReceiveProductionOrdersRepository, SPReceiveProductionOrdersRepository>();
            services.AddTransient<ISPUpdateItemStoreRepository, SPUpdateItemStoreRepository>();
            services.AddTransient<IItemsRepository, ItemsRepository>();
            services.AddTransient<ITatreezeOptionsRepository, TatreezeOptionRepository>();
            services.AddTransient<IThobeModelOptionsRepository, ThobeModelOptionsRepository>();
            services.AddTransient<IUserRepository, UserRepository>();
            services.AddTransient<IManOrderTypeRepository, ManOrderTypeRepository>();
            services.AddTransient<ISP_tblTransOutHDR_ModelSalesRepository, SP_tblTransOutHDR_ModelSalesRepository>();
            services.AddTransient<ISP_tblTransOutHDR_DetailsCostRepository, SP_tblTransOutHDR_DetailsCostRepository>();
            services.AddTransient<ISP_tblTransOutHDR_FabricSalesRepository, SP_tblTransOutHDR_FabricSalesRepository>();
            services.AddTransient<ISP_tblTransOutHDR_ModelSalesRepository, SP_tblTransOutHDR_ModelSalesRepository>();
            services.AddTransient<ISP_tblTransOutHDR_SelectSalesShiftRepository, SP_tblTransOutHDR_SelectSalesShiftRepository>();
            services.AddTransient<ISP_tblTransOutHDR_SalesmanCommissionRepository, SP_tblTransOutHDR_SalesmanCommissionRepository>();
            services.AddTransient<ISP_tblTransOutHDR_SalesManSummaryRepository, SP_tblTransOutHDR_SalesManSummaryRepository>();
            services.AddTransient<IInvoiceRepository, InvoiceRepository>();
            services.AddTransient<IPurchasePriceRepository, PurchasePriceRepository>();
            services.AddTransient<ISP_tblTransOutHDR_BranchFabricConsumptionRepository, SP_tblTransOutHDR_BranchFabricConsumptionRepository>();
            services.AddTransient<ISP_tblTransOutHDR_CustomerSummaryRepository, SP_tblTransOutHDR_CustomerSummaryRepository>();
            services.AddTransient<ISP_tblTransOutHDR_RequestedChangeSizeRepository, SP_tblTransOutHDR_RequestedChangeSizeRepository>();
            services.AddTransient<ISP_tblTransOutHDR_GroupSummaryRepository, SP_tblTransOutHDR_GroupSummaryRepository>();
            services.AddTransient<ISP_SalesStatisticsRepository, SP_SalesStatisticsRepository>();
            services.AddTransient<ISP_tblTransOutHDR_SalesOrderRepository, SP_tblTransOutHDR_SalesOrderRepository>();
            services.AddTransient<ISP_tblTransOutHDR_CustomerDeliveryRepository, SP_tblTransOutHDR_CustomerDeliveryRepository>();
            services.AddTransient<IAccountGroupsRepository, AccountGroupsRepository>();
            services.AddTransient<IManItemForProductionModelTypeDtlRepository, ManItemForProductionModelTypeDtlRepository>();
            services.AddTransient<ISmsOutRepository, SmsOutRepository>();

            #region AccountingManagment
            services.AddTransient<ICostCenterRepository, CostCenterRepository>();
            services.AddTransient<IAccountGroupRepository, AccountGroupRepository>();
            services.AddTransient<IAccountAnalysisTypeRepository, AccountAnalysisTypeRepository>();
            services.AddTransient<IAccountCloseTypeRepository, AccountCloseTypeRepository>();
            services.AddTransient<IAccountTypeRepository, AccountTypeRepository>();
            services.AddTransient<ITblAccountRepository, TblAccountRepository>();

            services.AddTransient<ITblJournalTypeRepository, TblJournalTypeRepository>();
            services.AddTransient<ITblAccSystemRepository, TblAccSystemRepository>();
            services.AddTransient<ITblSubAccSystemRepository, TblSubAccSystemRepository>();

            services.AddTransient<ITblCashRepository, TblCashRepository>();
            services.AddTransient<ITblJournalHdrRepository, TblJournalHdrRepository>();
            services.AddTransient<ITblJournalDtlRepository, TblJournalDtlRepository>();
            services.AddTransient<ITblJournalDtlCostingCenterRepository, TblJournalDtlCostingCenterRepository>();
            services.AddTransient<IFinancialPeriodHdrRepository, FinancialPeriodHdrRepository>();
            services.AddTransient<IFinancialPeriodDtlRepository, FinancialPeriodDtlRepository>();

            #endregion
        }

        private static void RegisterServices(this IServiceCollection services)
        {
            services.AddTransient<IUserGroupsServices, UserGroupsServices>();
            services.AddTransient<IListOfValuesServices, ListOfValuesServices>();
            services.AddTransient<IUserStoresServices, UserStoresServices>();
            services.AddTransient<IUserBranchesServices, UserBranchesServices>();
            services.AddTransient<ISystemTranslationServices, SystemTranslationServices>();
            services.AddTransient<IPermissionHeadServices, PermissionHeadServices>();
            services.AddTransient<IModelPriceSettingServices, ModelPriceSettingServices>();
            services.AddTransient<ICountryServices, CountryServices>();
            services.AddTransient<ICityServices, CityServices>();
            services.AddTransient<ICompanyServices, CompanyServices>();
            services.AddTransient<IBranchesServices, BranchesServices>();
            services.AddTransient<ICustomerServices, CustomerServices>();
            services.AddTransient<ILocationServices, LocationServices>();
            services.AddTransient<IItemServices, ItemServiceses>();
            services.AddTransient<IItemTypeServices, ItemTypeServices>();
            services.AddTransient<IUnitsConversionServices, UnitsConversionServices>();
            services.AddTransient<IDepartmentServices, DepartmentServices>();
            services.AddScoped<IUsersService, UsersService>();
            services.AddTransient<IEmbroideryPriceSettingsService, EmbroideryPriceSettingsService>();
            services.AddTransient<IUsersService, UsersService>();
            services.AddTransient<IUserCashServices, UserCashServices>();
            services.AddTransient<IUserBankAccountServices, UserBankAccountServices>();
            services.AddTransient<IUserPrivilegeServices, UserPrivilegeServices>();
            services.AddTransient<IStateServices, StateServices>();
            services.AddTransient<IStoreServices, StoreServices>();
            services.AddTransient<ISupplierServices, SupplierServices>();
            services.AddTransient<ICompanySettingServices, CompanySettingServices>();
            services.AddTransient<IEmployeeServices, EmployeeServices>();
            services.AddTransient<IMeasurementUnitServices, MeasurementUnitServices>();
            services.AddTransient<IGroupServices, GroupServices>();
            services.AddTransient<ITransINServices, TransINServices>();
            services.AddTransient<IItemTypeServices, ItemTypeServices>();
            services.AddTransient<IUserItemGroupServices, UserItemGroupServices>();
            services.AddTransient<IUnitsConversionServices, UnitsConversionServices>();
            services.AddTransient<ISectionServices, SectionServices>();
            services.AddTransient<IWithdrawTypeServices, WithdrawTypeServices>();
            services.AddTransient<IInventoryItemAdjustmentServices, InventoryItemAdjustmentServices>();
            services.AddTransient<IInventoryCountServices, InventoryCountServices>();
            services.AddTransient<ISpProductManagementRepository, SpProductManagementRepository>();
            services.AddTransient<ISpSelectCustomMadeOrderRawQuantity, SpSelectCustomMadeOrderRawQuantity>();
            services.AddTransient<IManItemForProductionRepository, ManItemForProductionRepository>();
            services.AddTransient<IGroupOfferServices, GroupOfferServiceses>();
            services.AddTransient<IItemsOfferServices, ItemsOfferServiceses>();
            services.AddTransient<IOfferReasonServices, OfferReasonServices>();
            services.AddTransient<IOfferTypeServices, OfferTypeServices>();
            services.AddTransient<IModelServices, ModelServices>();
            services.AddTransient<IProductionOperationsTypeServices, ProductionOperationsTypeServices>();
            services.AddTransient<IProductionSettingServices, ProductionSettingServices>();
            services.AddTransient<IProductionWorkerCategoryServices, ProductionWorkerCategoryServices>();
            services.AddTransient<IProductionWorkerServices, ProductionWorkerServices>();
            services.AddTransient<IProductionLineServices, ProductionLineServices>();
            services.AddTransient<IProductionOperationWorkerServices, ProductionOperationWorkerServices>();
            services.AddTransient<IProductionOperationServices, ProductionOperationServices>();
            services.AddTransient<IManCostServices, ManCostServices>();
            services.AddTransient<IAuthService, AuthService>();
            services.AddTransient<ISalesOrderTypesServices, SalesOrderTypesServiceses>();
            services.AddTransient<ISedaryMeasurementsServices, SedaryMeasurementsServiceses>();
            services.AddTransient<ISizeManSearchDtlServices, SizeManSearchDtlServiceses>();
            services.AddTransient<ISizeManSearchServices, SizeManSearchServiceses>();
            services.AddTransient<IThobeSizesServices, ThobeSizesServiceses>();
            services.AddTransient<ISerwalMeasurementsServices, SerwalMeasurementsServices>();
            services.AddTransient<IGoodReceivedServices, GoodReceivedServices>();
            services.AddTransient<ITransferServices, TransferServices>();
            // services.AddTransient<IModelServices, ModelServices>();
            services.AddTransient<IGoodReceivedServices, GoodReceivedServices>();
            services.AddTransient<IGLSettingsServices, GLSettingsServices>();
            services.AddTransient<ICostServices, CostServices>();
            services.AddTransient<IInventoryReportServices, InventoryReportServices>();
            services.AddTransient<ISalesordersReadyServices, SalesOrdersReadyServices>();
            services.AddTransient<IProductionOrdersServices, ProductionOrdersServices>();
            services.AddTransient<IProductionSettingServices, ProductionSettingServices>();
            services.AddTransient<IPrintProductionOrderServices, PrintProductionOrderServices>();
            services.AddTransient<IThobeMeasurementServices, ThobeMeasurementServices>();
            services.AddTransient<ISalesOrderServices, SalesOrderServices>();
            services.AddTransient<IModelTypeServices, ModelTypeServices>();
            services.AddTransient<IModelTypeDetailServices, ModelTypeDetailServices>();
            services.AddTransient<IRecieveProductionOrderServices, ReceiveProductionOrderServices>();
            services.AddTransient<IManOrderReceiveServices, ManorderReceiveServices>();
            services.AddTransient<IPriceSearchServices, PriceSearchServices>();
            services.AddTransient<ISelectEmbrodiryServices, SelectEmbrodiryServices>();
            services.AddTransient<ISalesOrderInvoiceServices, SalesOrderInvoiceServices>();
            services.AddTransient<ISPSalesOrderServices, SPSalesOrdersServices>();
            services.AddTransient<IFabricSalesServices, FabricSalesServices>();
            services.AddTransient<IModelSalesServices, ModelSalesServices>();
            services.AddTransient<ISalesOrderDetailCostServices, SalesOrderDetailCostServices>();
            services.AddTransient<ISalesShiftServices, SalesShiftServices>();
            services.AddTransient<IManOrderTypeServices, ManOrderTypeServices>();
            services.AddTransient<ISalesManCommissionServices, SalesManCommissionServices>();
            services.AddTransient<ISalesManSummaryServices, SalesManSummaryServices>();

            services.AddTransient<IRequestChangeSizeServices, RequestChangeSizeServices>();
            services.AddTransient<ICustomerSummaryServices, CustomerSummaryServices>();
            services.AddTransient<IBranchFabricConsumptionServices, BranchFabricConsumptionServices>();


            services.AddTransient<IManOrderTypeServices, ManOrderTypeServices>();
            services.AddTransient<ISizeManUpdateServices, SizeManUpdateServices>();
            services.AddTransient<IGroupSummaryServices, GroupSummaryServices>();
            services.AddTransient<ISalesStatisticsServices, SalesStatisticsServices>();
            services.AddTransient<IModuleServices, ModuleServices>();
            services.AddTransient<ISalesOrderCustomerDeliveryServices, SalesOrderCustomerDeliveryServices>();
            services.AddTransient<IVendorServices, VendorServices>();
            services.AddTransient<IAccountGroupsServices, AccountGroupsService>();



            #region AccountingManagment
            services.AddTransient<ICostCenterServices, CostCenterServices>();
            services.AddTransient<IAccountingSettingService, AccountingSettingService>();
            services.AddTransient<IAccountGroupService, AccountGroupService>();
            services.AddTransient<IAccountingListOfValuesServices, AccountingListOfValuesServices>();
            services.AddTransient<ITblAccountServices, TblAccountServices>();

            services.AddTransient<ITblJournalTypeService, TblJournalTypeService>();
            services.AddTransient<ITblSubAccSystemService, TblSubAccSystemService>();

            services.AddTransient<ICurrencyServices, CurrencyServices>();
            services.AddTransient<ITblCashService, TblCashService>();
            services.AddTransient<ITblJournalService, TblJournalService>();
            services.AddTransient<ICashReceiptService, CashReceiptService>();
            services.AddTransient<ICashVoucherService, CashVoucherService>();
            services.AddTransient<IFinancialPeriodService, FinancialPeriodService>();

            #endregion
        }

        private static void RegisterHttpClient(this IServiceCollection services)
        {
            services.AddHttpClient();
        }

        private static void AddSwaggerConfig(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "AlnaseejErp",
                    Version = "v1",
                });
                options.OperationFilter<RequestHeaderParams>();
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                {
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Name = "Authorization",
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Specify the authorization token."
                });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] { }
                    }
                });
            });
        }
        private static void AddCors(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("allowOriginPolicy", builder =>
                {
                    builder
                        .AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });
        }
    }
}

using AutoMapper;

namespace AlnaseejErp.Core.MapperConfiguration
{
    public partial class MapperConfig : Profile
    {
        public MapperConfig()
        {
            TblGrouphdrProfile();
            BranchProfile();
            TblUserProfile();
            UserStoreProfile();
            TblPagesFieldsProfile();
            PermissionHeadProfile();
            GroupPermissionProfile();
            ModelPriceSettingProfile();
            CountryProfile();
            StateProfile();
            CtiyProfile();
            CompanyProfile();
            DepartmentProfile();
            UserBankAccountProfile();
            UserPrivilegeProfile();
            UserCashProfile();
            StateProfile();
            StoresProfile();
            SupplierProfile();
            CustomerProfile();
            LocationProfile();
            EmployeeProfile();
            CompanySettingProfile();
            MeasurementUnitProfile();
            ItemProfile();
            UnitConversionProfile();
            GroupProfile();
            UserItemGroupProfile();
            NominationTypeProfile();
            SocialStatusProfile();
            AccountProfile();
            CostingTypeProfile();
            StoreTypeProfile();
            TransInProfile();
            SectionProfile();
            NationalityProfile();
            WithdrawTypeProfile();
            InventoryCountProfile();
            OfferTypeProfile();
            GroupOfferProfile();
            SalesManagmentProfile();
            ProductManagmentProfile();
            TransferProfile();
            GLSettingsProfile();
            SubStoreProfile();
            SalesOrderProfile();
            TransOutHdrProfile();
            ProductionSettingProfile();
            ThobeMeasurementProretyProfile();
            FabricTypeProfile();
            ManItemForProductionProfile();
            ManItemPropertyProfile();
            ProductionOrderRawMaterialProfile();
            ManOrderTypeProfile();
            SizeManUpdateprofile();
            CloseProductionOrderProfile();
            CashTransProfile();
            ModuleProfile();
            MultiVendorModuleProfile();
            AccountGroupsProfile();
            ManOrederHdrReceiveProfile();


            #region AccountingManagment
            CostCenterProfile();
            AccountingSettingProfile();
            AccountGroupProfile();
            AccountingSettingProfile();
            TblAccountProfile();
            TblJournalTypProfile();
            TblAccsystemProfile();
            TblSubAccSystemProfile();
            CurrencyProfile();

            CashProfile();
            TblJournalProfile();
            FinancialPeriodProfile();
            #endregion

        }
    }
}
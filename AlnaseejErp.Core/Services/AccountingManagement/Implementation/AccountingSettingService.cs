using AlnaseejErp.Core.Services.AccountingManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement.Implementation
{
   public class AccountingSettingService: IAccountingSettingService
    {

        #region constractor
        private readonly IGLSettingsRepository _settingRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        public AccountingSettingService(
           IGLSettingsRepository settingRepository,
            IMapper mapper,
            IUnitOfWork uow

            )
        {
            _settingRepository = settingRepository;
            _mapper = mapper;
            _uow = uow;
        }


        #endregion

        public async Task<AccountingSettingDto> GetGLSettings(int Id)
        {
            var gLSettingsEntity = await _settingRepository.GetAsync(gls => gls.Id == Id);
            if (gLSettingsEntity == null)
                return null;
            return _mapper.Map<AccountingSettingDto>(gLSettingsEntity);
        }

        public async Task<bool> Update(AccountingSettingDto gLSettings)
        {
            var gLSettingsEntity = await _settingRepository.GetAsync(gls => gls.Id == gLSettings.Id);

            gLSettingsEntity.AccountsLevel = gLSettings.AccountsLevel;
            gLSettingsEntity.HasCostCenter = gLSettings.HasCostCenter;
            gLSettingsEntity.CostCentersLevel = gLSettings.CostCentersLevel;
            gLSettingsEntity.AdminGroup = gLSettings.AdminGroup;
            gLSettingsEntity.AccountingGroup = gLSettings.AccountingGroup;
            gLSettingsEntity.ProductionGroup = gLSettings.ProductionGroup;
            gLSettingsEntity.PurchasingGroup = gLSettings.PurchasingGroup;
            gLSettingsEntity.SalesGroup = gLSettings.SalesGroup;
            gLSettingsEntity.CashBoxAccountNo = gLSettings.CashBoxAccountNo;
            gLSettingsEntity.InventoryAccountNo = gLSettings.InventoryAccountNo;
            gLSettingsEntity.PurchasePrice = gLSettings.PurchasePrice;
            gLSettingsEntity.SellPrice = gLSettings.SellPrice;
            gLSettingsEntity.PricingPolicy = gLSettings.PricingPolicy;
            await _settingRepository.UpdateAsync(gLSettingsEntity);
            var result = await _uow.SaveChangeAsync();

            return result > 0;



        }

    }
}

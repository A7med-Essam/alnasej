using AlnaseejErp.Core.Services.AccountingManagement.ListOfValues.Abstraction;
using AlnaseejErp.Domain.Abstraction.AccountingManagement;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Shared.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.AccountingManagement.ListOfValues.Implementation
{
    public class AccountingListOfValuesServices : IAccountingListOfValuesServices
    {
        IAccountAnalysisTypeRepository _accountAnalysisTypeRepository;
        IAccountCloseTypeRepository _accountCloseTypeRepository;
        IAccountTypeRepository _accountTypeRepository;
        IAccountGroupRepository _accountGroupRepository;
        IGLSettingsRepository _iGLSettingsRepository;
        ICostCenterRepository _costCenterRepository;
        ITblJournalTypeRepository _tblJournalTypeRepository;
        ITblAccSystemRepository _tblAccSystemRepository;
        ITblSubAccSystemRepository _tblSubAccSystemRepository;
        ITblAccountRepository _tblAccountRepository;
        public AccountingListOfValuesServices(
            IAccountAnalysisTypeRepository accountAnalysisTypeRepository,
        IAccountCloseTypeRepository accountCloseTypeRepository,
        IAccountTypeRepository accountTypeRepository,
        IAccountGroupRepository accountGroupRepository,
        IGLSettingsRepository iGLSettingsRepository,
        ICostCenterRepository costCenterRepository,

         ITblJournalTypeRepository tblJournalTypeRepository,
        ITblAccSystemRepository tblAccSystemRepository,
        ITblSubAccSystemRepository tblSubAccSystemRepository,
        ITblAccountRepository tblAccountRepository


            )
        {
            _accountAnalysisTypeRepository = accountAnalysisTypeRepository;
            _accountCloseTypeRepository = accountCloseTypeRepository;
            _accountTypeRepository = accountTypeRepository;
            _accountGroupRepository = accountGroupRepository;
            _iGLSettingsRepository = iGLSettingsRepository;
            _costCenterRepository = costCenterRepository;
            _tblJournalTypeRepository = tblJournalTypeRepository;
            _tblAccSystemRepository = tblAccSystemRepository;
            _tblSubAccSystemRepository = tblSubAccSystemRepository;
            _tblAccountRepository = tblAccountRepository;
        }

        public async Task<List<CommonSimpleDTO>> GetAccount(Shared.Enum.Language lang)
        {
            var list = await _tblAccountRepository.GetAllAsync(a => a.HaveSub == false && a.Active == true);
            var result = list.Select(a => new CommonSimpleDTO { Id = a.Id, Name = lang == Shared.Enum.Language.Ar ? a.ArabicName : a.EnglishName }).ToList();

            return result;
        }

        public async Task<List<CommonSimpleDTO>> GetAccountAnalysisTypeOfValues(AlnaseejErp.Shared.Enum.Language lang)
        {
            var list = await _accountAnalysisTypeRepository.GetAllAsync();
            var result = list.Select(a => new CommonSimpleDTO { Id = a.Id, Name = lang == Shared.Enum.Language.Ar ? a.ArabicName : a.EnglishName }).ToList();

            return result;
        }

        public async Task<List<CommonSimpleDTO>> GetAccountCloseTypeOfValues(Shared.Enum.Language lang)
        {
            var list = await _accountCloseTypeRepository.GetAllAsync();
            var result = list.Select(a => new CommonSimpleDTO { Id = a.Id, Name = lang == Shared.Enum.Language.Ar ? a.ArabicName : a.EnglishName }).ToList();

            return result;
        }

        public async Task<List<CommonSimpleDTO>> GetAccountGroupOfValues(Shared.Enum.Language lang)
        {
            var list = await _accountGroupRepository.GetAllAsync();
            var result = list.Select(a => new CommonSimpleDTO { Id = a.Id, Name = lang == Shared.Enum.Language.Ar ? a.ArabicName : a.EnglishName }).ToList();

            return result;
        }

        public async Task<List<CommonSimpleDTO>> GetAccountTypeOfValues(Shared.Enum.Language lang)
        {
            var list = await _accountTypeRepository.GetAllAsync();
            var result = list.Select(a => new CommonSimpleDTO { Id = a.Id, Name = lang == Shared.Enum.Language.Ar ? a.ArabicName : a.EnglishName }).ToList();

            return result;
        }

        public async Task<List<CommonSimpleWithParentDTO>> GetAccSystem(Shared.Enum.Language lang)
        {
            var list = await _tblAccSystemRepository.GetAllAsync();
            var result = list.Select(a => new CommonSimpleWithParentDTO { Id = a.FId, Name = lang == Shared.Enum.Language.Ar ? a.FNameA : a.FName, ParentId = a.JournalTypeId }).ToList();

            return result;
        }

        public async Task<List<CommonSimpleDTO>> GetCostCenterOfValues(Shared.Enum.Language lang)
        {

            var costlevel = _iGLSettingsRepository.Get(a => a.Id == 1).CostCentersLevel;
            var list = await _costCenterRepository.GetAllAsync();
            var result = list.Where(a => a.CostLevel == costlevel).Select(a => new CommonSimpleDTO { Id = a.Id, Name = lang == Shared.Enum.Language.Ar ? a.ArabicName : a.EnglishName }).ToList();

            return result;
        }

        public async Task<List<CommonSimpleDTO>> GetJurnalType(Shared.Enum.Language lang)
        {

            var list = await _tblJournalTypeRepository.GetAllAsync();
            var result = list.Select(a => new CommonSimpleDTO { Id = a.FId, Name = lang == Shared.Enum.Language.Ar ? a.FNameA : a.FName }).ToList();

            return result;
        }
    }
}

using AlnaseejErp.Core.Services.AccountingManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.AccountingManagement;
using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;
using AlnaseejErp.Shared.Helpers.SharedMethods;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using WebApplication1.BL.Helper;

namespace AlnaseejErp.Core.Services.AccountingManagement.Implementation
{
    public class CashReceiptService : ICashReceiptService
    {
        #region constractor
        private readonly ICostCenterRepository _CostCenterRepository;
        private readonly ITblAccountRepository _tblAccountRepository;
        private readonly ITblJournalTypeRepository _tblJournalTypeRepository;
        private readonly ITblJournalHdrRepository _tblJournalHdrRepository;
        private readonly ITblJournalDtlRepository _tblJournalDtlRepository;
        private readonly ITblJournalDtlCostingCenterRepository _tblJournalDtlCostingCenterRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        public CashReceiptService(
            ICostCenterRepository CostCenterRepository,
            ITblJournalTypeRepository tblJournalTypeRepository,
            ITblJournalHdrRepository tblJournalHdrRepository,
            ITblAccountRepository tblAccountRepository,
           ITblJournalDtlRepository tblJournalDtlRepository,
           ITblJournalDtlCostingCenterRepository tblJournalDtlCostingCenterRepository,
            IMapper mapper,
            IUnitOfWork uow
            )
        {
            _CostCenterRepository = CostCenterRepository;
            _tblJournalTypeRepository = tblJournalTypeRepository;
            _tblAccountRepository = tblAccountRepository;
            _tblJournalHdrRepository = tblJournalHdrRepository;
            _tblJournalDtlRepository = tblJournalDtlRepository;
            _tblJournalDtlCostingCenterRepository = tblJournalDtlCostingCenterRepository;
            _mapper = mapper;
            _uow = uow;
        }
        #endregion

        public async Task<bool> InsertCashReceipt(TblJournalHdrDto journalHdrDto)
        {
            using (var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                try
                {
                    journalHdrDto.FTotalC = 0;
                    ValidateCreditAmount(journalHdrDto);//1
                    ValidateJournalAmount(journalHdrDto, journalHdrDto.TblJournalDtls); //5
                    await ValidateMasterAccountAsync(journalHdrDto.MasterAccountId); //2
                    await ValidateJournalTypeAsync(journalHdrDto);//3
                    await ValidateDtlsAccountNumberAsync(journalHdrDto.TblJournalDtls);//4

                    var journalHdrEntity = _mapper.Map<TblJournalHdr>(journalHdrDto);
                    var journalDtlEntities = _mapper.Map<List<TblJournalDtl>>(journalHdrDto.TblJournalDtls);
                    var maxId = _tblJournalHdrRepository.GetAll().Max(x => x.FId) + 1;
                    journalHdrEntity.FId = maxId;
                    foreach (var item in journalDtlEntities)
                    {
                        item.FJournalId = maxId;
                        item.FCrdtFrgn = 0;
                        item.FCrdtLoc = 0;
                    }
                    await ProcessCostCenterAsync(journalHdrDto.TblJournalDtls, maxId);
                    journalDtlEntities.Add(GenerateMasterDtls(maxId, journalHdrDto));
                    //await SaveDocsAsync(journalHdrDto.File, journalHdrEntity);
                    await _tblJournalHdrRepository.AddAsync(journalHdrEntity);
                    await _tblJournalDtlRepository.AddRangeAsync(journalDtlEntities);

                    var result = await _uow.SaveChangeAsync();

                    transactionScope.Complete();
                    return result > 0;
                }
                catch (BusinessException)
                {
                    throw;
                }
                catch (Exception)
                {
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_Saving);
                }
            }
        }

        private async Task ValidateMasterAccountAsync(int id)
        {
            if (await _tblAccountRepository.CountAsync(e => e.Id == id) == 0)
            {
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Invalid_Account);
            }
        }

        private async Task ValidateJournalTypeAsync(TblJournalHdrDto obj)
        {
            if (await _tblJournalTypeRepository.CountAsync(e => e.FId == obj.FJournalType) == 0)
            {
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Invalid_journalType);
            }
        }

        private void ValidateCreditAmount(TblJournalHdrDto obj)
        {
            if (obj.FTotalD <= 0)
            {
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Erorr_in_prices);
            }
        }

        private async Task ValidateDtlsAccountNumberAsync(IEnumerable<TblJournalDtlDto> JournalDtls)
        {

            foreach (var item in JournalDtls)
            {
                if (await _tblAccountRepository.CountAsync(e => e.Id == item.FAccountId) == 0)
                {
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Invalid_Account);
                }
            }
        }

        private void ValidateJournalAmount(TblJournalHdrDto journalHdr, IEnumerable<TblJournalDtlDto> journalDtls)
        {
            if (journalHdr.FTotalD != journalDtls.Sum(e => e.FDeptLoc))
            {
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Invalid_journalDtlAmount);
            }
        }

        private TblJournalDtl GenerateMasterDtls(int HeaderId, TblJournalHdrDto obj)
        {
            return new TblJournalDtl
            {
                CostCenterId = 0,
                FAccountId = obj.MasterAccountId,
                FId = 1,
                FCurrencyId = obj.TblJournalDtls[0].FCurrencyId,
                FDocId = "ســند قبـض نقــدية",
                FDocDate = DateTime.Now,
                FJournalId = HeaderId,
                FDeptFrgn = 0,
                FDeptLoc = 0,
                FCrdtFrgn = 0,
                FCrdtLoc = (decimal)obj.FTotalD,
            };
        }

        private async Task ProcessCostCenterAsync(IEnumerable<TblJournalDtlDto> journalDtls, int maxId)
        {

            if (journalDtls.Count() == 0)
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Invalid_Data);

            foreach (var e in journalDtls)
            {

                if (journalDtls.Count() > 1 && e.JournalDtlCostingCenters.Count() == 0)
                {
                    await ValidateExistCostCenterAsync(e.CostCenterId);
                }
                else if (journalDtls.Count() == 1 && e.JournalDtlCostingCenters.Count() == 0)
                {
                    await ValidateExistCostCenterAsync(e.CostCenterId);
                }
                else if (journalDtls.Count() == 1 && e.JournalDtlCostingCenters.Count() >= 1)
                {
                    e.CostCenterId = 0;
                    var CostingCenterEntities = _mapper.Map<List<TblJournalDtlCostingCenter>>(e.JournalDtlCostingCenters);
                    foreach (var costCenter in CostingCenterEntities)
                    {
                        costCenter.JournalHdrId = maxId;
                        costCenter.JournalDtlId = e.FId;
                    }
                    await _tblJournalDtlCostingCenterRepository.AddRangeAsync(CostingCenterEntities);
                }
                else
                {
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.CostCenter_missing);

                }
            }
        }

        private async Task ValidateExistCostCenterAsync(long id)
        {

            if (await _CostCenterRepository.CountAsync(e => e.Id == id) == 0)
            {
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.CostCenter_missing);
            }
        }

        private async Task SaveDocsAsync(IFormFile file, TblJournalHdr obj)
        {
            if (file != null)
            {
                var fileExtension = Path.GetExtension(file.FileName).ToLower();

                if (SharedMethods.ThumbnailType(fileExtension) == "Image" || SharedMethods.ThumbnailType(fileExtension) == "File")
                {
                    await UploadHelper.Upload(file);
                    obj.FNotes += file.FileName;
                }
            };

        }
    }
}

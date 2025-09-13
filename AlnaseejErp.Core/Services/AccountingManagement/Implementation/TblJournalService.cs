using AlnaseejErp.Core.Services.AccountingManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.AccountingManagement;
using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

namespace AlnaseejErp.Core.Services.AccountingManagement.Implementation
{
    public class TblJournalService : ITblJournalService
    {

        #region constractor
        private readonly ITblJournalHdrRepository _tblJournalHdrRepository;
        private readonly ITblJournalDtlRepository _tblJournalDtlRepository;
        private readonly ITblJournalDtlCostingCenterRepository _tblJournalDtlCostingCenterRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        public TblJournalService(
            ITblJournalHdrRepository tblJournalHdrRepository,
           ITblJournalDtlRepository tblJournalDtlRepository,
           ITblJournalDtlCostingCenterRepository tblJournalDtlCostingCenterRepository,
            IMapper mapper,
            IUnitOfWork uow
            )
        {
            _tblJournalHdrRepository = tblJournalHdrRepository;
            _tblJournalDtlRepository = tblJournalDtlRepository;
            _tblJournalDtlCostingCenterRepository = tblJournalDtlCostingCenterRepository;
            _mapper = mapper;
            _uow = uow;
        }
        #endregion

        public async Task<bool> InsertJournal(TblJournalHdrDto journalHdrDto)
        {
            using (var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                try
                {
                    var journalHdrEntity = _mapper.Map<TblJournalHdr>(journalHdrDto);
                    var journalDtlEntities = _mapper.Map<List<TblJournalDtl>>(journalHdrDto.TblJournalDtls);
                    var maxId = _tblJournalHdrRepository.GetAll().Max(x => x.FId) + 1;

                    ValidateJournalEntries(journalHdrDto.TblJournalDtls);

                    await ProcessJournalDetails(journalHdrDto.TblJournalDtls, maxId);

                    journalHdrEntity.FId = maxId;
                    foreach (var item in journalDtlEntities)
                    {
                        item.FJournalId = maxId;
                    }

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

        private void ValidateJournalEntries(IEnumerable<TblJournalDtlDto> journalDtls)
        {
            bool isDuplicatedAccount = journalDtls.GroupBy(g => g.FAccountId).Any(acc => acc.Count() > 1);
            if (isDuplicatedAccount)
            {
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Duplicate_journal_account);
            }

            if (journalDtls.Count() <= 1)
            {
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.JournalEntries_invalid_count);
            }
        }

        private async Task ProcessJournalDetails(IEnumerable<TblJournalDtlDto> journalDtls, int maxId)
        {
            decimal Credit = 0;
            decimal Debit = 0;
            bool isMissingCostCenter = false;

            foreach (var e in journalDtls)
            {
                Credit += e.FCrdtFrgn + e.FCrdtLoc;
                Debit += e.FDeptLoc + e.FDeptFrgn;

                if (e.JournalDtlCostingCenters.Count() > 1)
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
                else if (e.JournalDtlCostingCenters.Count() == 1)
                {
                    e.CostCenterId = e.JournalDtlCostingCenters[0].CostCenterId;
                }
                else if (e.CostCenterId == 0 && e.JournalDtlCostingCenters.Count() == 0)
                {
                    isMissingCostCenter = true;
                }
            }

            if (isMissingCostCenter)
            {
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.CostCenter_missing);
            }

            if (Credit != Debit)
            {
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Journal_invalid_debit_credit);
            }
        }


    }
}

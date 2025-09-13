using AlnaseejErp.Core.Services.InventoryManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.DTOs.InventoryManagement.GoodTransfer;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Shared.Helpers;
using AlnaseejErp.Shared.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using AlnaseejErp.Domain.DTOs.InventoryManagement.Transfer;
using AlnaseejErp.Domain.DTOs.InventoryManagement.WithdrawRawMaterial;
using AutoMapper.QueryableExtensions;

namespace AlnaseejErp.Core.Services.InventoryManagement.Implementation
{
    public class TransferServices : ITransferServices
    {
        private readonly ITransferHdrRepository _transferHdrRepository;
        private readonly ITransferDtlRepository _transferDtlRepository;
        private readonly IJournalHdrRepository _journalHdrRepository;
        private readonly ICurrencyRepository _currencyRepository;
        private readonly IAccountSystemRepository _accountSystemRepository;
        private readonly IAccountRepository _accountRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly ISubAccountSystemRepository _subAccountSystemRepository;
        private readonly ICostRepository _costRepository;
        private readonly IItemsStoresRepository _itemsStoresRepository;
        private readonly IBranchesRepository _branchRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public TransferServices(ITransferHdrRepository transferHdrRepository,
            ITransferDtlRepository transferDtlRepository, IJournalHdrRepository journalHdrRepository,
            ICurrencyRepository currencyRepository, IAccountSystemRepository accountSystemRepository,
            IStoreRepository storeRepository, ISubAccountSystemRepository subAccountSystemRepository,
            ISPInventoryManagementRepository sPInventoryManagementRepository, ICostServices costServices,
            IItemsStoresRepository itemsStoresRepository,
            IBranchesRepository branchRepository,
            IAccountRepository accountRepository,
            IMapper mapper, IUnitOfWork uow, ICostRepository costRepository)
        {
            _transferHdrRepository = transferHdrRepository;
            _transferDtlRepository = transferDtlRepository;
            _journalHdrRepository = journalHdrRepository;
            _currencyRepository = currencyRepository;
            _accountSystemRepository = accountSystemRepository;
            _storeRepository = storeRepository;
            _subAccountSystemRepository = subAccountSystemRepository;
            _costRepository = costRepository;
            _itemsStoresRepository = itemsStoresRepository;
            _branchRepository = branchRepository;
            _accountRepository = accountRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<PaginationObject<TransferHdrDto>> SearchGoodTransfers(
            SearchGoodTransferDto searchGoodTransferDto, int pageNum, int pageSize)
        {
            try
            {
                // TODO : we will add condition to get transfer hdrs in stores belongs to current user branch id.
                // AND fStoreOut IN(SELECT fID FROM tblStores WHERE fBranchID IN (" + currentUser.BranchID + "))
                var query = await _transferHdrRepository.GetAllAsync(transferHdr =>
                    transferHdr.FId > 0 && transferHdr.TypeId == 63);
                if (searchGoodTransferDto.TransferHdrID != null && searchGoodTransferDto.TransferHdrID != 0)
                {
                    query = query.Where(transferHdr => transferHdr.FId == searchGoodTransferDto.TransferHdrID);
                }

                if (searchGoodTransferDto.ToBranchID != null && searchGoodTransferDto.ToBranchID != 0)
                {
                    query = query.Where(transferHdr => transferHdr.ToBranch == searchGoodTransferDto.ToBranchID);
                }

                if (searchGoodTransferDto.Date != null)
                {
                    query = query.Where(transferHdr => transferHdr.FDate.Date == searchGoodTransferDto.Date.Value.Date);
                }

                if (!String.IsNullOrWhiteSpace(searchGoodTransferDto.Description))
                {
                    query = query.Where(transferHdr =>
                        EF.Functions.Like(transferHdr.FDesc, "%[" + searchGoodTransferDto.Description + "]%"));
                }

                query = query.Where(transferHdr =>
                    !EF.Functions.Like(transferHdr.FDesc, "%هذا الطلب من أمر بيع%") &&
                    !EF.Functions.Like(transferHdr.FDesc, "%فاتورة تصليح من أمر بيع%"));
             

                var CustomerList = query.OrderByDescending(a => a.FId).ProjectTo<TransferHdrDto>(_mapper.ConfigurationProvider);

                return Shared.Helpers.PaginationHelper.Create(CustomerList, pageNum, pageSize);

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<TransferHdrDto> CreateGoodTransfer(GoodTransferDto goodTransferDto)
        {
            try
            {
                var transferHdr = _mapper.Map<TblTransferHdr>(goodTransferDto);
                // TODO: we will change the pk to be identity column.
                int maxId = _transferHdrRepository.GetAll().Max(i => i.FId) + 1;
                transferHdr.FId = maxId;
                transferHdr.FStoreIn = 0;
                transferHdr.FSubStoreIn = 0;
                transferHdr.TypeId = 63;
                transferHdr.StatusId = 1;
                transferHdr.SalesOrderNo = 0;
                transferHdr.RequestNo = 0;

                // set default values in transfer dtl for good transfer.
                foreach (var dtl in transferHdr.TblTransferDtls)
                {
                    dtl.FRate = 1;
                    dtl.BatchNo = "0";
                    dtl.FExpDate = new DateTime(2500, 12, 31);
                }

                await _transferHdrRepository.AddAsync(transferHdr);
                var isAdded = await _uow.SaveChangeAsync();
                var result = isAdded > 0 ? _mapper.Map<TransferHdrDto>(transferHdr) : null;
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<TransferHdrDto> UpdateGoodTransfer(GoodTransferDto goodTransferDto)
        {
            try
            {
                var transferHdrEntity = await _transferHdrRepository.GetIncludesAsync(t => t.FId == goodTransferDto.FId, t => t.TblTransferDtls);
                if (transferHdrEntity == null)
                    throw new BusinessException(StatusCodes.Status404NotFound, ErrorMessages.Error_NotFound_Order);

                // 1- remove transfer dtls.
                _transferDtlRepository.DeleteRange(transferHdrEntity.TblTransferDtls);

                // 2- update transfer hdr data.
                transferHdrEntity.FromBranch = goodTransferDto.FromBranch;
                transferHdrEntity.ToBranch = goodTransferDto.ToBranch;
                transferHdrEntity.FStoreOut = goodTransferDto.FStoreOut;
                transferHdrEntity.FSubStoreOut = goodTransferDto.FSubStoreOut;
                transferHdrEntity.FDate = goodTransferDto.FDate;
                transferHdrEntity.FDesc = goodTransferDto.FDesc;
                transferHdrEntity.FUserId = goodTransferDto.FUserId;
                transferHdrEntity.TblTransferDtls = _mapper.Map<ICollection<TblTransferDtl>>(goodTransferDto.TransferDtls);

                // set default values in transfer dtl for good transfer.
                foreach (var dtl in transferHdrEntity.TblTransferDtls)
                {
                    dtl.FRate = 1;
                    dtl.BatchNo = "0";
                    dtl.FExpDate = new DateTime(2500, 12, 31);
                }

                await _transferHdrRepository.UpdateAsync(transferHdrEntity);
                TransferHdrDto transferHdrDto = await _uow.SaveChangeAsync() > 0 ? _mapper.Map<TransferHdrDto>(transferHdrEntity) : null;
                return transferHdrDto;
            }
            catch (Exception ex)
            {
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Failed);
            }
        }

        public async Task<bool> PostGoodTransfer(int fId, int userId, int branchId, int language)
        {
            try
            {
                // get transfer hdr entity and update post values.
                var transferHdrEntity = await _transferHdrRepository.GetAsync(t => t.FId == fId);
                if (transferHdrEntity == null)
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_NotFound_Order);
                else if(transferHdrEntity.FPosted)
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Erorr_posted_Befor);

                if (transferHdrEntity != null)
                {
                    transferHdrEntity.FPosted = true;
                    transferHdrEntity.PostedBy = userId; // current user id.
                    transferHdrEntity.TransDate = DateTime.Now;
                }

                // update costRateOut in transfer dtl, update item store.
                TblCost cost;
                var transferDtls = _transferDtlRepository.GetAll(dtl => dtl.FTransId == fId).ToList();
                foreach (TblTransferDtl transferDtlEntity in transferDtls)
                {
                    cost = await _costRepository.GetAsync(c => c.FItemId == transferDtlEntity.FItemId && c.FActive);
                    transferDtlEntity.CostRateOut = cost != null ? cost.FCostRate : 0;
                    await _transferDtlRepository.UpdateAsync(transferDtlEntity);

                    await this.UpdateItemStore(transferDtlEntity.FItemId, transferHdrEntity.FStoreOut, transferHdrEntity.FSubStoreOut, transferHdrEntity.FromBranch, transferDtlEntity.FeatureId, transferDtlEntity.FQuantity);
                }

                // notes depending on language.
                string notes = Convert.ToInt32(AlnaseejErp.Shared.Enum.Language.Ar) == language ?
                               "تحويل بضاعة إلى فرع رقم التحويل " + fId :
                               "Goods Transfer To Branch Document No : " + fId;

                // get the goods transfered value.
                float journalValue = transferDtls.Sum(d => d.FQuantity * d.CostRateOut);

                // get last id and serial no in tblJournalHdr.
                int journalHdrMaxID = _journalHdrRepository.GetAll().Max(i => i.FId) + 1;
                long serialMax = _journalHdrRepository.GetAll(j => j.TransactionTypeId == 8).Max(i => i.Serial) + 1;

                // insert into tblJournalHdr.
                TblAccSystem accSystem = await _accountSystemRepository.GetAsync(a => a.FId == 0);
                TblJournalHdr tblJournalHdrEntity = new TblJournalHdr()
                {
                    FId = journalHdrMaxID,
                    TransactionTypeId = 8,
                    Serial = serialMax,
                    FEntryId = fId.ToString(),
                    FEntryDate = DateTime.Now,
                    FJournalType = accSystem != null ? accSystem.JournalTypeId : 0,
                    FCompId = 1,
                    FBranchId = branchId, // current user branch id.
                    FAccSystem = 10,
                    FNotes = notes,
                    FSaverMan = userId, // current user id
                    Manual = false,
                    FTotalD = Convert.ToDecimal(journalValue),
                    FTotalC = Convert.ToDecimal(journalValue)
                };

                // update transferHdrEntity by journal id.
                transferHdrEntity.JournalId = journalHdrMaxID;
                await _transferHdrRepository.UpdateAsync(transferHdrEntity);

                // tblJournalDtl (Goods in the Road)
                var subAccSystem = await _subAccountSystemRepository.GetAsync(s => s.FId == 0 && s.FSubId == 12);
                var currency = await _currencyRepository.GetAsync(c => c.FCurStatus == true);
                List<TblJournalDtl> tblJournalDtls = new List<TblJournalDtl>();
                tblJournalDtls.Add(new TblJournalDtl()
                {
                    FId = 1,
                    FJournalId = journalHdrMaxID,
                    FAccountId = subAccSystem != null ? subAccSystem.FAccountNo : 0,
                    FSubAcc = "",
                    FDocId = notes,
                    FDocDate = DateTime.Now,
                    FDeptLoc = Convert.ToDecimal(journalValue),
                    FCrdtLoc = 0,
                    FDeptFrgn = 0,
                    FCrdtFrgn = 0,
                    FCurrencyId = currency.FCurCode,
                    Cc = 0,
                    Cc2 = 0,
                    FRate = 1,
                    Documented = true
                });

                // tblJournalDtl (Store)
                var store = await _storeRepository.GetAsync(s => s.FId == transferHdrEntity.FStoreOut);
                tblJournalDtls.Add(new TblJournalDtl()
                {
                    FId = 2,
                    FJournalId = journalHdrMaxID,
                    // (Select UserCode FROM tblStores  Where fid = " + rcbMainStore.SelectedValue + " )
                    FAccountId = store != null ? Convert.ToInt64(store.UserCode) : 0,
                    FSubAcc = "",
                    FDocId = notes,
                    FDocDate = DateTime.Now,
                    FDeptLoc = 0,
                    FCrdtLoc = Convert.ToDecimal(journalValue),
                    FDeptFrgn = 0,
                    FCrdtFrgn = 0,
                    FCurrencyId = currency.FCurCode,
                    Cc = 0,
                    Cc2 = 0,
                    FRate = 1,
                    Documented = true
                });

                tblJournalHdrEntity.TblJournalDtls = tblJournalDtls;
                await _journalHdrRepository.AddAsync(tblJournalHdrEntity);

                return await _uow.SaveChangeAsync() > 0;
            }
            catch (Exception ex)
            {
                if (ex is BusinessException businessException)
                    throw;
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_Posting_SalesOrder);
            }
        }

        public async Task<bool> Delete(int transferHrdID)
        {
            try
            {
                var transferHdrEntity = await _transferHdrRepository.GetAsync(t => t.FId == transferHrdID);
                if (transferHdrEntity == null) return false;

                _transferHdrRepository.Remove(transferHdrEntity);
                var isDeleted = await _uow.SaveChangeAsync();
                return isDeleted > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<TransferHdrDto> GetById(int transferHdrID)
        {
            try
            {
                var transferHdrEntity =
                    await _transferHdrRepository.GetIncludesAsync(t => t.FId == transferHdrID, t => t.TblTransferDtls);
                
                if (transferHdrEntity == null)
                    return null;
                else
                {
                    var transferHdrDto = _mapper.Map<TransferHdrDto>(transferHdrEntity);
                    return transferHdrDto;
                }           
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<PrintGoodTransferDto> PrintGoodTransfer(int transferHdrID, int language)
        {
            try
            {
                var transferHdrEntity =
                    _transferHdrRepository.GetAll(t => t.FId == transferHdrID && t.TypeId == 63)
                    .Include(t => t.TblTransferDtls).ThenInclude(t => t.FItem).FirstOrDefault();

                if (transferHdrEntity == null)
                    return null;

                var store = await _storeRepository.GetAsync(store => store.FId == transferHdrEntity.FStoreOut);
                var fromBranch = await _branchRepository.GetAsync(branch => branch.FId == transferHdrEntity.FromBranch);
                var toBranch = await _branchRepository.GetAsync(branch => branch.FId == transferHdrEntity.ToBranch);
                var transferHdrDto = _mapper.Map<PrintGoodTransferDto>(transferHdrEntity);
                if (transferHdrDto != null)
                {
                    transferHdrDto.FromBranchName = fromBranch != null ? language == (int)Shared.Enum.Language.Ar ? fromBranch.FNameA : fromBranch.FName : "";
                    transferHdrDto.ToBranchName = toBranch != null ? language == (int)Shared.Enum.Language.Ar ? toBranch.FNameA : toBranch.FName : "";
                    transferHdrDto.StoreOutName = store != null ? language == (int)Shared.Enum.Language.Ar ? store.FNameA : store.FName : "";
                }

                return transferHdrDto;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<PaginationObject<TransferHdrDto>> SearchWithdrawRawMaterials(
            SearchWithdrawRawMaterialsDto searchWithdrawRawMaterialsDto, int pageNum, int pageSize)
        {
            try
            {
                int skip = pageSize * pageNum - 1;
                var query = await _transferHdrRepository.GetAllAsync(transferHdr => transferHdr.TypeId == 704);
                if (searchWithdrawRawMaterialsDto.TransferHdrID != null &&
                    searchWithdrawRawMaterialsDto.TransferHdrID != 0)
                {
                    query = query.Where(transferHdr => transferHdr.FId == searchWithdrawRawMaterialsDto.TransferHdrID);
                }

                if (searchWithdrawRawMaterialsDto.FromBranchID != null &&
                    searchWithdrawRawMaterialsDto.FromBranchID != 0)
                {
                    query = query.Where(transferHdr =>
                        transferHdr.FromBranch == searchWithdrawRawMaterialsDto.FromBranchID);
                }

                if (searchWithdrawRawMaterialsDto.StoreOutID != null && searchWithdrawRawMaterialsDto.StoreOutID != 0)
                {
                    query = query.Where(
                        transferHdr => transferHdr.FStoreOut == searchWithdrawRawMaterialsDto.StoreOutID);
                }

                if (searchWithdrawRawMaterialsDto.PaymentAccountID != null &&
                    searchWithdrawRawMaterialsDto.PaymentAccountID != 0)
                {
                    query = query.Where(transferHdr =>
                        transferHdr.PaymentAccountId == searchWithdrawRawMaterialsDto.PaymentAccountID);
                }

                if (searchWithdrawRawMaterialsDto.WithdrawTypeID != null &&
                    searchWithdrawRawMaterialsDto.WithdrawTypeID != 0)
                {
                    query = query.Where(transferHdr =>
                        transferHdr.ReasonId == searchWithdrawRawMaterialsDto.WithdrawTypeID);
                }

                if (searchWithdrawRawMaterialsDto.Date != null)
                {
                    query = query.Where(transferHdr =>
                        transferHdr.FDate.Date == searchWithdrawRawMaterialsDto.Date.Value.Date);
                }

                if (!String.IsNullOrWhiteSpace(searchWithdrawRawMaterialsDto.Description))
                {
                    query = query.Where(transferHdr => EF.Functions.Like(transferHdr.FDesc,
                        "%[" + searchWithdrawRawMaterialsDto.Description + "]%"));
                }

                if (searchWithdrawRawMaterialsDto.IsPosted)
                {
                    query = query.Where(transferHdr => transferHdr.FPosted == searchWithdrawRawMaterialsDto.IsPosted);
                }

                if (searchWithdrawRawMaterialsDto.IsNotPosted)
                {
                    query = query.Where(transferHdr =>
                        transferHdr.FPosted == searchWithdrawRawMaterialsDto.IsNotPosted);
                }

                var transferHdrEntities = query.OrderByDescending(x => x.FId).ProjectTo<TransferHdrDto>(_mapper.ConfigurationProvider);

                return Shared.Helpers.PaginationHelper.Create(transferHdrEntities, pageNum, pageSize);
            }
            catch (Exception ex)
            {
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Failed);
            }
        }

        public async Task<TransferHdrDto> CreateWithdrawRawMaterial(WithdrawRawMaterialDto withdrawRawMaterialDto, int userId)
        {
            try
            {
                var transferHdr = _mapper.Map<TblTransferHdr>(withdrawRawMaterialDto);
                // we will change the pk to be identity column.
                int maxId = _transferHdrRepository.GetAll().Max(i => i.FId) + 1;
                transferHdr.FId = maxId;
                transferHdr.TypeId = 704;

                // set default values in transfer dtl for good transfer.
                TblCost cost;
                foreach (var dtl in transferHdr.TblTransferDtls)
                {
                    cost = await _costRepository.GetAsync(c => c.FItemId == dtl.FItemId && c.FActive);
                    dtl.CostRateOut = cost != null ? cost.FCostRate : 0;
                    dtl.FRate = 1;
                    dtl.BatchNo = "0";
                    dtl.FExpDate = new DateTime(2500, 12, 31);
                }

                await _transferHdrRepository.AddAsync(transferHdr);
                var isAdded = await _uow.SaveChangeAsync();
                var result = isAdded > 0 ? _mapper.Map<TransferHdrDto>(transferHdr) : null;
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<TransferHdrDto> UpdateWithdrawRawMaterial(WithdrawRawMaterialDto withdrawRawMaterialDto, int userId)
        {
            try
            {
                var transferHdrEntity = await _transferHdrRepository.GetAsync(t => t.FId == withdrawRawMaterialDto.FId);
                if (transferHdrEntity == null)
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_NotFound_Order);

                transferHdrEntity.FromBranch = withdrawRawMaterialDto.FromBranch;
                transferHdrEntity.FStoreOut = withdrawRawMaterialDto.FStoreOut;
                transferHdrEntity.FSubStoreOut = withdrawRawMaterialDto.FSubStoreOut;
                transferHdrEntity.PaymentAccountId = withdrawRawMaterialDto.PaymentAccountId;
                transferHdrEntity.ReasonId = withdrawRawMaterialDto.ReasonId;
                transferHdrEntity.FDate = DateTime.Now;
                transferHdrEntity.FDesc = withdrawRawMaterialDto.FDesc;
                transferHdrEntity.FUserId = userId;
                transferHdrEntity.TblTransferDtls =
                    _mapper.Map<ICollection<TblTransferDtl>>(withdrawRawMaterialDto.TransferDtls);

                // remove transfer dtls.
                var transferDtls =
                    await _transferDtlRepository.GetAllAsync(d => d.FTransId == withdrawRawMaterialDto.FId);
                _transferDtlRepository.DeleteRange(transferDtls);

                // set default values in transfer dtl for good transfer.
                TblCost cost;
                foreach (var dtl in transferHdrEntity.TblTransferDtls)
                {
                    cost = await _costRepository.GetAsync(c => c.FItemId == dtl.FItemId && c.FActive);
                    dtl.CostRateOut = cost != null ? cost.FCostRate : 0;
                    dtl.FRate = 1;
                    dtl.BatchNo = "0";
                    dtl.FExpDate = new DateTime(2500, 12, 31);
                }

                await _transferHdrRepository.UpdateAsync(transferHdrEntity);
                TransferHdrDto transferHdrDto = await _uow.SaveChangeAsync() > 0 ? _mapper.Map<TransferHdrDto>(transferHdrEntity) : null;
                return transferHdrDto;
            }
            catch (Exception ex)
            {
                if (ex is BusinessException businessException)
                    throw;
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_Posting_SalesOrder);
            }
        }

        public async Task<bool> PostWithdrawRawMaterial(int fId, int userId, int branchId)
        {
            try
            {
                // get transfer hdr entity and update post values.
                var transferHdrEntity = await _transferHdrRepository.GetAsync(t => t.FId == fId);
                if (transferHdrEntity == null)
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_NotFound_Order);
                else if (transferHdrEntity.FPosted)
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Erorr_posted_Befor);

                if (transferHdrEntity != null)
                {
                    transferHdrEntity.FPosted = true;
                    transferHdrEntity.PostedBy = userId;
                    transferHdrEntity.TransDate = DateTime.Now;
                }

                var transferDtls = _transferDtlRepository.GetAll(dtl => dtl.FTransId == fId).ToList();
                foreach (TblTransferDtl dtl in transferDtls)
                {
                    await this.UpdateItemStore(dtl.FItemId, transferHdrEntity.FStoreOut, transferHdrEntity.FSubStoreOut, transferHdrEntity.FromBranch, dtl.FeatureId, dtl.FQuantity);
                }

                // get the Withdraw goods value.
                float journalValue = transferDtls.Sum(d => d.FQuantity * d.CostRateOut);

                // get last id and serial no in tblJournalHdr.
                var journalHdrs = await _journalHdrRepository.GetAllAsync();
                int journalHdrMaxID = journalHdrs.Count() > 0 ? journalHdrs.Max(i => i.FId) + 1 : 1;
                journalHdrs = journalHdrs.Where(j => j.TransactionTypeId == 15);
                long serialMax = journalHdrs.Count() > 0 ? journalHdrs.Max(i => i.Serial) + 1 : 1;

                // insert into tblJournalHdr.
                TblAccSystem accSystem = await _accountSystemRepository.GetAsync(a => a.FId == 0);
                TblJournalHdr tblJournalHdrEntity = new TblJournalHdr()
                {
                    FId = journalHdrMaxID,
                    TransactionTypeId = 15,
                    Serial = serialMax,
                    FEntryId = fId.ToString(),
                    FEntryDate = DateTime.Now,
                    FJournalType = accSystem != null ? accSystem.JournalTypeId : 0,
                    FCompId = 1,
                    FBranchId = branchId, // currentUser.BranchID
                    FAccSystem = 10,
                    FNotes = "صرف مخزنى متنوع رقم : " + fId,
                    FSaverMan = userId, // current user id.
                    Manual = false,
                    FTotalD = Convert.ToDecimal(journalValue),
                    FTotalC = Convert.ToDecimal(journalValue)
                };

                // update transferHdrEntity by journal id.
                transferHdrEntity.JournalId = journalHdrMaxID;
                await _transferHdrRepository.UpdateAsync(transferHdrEntity);

                // tblJournalDtl (Goods in the Road)
                var currency = await _currencyRepository.GetAsync(c => c.FCurStatus == true);
                List<TblJournalDtl> tblJournalDtls = new List<TblJournalDtl>();
                tblJournalDtls.Add(new TblJournalDtl()
                {
                    FId = 1,
                    FJournalId = journalHdrMaxID,
                    FAccountId = transferHdrEntity.PaymentAccountId,
                    FSubAcc = "",
                    FDocId = "صرف مخزنى متنوع رقم : " + fId,
                    FDocDate = DateTime.Now,
                    FDeptLoc = Convert.ToDecimal(journalValue),
                    FCrdtLoc = 0,
                    FDeptFrgn = 0,
                    FCrdtFrgn = 0,
                    FCurrencyId = currency.FCurCode,
                    Cc = 0,
                    Cc2 = 0,
                    FRate = 1,
                    Documented = true
                });

                // tblJournalDtl (Store)
                var store = await _storeRepository.GetAsync(s => s.FId == transferHdrEntity.FStoreOut);
                tblJournalDtls.Add(new TblJournalDtl()
                {
                    FId = 2,
                    FJournalId = journalHdrMaxID,
                    FAccountId = store != null ? Convert.ToInt64(store.UserCode) : 0,
                    FSubAcc = "",
                    FDocId = "صرف مخزنى متنوع رقم : " + fId,
                    FDocDate = DateTime.Now,
                    FDeptLoc = 0,
                    FCrdtLoc = Convert.ToDecimal(journalValue),
                    FDeptFrgn = 0,
                    FCrdtFrgn = 0,
                    FCurrencyId = currency.FCurCode,
                    Cc = 0,
                    Cc2 = 0,
                    FRate = 1,
                    Documented = true
                });

                tblJournalHdrEntity.TblJournalDtls = tblJournalDtls;
                await _journalHdrRepository.AddAsync(tblJournalHdrEntity);

                return await _uow.SaveChangeAsync() > 0;
            }
            catch (Exception ex)
            {
                if (ex is BusinessException businessException)
                    throw;
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_Posting_SalesOrder);
            }
        }

        public async Task<PrintWithdrawRawMaterialDto> PrintWithdrawRawMaterial(int transferHdrID, int language)
        {
            try
            {
                var transferHdrEntity =
                    _transferHdrRepository.GetAll(t => t.FId == transferHdrID && t.TypeId == 704)
                    .Include(t => t.TblTransferDtls).ThenInclude(t => t.FItem).FirstOrDefault();

                if (transferHdrEntity == null)
                    return null;

                var store = await _storeRepository.GetAsync(store => store.FId == transferHdrEntity.FStoreOut);
                var branch = await _branchRepository.GetAsync(branch => branch.FId == transferHdrEntity.FromBranch);
                var account = await _accountRepository.GetAsync(account => account.Id == transferHdrEntity.PaymentAccountId);
                var transferHdrDto = _mapper.Map<PrintWithdrawRawMaterialDto>(transferHdrEntity);
                if (transferHdrDto != null)
                {
                    transferHdrDto.BranchName = branch != null ? language == (int)Shared.Enum.Language.Ar ? branch.FNameA : branch.FName : "";
                    transferHdrDto.StoreOutName = store != null ? language == (int)Shared.Enum.Language.Ar ? store.FNameA : store.FName : "";
                    transferHdrDto.AccountName = account != null ? language == (int)Shared.Enum.Language.Ar ? account.ArabicName : account.EnglishName : "";
                }

                return transferHdrDto;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task UpdateItemStore(long itemID, int storeID, int subStoreID, int fBranchCode, int featureID, float fQuantity)
        {
            try
            {
                var itemsCount = _itemsStoresRepository
                    .GetAll(itemStore => itemStore.FItemId == itemID &&
                                         itemStore.FBranchId == fBranchCode &&
                                         itemStore.FStoreId == storeID &&
                                         itemStore.FSubStoreId == subStoreID &&
                                         itemStore.FeatureId == featureID)
                    .GroupBy(itemStore => new { itemStore.FItemId, itemStore.FBranchId, itemStore.FStoreId, itemStore.FSubStoreId, itemStore.FeatureId }).Count();

                if (itemsCount == 0)
                {
                    // insert into TblItemStore.
                    TblItemsStore newItemsStore = new TblItemsStore()
                    {
                        FItemId = itemID,
                        FBranchId = fBranchCode,
                        FeatureId = featureID,
                        FStoreId = storeID,
                        FSubStoreId = subStoreID,
                        FQuantity = fQuantity
                    };
                    await _itemsStoresRepository.AddAsync(newItemsStore);
                }
                else
                {
                    // update tblItemStore.
                    var itemStoreEntity = await _itemsStoresRepository
                        .GetAsync(itemStore => itemStore.FItemId == itemID &&
                                               itemStore.FBranchId == fBranchCode &&
                                               itemStore.FStoreId == storeID &&
                                               itemStore.FSubStoreId == subStoreID &&
                                               itemStore.FeatureId == featureID);

                    itemStoreEntity.FQuantity += fQuantity;
                    await _itemsStoresRepository.UpdateAsync(itemStoreEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
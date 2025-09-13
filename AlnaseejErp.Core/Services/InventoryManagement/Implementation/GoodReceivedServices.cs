using AlnaseejErp.Core.Services.InventoryManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.DTOs.InventoryManagement;
using AlnaseejErp.Domain.DTOs.InventoryManagement.GoodReceived;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using LinqKit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.InventoryManagement
{
    public class GoodReceivedServices : IGoodReceivedServices
    {
        private readonly ITransferHdrRepository _transferHdrRepository;
        private readonly ITransferDtlRepository _transferDtlRepository;
        private readonly IJournalHdrRepository _journalHdrRepository;
        private readonly ICurrencyRepository _currencyRepository;
        private readonly IAccountSystemRepository _accountSystemRepository;
        private readonly ISPInventoryRepository _sPInventoryRepository;
        private readonly ILocationRepository _subStoreRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly IBranchesRepository _branchesRepository;
        private readonly IItemRepository _itemRepository;
        private readonly ICostRepository _costRepository;
        private readonly ISPInventoryManagementRepository _sPInventoryManagementRepository;
        private readonly ISubAccountSystemRepository _subAccountSystemRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public GoodReceivedServices(ITransferHdrRepository transferHdrRepository
            , ITransferDtlRepository transferDtlRepository
            , ISPInventoryRepository sPInventoryRepository
            , ILocationRepository subStoreRepository
            , IStoreRepository storeRepository
            , IBranchesRepository branchesRepository
            , IItemRepository itemRepository
            , ISubAccountSystemRepository subAccountSystemRepository
            , ICostRepository costRepository
            , IJournalHdrRepository journalHdrRepository
            , ICurrencyRepository currencyRepository
            , IAccountSystemRepository accountSystemRepository
            , ISPInventoryManagementRepository sPInventoryManagementRepository

            , IMapper mapper, IUnitOfWork uow)
        {
            _transferHdrRepository = transferHdrRepository;
            _transferDtlRepository = transferDtlRepository;
            _journalHdrRepository = journalHdrRepository;
            _currencyRepository = currencyRepository;
            _accountSystemRepository = accountSystemRepository;
            _sPInventoryRepository = sPInventoryRepository;
            _subStoreRepository = subStoreRepository;
            _branchesRepository = branchesRepository;
            _storeRepository = storeRepository;
            _itemRepository = itemRepository;
            _costRepository = costRepository;
            _sPInventoryManagementRepository = sPInventoryManagementRepository;
            _subAccountSystemRepository = subAccountSystemRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<PaginationObject<GoodRecieveHdrDto>> SearchTransferHdr(InventorySearchDto inventorySearchDto, int Type, int pageNum, int pageSize)
        {
            try
            {
                int top = (pageNum) * pageSize;
                int Skip = (pageNum - 1) * pageSize;
                IEnumerable<SP_TransferHdrDto> spResult = new List<SP_TransferHdrDto>();
                if (Type == 63 || Type == 64)
                {
                    spResult = await _sPInventoryRepository.SearchTransferHdr("SP_tblTransferHDR_SelectAll @fiD={0} ,@fDesc={1},@fDate={2} ,@TypeID={3},@TopX={4}", inventorySearchDto.FId, inventorySearchDto.FDesc, inventorySearchDto.FDate, Type, top);
                }
                else if (Type == 0)
                {
                    spResult = await _sPInventoryRepository.SearchTransferHdr("SP_tblTransferHDR_SelectAll @fiD={0} ,@fDesc={1},@fDate={2} ,@TopX={3}", inventorySearchDto.FId, inventorySearchDto.FDesc, inventorySearchDto.FDate, top);
                }
                else
                {
                    spResult = new List<SP_TransferHdrDto>();
                }
                var result = spResult.AsQueryable().OrderByDescending(x=>x.FId).ProjectTo<GoodRecieveHdrDto>(_mapper.ConfigurationProvider);

                return Shared.Helpers.PaginationHelper.Create(result, pageNum, pageSize);
            }
            catch (Exception Ex)
            {

                return null;
            }
        }

        public async Task<GoodRecieveHdrDto> GetTransferHdrById(int id, bool posted)
        {

            try
            {
                var query = from transferHdr in _transferHdrRepository.GetAll()
                                                          .Include(x => x.TblTransferDtls)
                                                                .ThenInclude(x => x.FItem)

                            join frombranch in _branchesRepository.GetAll()
                                                                .Include(x => x.TblStores)
                                                                    .ThenInclude(x=>x.TblSubStores)
                            on transferHdr.FromBranch equals frombranch.FId

                            join tobranch in _branchesRepository.GetAll()
                                                                  .Include(x => x.TblStores)
                                                                     .ThenInclude(x => x.TblSubStores)

                            on transferHdr.ToBranch equals tobranch.FId

                            where transferHdr.FId == id
                            select new GoodRecieveHdrDto()
                            {
                                FId = transferHdr.FId,
                                DocTransferId = transferHdr.DocTransferId,
                                FDate = transferHdr.FDate,
                                Posted = transferHdr.FPosted,
                                FDesc = transferHdr.FDesc,
                                FromBranchName = frombranch.FName,
                                FromStoreName = frombranch.TblStores.First(x=>x.FId==transferHdr.FStoreOut).FName,
                                FromSubStoreName = frombranch.TblStores.Select(s => s.TblSubStores.First(x=>x.FSubStoreCode==transferHdr.FSubStoreOut).FSubStoreName).Single(),
                                ToBranchName = tobranch.FName,
                                ToStoreName = tobranch.TblStores.First(x => x.FId == transferHdr.FSubStoreIn).FName,
                                ToSubStoreName = tobranch.TblStores.Select(s => s.TblSubStores.First(x => x.FSubStoreCode == transferHdr.FSubStoreIn).FSubStoreName).Single(),
                                TypeId=transferHdr.TypeId,
                                goodRecieveDtlDtos= _mapper.Map<List<GoodRecieveDtlDto>>(transferHdr.TblTransferDtls)

                            };


                var result = await query.SingleAsync();

                if (result.TypeId == 63)
                {
                    // 1  if it is stille not recieved 
                    result.Posted = false;

                    //2  swap id and doctransfer
                    (result.FId, result.DocTransferId) = (result.DocTransferId, result.FId);

                }
                if (result == null)
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_While_Getting_Data);
                return result;


            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                //Todo Log Error 
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_While_Getting_Data);
            }
        }

        public async Task<GoodRecieveHdrDto> AddTransferHdr(GoodRecieveHdrUpdateDto transferHdrDto,UserInfoDTO userInfoDTO)
        {

            try
            {
               // ViewIssueDocument swaped with 
                var transferHdrEtity = await _transferHdrRepository.GetIncludesAsync(t => t.FId == transferHdrDto.DocTransferId, include => include.TblTransferDtls);
                if (transferHdrEtity == null)
                    return null;
                var branchin = await _branchesRepository.GetIncludesAsync(b => b.FId == transferHdrEtity.ToBranch, inc => inc.TblStores);
                int storeinId = branchin == null ? 0 : branchin.TblStores.FirstOrDefault().FId;
                var storein = await _storeRepository.GetIncludesAsync(b => b.FId == storeinId, inc => inc.TblSubStores);

                int maxId = _transferHdrRepository.GetAll().Max(i => i.FId) + 1;
                var RecieveHdrEtity = new TblTransferHdr()
                {
                    FId = maxId,
                    FromBranch = transferHdrEtity.FromBranch,
                    FStoreOut = transferHdrEtity.FStoreOut,
                    FSubStoreOut = transferHdrEtity.FSubStoreOut,
                    ToBranch = transferHdrEtity.ToBranch,
                    FDesc = transferHdrEtity.FDesc,
                    FUserId = userInfoDTO.Userid,
                    FDate = transferHdrEtity.FDate,
                    FStoreIn = storeinId,
                    FSubStoreIn = storein == null ? 0 : storein.TblSubStores.First().FSubStoreCode,
                    TypeId = 64,
                    StatusId = 1,
                    SalesOrderNo = 0,
                    RequestNo = 0,
                    DocTransferId = transferHdrDto.DocTransferId
                };
                foreach (var dtl in transferHdrDto.goodRecieveDtlUpdateDtos)
                {
                    var TransferDtl = transferHdrEtity.TblTransferDtls.First(i => i.InvoiceOrder == dtl.InvoiceOrder);
                    RecieveHdrEtity.TblTransferDtls.Add(new TblTransferDtl
                    {
                        FTransId = maxId,
                        FItemId = TransferDtl.FItemId,
                        FQuantity = TransferDtl.FQuantity,
                        FUnitId = TransferDtl.FUnitId,
                        FRate = 1,
                        BatchNo = "0",
                        FExpDate = new DateTime(2500, 12, 31)
                    });

                };

                await _transferHdrRepository.AddAsync(RecieveHdrEtity);
                var result = await _uow.SaveChangeAsync();

                return result > 0 ? await GetTransferHdrById(RecieveHdrEtity.FId, posted: false) : null;
            }
            catch (Exception ex)
            {

                if (ex is BusinessException businessException)
                    throw;
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Failed);
            }
        }

        public async Task<bool> UpdateTransferHdr(GoodRecieveHdrUpdateDto transferHdrDto)
        {

            try
            {
                var transferHdr = await _transferHdrRepository.GetAsync(t => t.FId == transferHdrDto.FId);
                transferHdr.FDesc = transferHdrDto.FDesc;
                transferHdr.FDate = transferHdrDto.FDate;
                await _transferHdrRepository.UpdateAsync(transferHdr);
                var result = await _uow.SaveChangeAsync();
                return result > 0;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<bool> DeleteTransferHdr(int id)
        {
            var inventoryHdrEntity = await _transferHdrRepository.GetAsync(i => i.FId == id);
            if (inventoryHdrEntity == null)
                return false;
            _transferHdrRepository.Remove(inventoryHdrEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<bool> PostTransferHdr(GoodRecieveHdrUpdateDto GoodRecieveHdrDto)
        {
            try
            {
                // get TBLtransferhdr and TBLtransferhdr recieve  entity and update post values.
                var transferHdrEntity = await _transferHdrRepository.GetAsync(t => t.FId == GoodRecieveHdrDto.DocTransferId);
                var transferHdrEntityrecieve = await _transferHdrRepository.GetAsync(t => t.FId == GoodRecieveHdrDto.FId);
                transferHdrEntityrecieve.StatusId = 2;
                transferHdrEntityrecieve.DocReceiveId = GoodRecieveHdrDto.FId;
                if (transferHdrEntity == null || transferHdrEntityrecieve == null)
                    return false;
                transferHdrEntityrecieve.FPosted = true;
                transferHdrEntityrecieve.PostedBy = 1; //_curr user 
                transferHdrEntityrecieve.TransDate = DateTime.Now;
                int iemID = 0;
                float costRate = 0;
                float costRateout = 0;
                foreach (var dtl in GoodRecieveHdrDto.goodRecieveDtlUpdateDtos)
                {
                    var dtlentitiy = await _transferDtlRepository.GetAsync(t => t.InvoiceOrder == dtl.InvoiceOrder);
                    costRateout = _transferDtlRepository.GetAll(t => t.FItemId == dtlentitiy.FItemId && t.FTransId == GoodRecieveHdrDto.DocTransferId).Sum(t => t.CostRateOut);
                    costRate = _costRepository.GetAll(c => c.FActive == true && c.FItemId == GoodRecieveHdrDto.FId && c.StoreId == transferHdrEntityrecieve.FStoreIn).Sum(t => t.FCostRate);

                    var transfertdls = _transferDtlRepository.GetAll(t => t.FTransId == GoodRecieveHdrDto.FId && t.FItemId == dtlentitiy.FItemId);
                    //set costRatein  and costRateout
                    transfertdls.ToList().ForEach(item => { item.CostRateIn = costRate; item.CostRateOut = costRateout; });
                    await _transferDtlRepository.UpdateRangeAsync(transfertdls);
                    var recivetdls = _transferDtlRepository.GetAll(t => t.FTransId == GoodRecieveHdrDto.DocTransferId && t.FItemId == dtlentitiy.FItemId && t.FUnitId == dtlentitiy.FUnitId && t.FeatureId == dtlentitiy.FeatureId && t.BatchNo == "0");
                    recivetdls.ToList().ForEach(item => item.Previous += dtlentitiy.FQuantity);
                    await _transferDtlRepository.UpdateRangeAsync(recivetdls);

                    _sPInventoryManagementRepository.UpdateItemStore("UpdateItemStore {0},{1},{2},{3},{4},{5}", new object[] {
                        dtlentitiy.FItemId,
                        transferHdrEntityrecieve.FStoreIn,
                        transferHdrEntityrecieve.FSubStoreIn,
                        transferHdrEntityrecieve.ToBranch,
                        dtlentitiy.FeatureId,
                        dtlentitiy.FQuantity
                    });
                }
                var Notes = "Goods Receive No : " + GoodRecieveHdrDto.FId + " From Transfer No : " + GoodRecieveHdrDto.DocTransferId;
                //Get the goods received value
                var transferDtls = await _transferDtlRepository.GetAllAsync(d => d.FTransId == GoodRecieveHdrDto.FId);
                float journalValue = transferDtls.Sum(d => d.FQuantity * d.CostRateOut);
                // get last id and serial no in tblJournalHdr.
                int journalHdrMaxID = _journalHdrRepository.GetAll().Max(i => i.FId) + 1;
                long serialMax = _journalHdrRepository.GetAll(j => j.TransactionTypeId == 8).Max(i => i.Serial) + 1;

                // insert into tblJournalHdr.
                TblAccSystem accSystem = await _accountSystemRepository.GetAsync(a => a.FId == 0);
                TblJournalHdr tblJournalHdrEntity = new TblJournalHdr()
                {
                    FId = journalHdrMaxID,
                    TransactionTypeId = 9,
                    Serial = serialMax,
                    FEntryId = GoodRecieveHdrDto.FId.ToString(),
                    FEntryDate = DateTime.Now,
                    FJournalType = accSystem != null ? accSystem.JournalTypeId : 0,
                    FCompId = 1,
                    FBranchId = 0, // currentUser.BranchID
                    FAccSystem = 12,
                    FNotes = Notes,
                    FSaverMan = 1,// curr user ,
                    Manual = false,
                    FTotalD = Convert.ToDecimal(journalValue),
                    FTotalC = Convert.ToDecimal(journalValue)
                };
                // update transferHdrEntity by journal id.
                transferHdrEntityrecieve.JournalId = journalHdrMaxID;
                await _transferHdrRepository.UpdateAsync(transferHdrEntityrecieve);

                // tblJournalDtl (Store)
                var currency = await _currencyRepository.GetAsync(c => c.FCurStatus == true);
                List<TblJournalDtl> tblJournalDtls = new List<TblJournalDtl>();
                var store = await _storeRepository.GetAsync(s => s.FId == transferHdrEntityrecieve.FStoreIn);
                tblJournalDtls.Add(new TblJournalDtl()
                {
                    FId = 1,
                    FJournalId = journalHdrMaxID,
                    FAccountId = store != null ? Convert.ToInt64(store.UserCode) : 0, // (Select UserCode FROM tblStores  Where fid = " + rcbMainStore.SelectedValue + " )
                    FSubAcc = "",
                    FDocId = Notes,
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

                // tblJournalDtl (Goods in the Road)
                var subAccSystem = await _subAccountSystemRepository.GetAsync(s => s.FId == 0 && s.FSubId == 12);
                tblJournalDtls.Add(new TblJournalDtl()
                {
                    FId = 2,
                    FJournalId = journalHdrMaxID,
                    FAccountId = subAccSystem != null ? subAccSystem.FAccountNo : 0,
                    FSubAcc = "",
                    FDocId = Notes,
                    FDocDate = DateTime.Now,
                    FDeptLoc = 0,//0
                    FCrdtLoc = Convert.ToDecimal(journalValue),//journal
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

                int result = await _uow.SaveChangeAsync();
                return result > 0;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public List<SearchTransferOrderDto> SearchTransferOrders(SearchTransferOrderParamsDto searchTransferOrderDto, int branchId)
        {
            try
            {
                List<int> goodReceivedOrders = _transferHdrRepository.GetAll(x => x.TypeId == 64 && !x.FDesc.Contains("هذا الطلب من أمر بيع") && !x.FDesc.Contains("فاتورة تصليح من أمر بيع")).Select(x => x.DocTransferId).ToList();

                var predicate = PredicateBuilder.New<TblTransferHdr>();
                predicate = predicate.And(t => t.FId > 0 && t.FPosted == true && t.TypeId == 63 && t.StatusId != 3 && t.StatusId != 4 && t.ToBranch == branchId);
                predicate = predicate.And(t => !t.FDesc.Contains("هذا الطلب من أمر بيع") && !t.FDesc.Contains("فاتورة تصليح من أمر بيع"));
                predicate = predicate.And(t => !goodReceivedOrders.Contains(t.FId));

                if (searchTransferOrderDto.TransferHdrId.HasValue && searchTransferOrderDto.TransferHdrId != 0)
                    predicate = predicate.And(t => t.FId == searchTransferOrderDto.TransferHdrId);

                if (searchTransferOrderDto.FromBranch.HasValue && searchTransferOrderDto.FromBranch != 0)
                    predicate = predicate.And(t => t.FromBranch == searchTransferOrderDto.FromBranch);

                if (!String.IsNullOrWhiteSpace(searchTransferOrderDto.Description))
                    predicate = predicate.And(t => t.FDesc.Contains(searchTransferOrderDto.Description));

                if (searchTransferOrderDto.Date.HasValue)
                    predicate = predicate.And(t => t.FDate.Date == searchTransferOrderDto.Date.Value.Date);

                var result = _transferHdrRepository.GetAll(predicate).OrderBy(t => t.FId).ProjectTo<SearchTransferOrderDto>(_mapper.ConfigurationProvider).ToList();
                return result;
            }
            catch (Exception ex)
            {
                if (ex is BusinessException businessException)
                    throw;
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Failed);
            }
        }
    }
}

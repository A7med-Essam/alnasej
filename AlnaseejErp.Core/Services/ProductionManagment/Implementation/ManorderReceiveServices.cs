using AlnaseejErp.Core.Services.ProductionManagment.Abstraction;
using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using System;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders;
using System.Data.Entity;
using System.Collections.Generic;
using System.Linq;
using AlnaseejErp.Domain.Entities;
using AutoMapper.QueryableExtensions;
using AlnaseejErp.Shared.Helpers;
using Microsoft.AspNetCore.Http;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Shared;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.DTOs.SP.ProductionManagement;
using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Core.Services.InventoryManagement.Abstraction;

namespace AlnaseejErp.Core.Services.ProductionManagment.Implementation
{
    public class ManorderReceiveServices : IManOrderReceiveServices
    {
        private readonly IManOrderHdrRecieveRepository _manOrderHdrRecieveRepository;
        private readonly ISPProductionManagementRepository _sPProductionManagementRepository;
        private readonly ITransOutHdrRepository _transOutHdrRepository;
        private readonly ITransOutDtlRepository _transOutDtlRepository;
        private readonly IUserRepository _userRepository;
        private readonly IBranchesRepository _branchesRepository;
        private readonly IProductionSettingRepository _productionSettingRepository;
        private readonly ISPMainSystemRepository _sPMainSystemRepository;
        private readonly ITransferHdrRepository _transferHdrRepository;
        private readonly ITransferDtlRepository _transferDtlRepository;
        private readonly ITransOutBomRepository _transOutBomRepository;
        private readonly ITransferServices _transferServices;
        private readonly IJournalHdrRepository _journalHdrRepository;
        private readonly IAccountSystemRepository _accountSystemRepository;
        private readonly ISubAccountSystemRepository _subAccountSystemRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly ICurrencyRepository _currencyRepository;
        private readonly ISmsOutRepository _smsOutRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;

        public ManorderReceiveServices(IManOrderHdrRecieveRepository manOrderHdrRecieveRepository,
            ISPProductionManagementRepository sPProductionManagementRepository,
            ITransOutHdrRepository transOutHdrRepository,
            ITransOutDtlRepository transOutDtlRepository,
            IBranchesRepository branchesRepository,
            IUserRepository userRepository,
            IProductionSettingRepository productionSettingRepository,
            ISPMainSystemRepository sPMainSystemRepository,
            ITransferHdrRepository transferHdrRepository,
            ITransferDtlRepository transferDtlRepository,
            ITransOutBomRepository transOutBomRepository,
            ITransferServices transferServices,
            IJournalHdrRepository journalHdrRepository,
            IAccountSystemRepository accountSystemRepository,
            ISubAccountSystemRepository subAccountSystemRepository,
            IStoreRepository storeRepository,
            ICurrencyRepository currencyRepository,
            ISmsOutRepository smsOutRepository,
            IMapper mapper, IUnitOfWork uow)
        {
            _transOutHdrRepository = transOutHdrRepository;
            _transOutDtlRepository = transOutDtlRepository;
            _userRepository = userRepository;
            _branchesRepository = branchesRepository;
            _manOrderHdrRecieveRepository = manOrderHdrRecieveRepository;
            _sPProductionManagementRepository = sPProductionManagementRepository;
            _sPMainSystemRepository = sPMainSystemRepository;
            _transferHdrRepository = transferHdrRepository;
            _transferDtlRepository = transferDtlRepository;
            _transOutBomRepository = transOutBomRepository;
            _transferServices = transferServices;
            _journalHdrRepository = journalHdrRepository;
            _accountSystemRepository = accountSystemRepository;
            _subAccountSystemRepository = subAccountSystemRepository;
            _storeRepository = storeRepository;
            _currencyRepository = currencyRepository;
            _smsOutRepository = smsOutRepository;
            _productionSettingRepository = productionSettingRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<bool> AddReceiveOrderDelivery(ManorderHdrReceiveDto ManorderHdrReceiveDto, string DeliveryName, bool Checked, int HdrId)
        {
            try
            {
                if (true)
                {
                    if (IsExist(ManorderHdrReceiveDto.HdrId)) return false;
                    var RecieveEntity = _mapper.Map<ManOrderHdrReceive>(ManorderHdrReceiveDto);

                    RecieveEntity.ReceiveDate = DateTime.Now;
                    await _manOrderHdrRecieveRepository.AddAsync(RecieveEntity);
                    return await _uow.SaveChangeAsync() > 0;
                }
                else
                    return false;

            }
            catch (Exception ex)
            {
                return false;
            }
            bool IsExist(int hdrID)
            {
                return _manOrderHdrRecieveRepository.Get(x => x.HdrId == hdrID) != null;
            }
        }

        public async Task<PaginationObject<ManorderHdrReceiveDto>> GetAllmanOrderHdrReceive(int pageNum, int pageSize)
        {
            try
            {
                var res = (await _manOrderHdrRecieveRepository.GetAllAsync())
                  .OrderByDescending(a => a.HdrId)
                  .Select(x => new ManOrderHdrReceive()
                  {
                      Id = x.Id,
                      ReceiveDate = x.ReceiveDate,
                      ReceivedBy = x.ReceivedBy
                  })
                  .Distinct()
                    .ProjectTo<ManorderHdrReceiveDto>(_mapper.ConfigurationProvider);
                return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }


        }

        public async Task<ManorderHdrReceiveDto> getManOrderRecieveByHdrId(int DeliveryID)
        {
            try
            {
                var Recieveentity = from manOrderHdrRecieve in _manOrderHdrRecieveRepository.GetAll().AsNoTracking()
                                    join transoutHdr in _transOutHdrRepository.GetAll().Include(x => x.FCust).AsNoTracking()
                                    on manOrderHdrRecieve.HdrId equals transoutHdr.FId

                                    join transOutDtl in _transOutDtlRepository.GetAll().DefaultIfEmpty().AsNoTracking()
                                    on transoutHdr.FId equals transOutDtl.FTransId

                                    join user in _userRepository.GetAll().AsNoTracking()
                                    on transoutHdr.FUserId equals user.Userid

                                    join branch in _branchesRepository.GetAll().AsNoTracking()
                                    on transoutHdr.FBranchId equals branch.FId

                                    where manOrderHdrRecieve.Id == DeliveryID
                                    select new ManorderHdrReceiveDto
                                    {
                                        Id = manOrderHdrRecieve.Id,
                                        HdrId = (int)transoutHdr.FId,
                                        UserName = user.FullName,
                                        ReceiveDate = manOrderHdrRecieve.ReceiveDate.ToShortDateString(),
                                        ReceivedBy = manOrderHdrRecieve.ReceivedBy,
                                        Received = manOrderHdrRecieve.Received,

                                        SalesOrderHdr = new SalseOrderHdrForManorderHdrReceiveDto()
                                        {

                                            BranchName = GlobalParam.IsArabic ? branch.FNameA : branch.FName,
                                            CustomerName = GlobalParam.IsArabic ? transoutHdr.FCust.FNameA : transoutHdr.FCust.FName,
                                            HdrId = transoutHdr.FId,
                                            Quantity = transOutDtl.FQuantity,
                                            ReceiveDate = manOrderHdrRecieve.ReceiveDate.ToShortDateString(),
                                            SalesOrderDate = transoutHdr.FDate.ToShortDateString()

                                        }
                                    };

                if (Recieveentity == null)
                    return null;

                return Recieveentity.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        public async Task<PrintManOrderReceiveDto> GetManOrderRecieveByDeliveryId(int deliverID, int currentUserId)
        {
            try
            {
                var manOrderHdrReceiveDto = new PrintManOrderReceiveDto();
                TblTransOutHdr transOutHdr = null;
                IEnumerable<TblTransOutDtl> transOutDtls = null;
                TblBranch branch = null;

                var manOrderHdrReceiveList = _manOrderHdrRecieveRepository.GetAll(m => m.Id == deliverID).ToList();
                if (manOrderHdrReceiveList == null || manOrderHdrReceiveList.Count() == 0)
                    return null;

                manOrderHdrReceiveDto.Id = deliverID;
                manOrderHdrReceiveDto.UserName = _userRepository.Get(u => u.Userid == currentUserId).FullName;
                manOrderHdrReceiveDto.ReceiveDate = manOrderHdrReceiveList[0].ReceiveDate.ToString("MM/dd/yyyy");
                manOrderHdrReceiveDto.ReceivedBy = manOrderHdrReceiveList[0].ReceivedBy;
                foreach (var manOrderHdrReceive in manOrderHdrReceiveList)
                {
                    transOutHdr = _transOutHdrRepository.GetIncludes(t => t.FId == manOrderHdrReceive.HdrId, t => t.FCust);
                    transOutDtls = await _transOutDtlRepository.GetAllAsync(x => x.FTransId == transOutHdr.FId);
                    branch = _branchesRepository.Get(b => b.FId == transOutHdr.FBranchId);
                    manOrderHdrReceiveDto.SalesOrders.Add(new SalseOrderHdrForManorderHdrReceiveDto()
                    {
                        HdrId = transOutHdr.FId,
                        BranchName = branch != null ? GlobalParam.IsArabic ? branch.FNameA : branch.FName : "",
                        CustomerName = GlobalParam.IsArabic ? transOutHdr.FCust.FNameA : transOutHdr.FCust.FName,
                        Quantity = transOutDtls.Count() > 0 ? transOutDtls.Sum(dtl => dtl.FQuantity) : 0,
                        ReceiveDate = manOrderHdrReceiveList[0].ReceiveDate.ToString("MM/dd/yyyy"),
                        SalesOrderDate = transOutHdr.FDate.ToString("MM/dd/yyyy"),
                    });
                }

                return manOrderHdrReceiveDto;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> UpdateReceiveOrder(ManorderHdrUpdateReceiveDto manorderHdrUpdateReceiveDto)
        {
            try
            {
                var ReceiveOrderEntity = await _manOrderHdrRecieveRepository.GetAsync(r => r.Id == manorderHdrUpdateReceiveDto.HdrId);
                if (ReceiveOrderEntity != null)
                {
                    ReceiveOrderEntity.Received = true;
                    ReceiveOrderEntity.ReceivedBy = manorderHdrUpdateReceiveDto.ReceivedBy;
                    ReceiveOrderEntity.ReceiveDate = DateTime.Now;
                    await _manOrderHdrRecieveRepository.UpdateAsync(ReceiveOrderEntity);

                    return await _uow.SaveChangeAsync() > 0;
                }
                else
                    throw new BusinessException(StatusCodes.Status200OK, ErrorMessages.Error_Saving);
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        public async Task<List<SP_ManOrderRecieveDto>> GetManOrdersRecieve(int branchID)
        {
            try
            {
                var productionSetting = await _productionSettingRepository.GetAsync(x => x.OperationId == 5);
                if (productionSetting != null)
                {
                    var manOrderRecieveDtos = _sPProductionManagementRepository.GetManOrderRecieves(branchID, productionSetting.StoreFinish.Value);
                    return manOrderRecieveDtos;
                }
                else
                    return null;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> ReceiveOrderWithDeliverName(ManorderHdrUpdateReceiveDto manorderHdrUpdateReceiveDto)
        {
            try
            {
                var recieveEntity = _mapper.Map<ManOrderHdrReceive>(manorderHdrUpdateReceiveDto);
                recieveEntity.ReceiveDate = DateTime.Now;
                recieveEntity.Received = true;
                await _manOrderHdrRecieveRepository.AddAsync(recieveEntity);

                //TODO : Add the journal details 
                return await _uow.SaveChangeAsync() > 0;
            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                // TODO : Log Error 
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_Updating);
            }
        }

        public async Task<bool> ReceiveOrder(int userID, int branchID, int customerID, int manOrderTypeID, int salesOrderID, int receivedID)
        {
            try
            {
                var Currentbss = await _sPMainSystemRepository.GetBranchStoreSettingByBranchID(branchID);
                if (customerID > 0)
                {
                    string FDesc = "هذا الطلب من أمر تصليح " + salesOrderID;
                    if (manOrderTypeID != 4)
                    {
                        FDesc = "هذا الطلب من أمر بيع " + salesOrderID;
                    }

                    var productionSetting = await _productionSettingRepository.GetAsync(p => p.OperationId == 1);

                    var maxTransferHdrId = _transferHdrRepository.GetAll().Select(t => t.FId).AsEnumerable().DefaultIfEmpty(0).Max() + 1;
                    var transferHdrEntity = new TblTransferHdr()
                    {
                        FId = maxTransferHdrId,
                        FStoreIn = Currentbss.CustomStoreID,
                        FSubStoreIn = Currentbss.CustomSubStoreID,
                        FDesc = FDesc,
                        ToBranch = branchID,
                        TypeId = 64,
                        StatusId = 3, // 1
                        DocReceiveId = receivedID,
                        SalesOrderNo = salesOrderID,
                        FDate = DateTime.Now.Date,
                        FPosted = true
                    };

                    var tblTransferDtl = _transferDtlRepository.GetAll(t => t.FTransId == receivedID)
                        .GroupBy(t => new { t.FItemId, t.FUnitId, t.FeatureId })
                        .Select(dtl => new TblTransferDtl()
                        {
                            FItemId = dtl.Key.FItemId,
                            FUnitId = dtl.Key.FUnitId,
                            FeatureId = dtl.Key.FeatureId,
                            FQuantity = dtl.Sum(c => c.FQuantity)
                        }).FirstOrDefault();

                    var tblTransferDtlEntity = new TblTransferDtl()
                    {
                        FTransId = maxTransferHdrId,
                        FItemId = tblTransferDtl != null ? tblTransferDtl.FItemId : 0,
                        FUnitId = tblTransferDtl != null ? tblTransferDtl.FUnitId : 0,
                        FeatureId = tblTransferDtl != null ? tblTransferDtl.FeatureId : 0,
                        FQuantity = tblTransferDtl != null ? tblTransferDtl.FQuantity : 0,
                        Previous = tblTransferDtl != null ? tblTransferDtl.FQuantity : 0
                    };
                    transferHdrEntity.TblTransferDtls.Add(tblTransferDtlEntity);
                    await _transferHdrRepository.AddAsync(transferHdrEntity);

                    var updateTblTransferHdrEntity = await _transferHdrRepository.GetAsync(t => t.FId == receivedID);
                    if (updateTblTransferHdrEntity != null)
                    {
                        updateTblTransferHdrEntity.StatusId = 3;
                        await _transferHdrRepository.UpdateAsync(updateTblTransferHdrEntity);
                    }

                    var updateTblTransOutHdr = await _transOutHdrRepository.GetIncludesAsync(t => t.FId == salesOrderID, include => include.TblTransOutDtls, include => include.FCust);
                    if (updateTblTransOutHdr != null)
                    {
                        updateTblTransOutHdr.ManStatusId = 3;
                        if (manOrderTypeID == 4)
                            updateTblTransOutHdr.Repairstatus = 9;
                        await _transOutHdrRepository.UpdateAsync(updateTblTransOutHdr);
                    }

                    // لو ده امر بيع وليس تصليح
                    if (manOrderTypeID != 4)
                    {
                        // var tblTransOutDtls = await _transOutDtlRepository.GetAllAsync(dtl => dtl.FId == salesOrderID);
                        foreach (var tblTransOutDtl in updateTblTransOutHdr.TblTransOutDtls)
                        {
                            await _transferServices.UpdateItemStore(
                                tblTransOutDtl.FItemId,
                                productionSetting.StoreFinish.Value,
                                productionSetting.SubStoreFinish.Value,
                                productionSetting.BranchId.Value,
                                tblTransferDtl.FeatureId,
                                -tblTransferDtl.FQuantity); // negative quantity
                        }

                        int language = 1;
                        string notes = "";
                        if ((int)Shared.Enum.Language.Ar == language)
                        {
                            notes = "Goods Receive From Factory Document No : " + maxTransferHdrId + " For Salesorder : " + salesOrderID;
                        }
                        else
                        {
                            notes = "استلام بـضـاعـة من المصنع رقم التحويل : " + maxTransferHdrId + " لامر بيع رقم : " + salesOrderID;
                        }

                        var bomSerials = _transOutDtlRepository.GetAll(dtl => dtl.FTransId == salesOrderID).Select(x => x.BomSerial).ToList();
                        var journalValue = _transOutBomRepository.GetAll(x => bomSerials.Contains(x.BomSerial.Value)).Sum(x => (decimal)x.FQuantity * (decimal)x.CostValue);

                        int journalHdrMaxID = _journalHdrRepository.GetAll().Select(t => t.FId).AsEnumerable().DefaultIfEmpty(0).Max() + 1;
                        long serialMax = _journalHdrRepository.GetAll(x => x.TransactionTypeId == 9).Select(t => t.Serial).Max() + 1;

                        var tblJournalHdrEntity = new TblJournalHdr()
                        {
                            FId = journalHdrMaxID,
                            TransactionTypeId = 9,
                            Serial = serialMax,
                            FEntryId = maxTransferHdrId.ToString(),
                            FEntryDate = DateTime.Now.Date,
                            FJournalType = _accountSystemRepository.Get(x => x.FId == 0).JournalTypeId, // Select JournalTypeID FROM tblAccSystem  Where fid = 0
                            FCompId = 1,
                            FBranchId = branchID,
                            FAccSystem = 12,
                            FNotes = notes,
                            FSaverMan = userID,
                            Manual = false
                        };

                        // Update tblTransferHDR SET JournalID = @JournalHdrMaxID WHERE fID = @maxhdr
                        var updateTransferHdrWithJournalId = await _transferHdrRepository.GetAsync(x => x.FId == maxTransferHdrId);
                        if (updateTransferHdrWithJournalId != null)
                        {
                            updateTransferHdrWithJournalId.JournalId = journalHdrMaxID;
                            await _transferHdrRepository.UpdateAsync(updateTransferHdrWithJournalId);
                        }

                        var store = await _storeRepository.GetAsync(s => s.FId == Currentbss.CustomStoreID);
                        var currency = await _currencyRepository.GetAsync(c => c.FCurStatus == true);
                        tblJournalHdrEntity.TblJournalDtls.Add(new TblJournalDtl()
                        {
                            FId = 1,
                            FJournalId = journalHdrMaxID,
                            FAccountId = store != null ? Convert.ToInt64(store.UserCode) : 0,
                            FSubAcc = "",
                            FDocId = notes,
                            FDocDate = DateTime.Now.Date,
                            FDeptLoc = journalValue,
                            FCrdtLoc = 0,
                            FDeptFrgn = 0,
                            FCrdtFrgn = 0,
                            FCurrencyId = currency != null ? currency.FCurCode : 0,
                            Cc = 0,
                            Cc2 = 0,
                            FRate = 1,
                            Documented = true
                        });

                        var subAccountSystem = await _subAccountSystemRepository.GetAsync(a => a.FId == 0 && a.FSubId == 12);
                        tblJournalHdrEntity.TblJournalDtls.Add(new TblJournalDtl()
                        {
                            FId = 2,
                            FJournalId = journalHdrMaxID,
                            FAccountId = subAccountSystem != null ? subAccountSystem.FAccountNo : 0,
                            FSubAcc = "",
                            FDocId = notes,
                            FDocDate = DateTime.Now.Date,
                            FDeptLoc = 0,
                            FCrdtLoc = journalValue,
                            FDeptFrgn = 0,
                            FCrdtFrgn = 0,
                            FCurrencyId = currency != null ? currency.FCurCode : 0,
                            Cc = 0,
                            Cc2 = 0,
                            FRate = 1,
                            Documented = true
                        });
                        await _journalHdrRepository.AddAsync(tblJournalHdrEntity);
                    }

                    string customerMobile = updateTblTransOutHdr.FCust.FMobile;
                    if (Currentbss.UIG_SMS_ACTIV == true)
                    {
                        if (Currentbss.DeliveryMessage != "")
                        {
                            var smsOut = new SmsOut()
                            {
                                SmsOutReceiver = customerMobile,
                                SmsOutOperator = Currentbss.UIG_SMS,
                                SmsOutSender = Currentbss.UIG_SMS,
                                SmsOutStatus = "send",
                                SmsOutMsgtype = "SMS:TEXT",
                                SmsOutLang = 2,
                                SmsOutUser = "system",
                                SmsOutMsgView = Currentbss.DeliveryMessage,
                                SmsStatus = 0,
                                SmsCount = 1
                            };
                            await _smsOutRepository.AddAsync(smsOut);
                        }
                        else
                        {
                            var smsOut = new SmsOut()
                            {
                                SmsOutReceiver = customerMobile,
                                SmsOutOperator = Currentbss.UIG_SMS,
                                SmsOutSender = Currentbss.UIG_SMS,
                                SmsOutStatus = "send",
                                SmsOutMsgtype = "SMS:TEXT",
                                SmsOutLang = 2,
                                SmsOutUser = "system",
                                SmsOutMsgView = "عزيزي العميل يمكنك استلام طلبك رقم : " + salesOrderID.ToString() + "ت: " + "", // Currentbss.fTelephone1
                                SmsStatus = 0,
                                SmsCount = 1
                            };
                            await _smsOutRepository.AddAsync(smsOut);
                        }
                    }
                }
                else
                {
                    int transferHdrMaxID = _transferHdrRepository.GetAll().Select(t => t.FId).AsEnumerable().DefaultIfEmpty(0).Max() + 1;
                    var newTransferHdr = new TblTransferHdr()
                    {
                        FId = transferHdrMaxID,
                        FStoreIn = Currentbss.ShowRoomStoreID,
                        FSubStoreIn = Currentbss.ShowRoomSubStoreID,
                        FDesc = "هذا الطلب شوورم من أمر بيع " + salesOrderID,
                        ToBranch = branchID,
                        TypeId = 64,
                        StatusId = 3, // 3
                        DocReceiveId = receivedID,
                        SalesOrderNo = salesOrderID,
                        FDate = DateTime.Now.Date,
                        FPosted = true
                    };
                    await _transferHdrRepository.AddAsync(newTransferHdr);

                    var updateTransferHdr = await _transferHdrRepository.GetAsync(t => t.FId == receivedID);
                    if (updateTransferHdr != null)
                    {
                        updateTransferHdr.StatusId = 3;
                        await _transferHdrRepository.UpdateAsync(updateTransferHdr);
                    }

                    var updateTransOutHdr = await _transOutHdrRepository.GetAsync(t => t.FId == salesOrderID);
                    if (updateTransOutHdr != null)
                    {
                        updateTransOutHdr.ManStatusId = 4;
                        await _transOutHdrRepository.UpdateAsync(updateTransOutHdr);
                    }
                }

                return await _uow.SaveChangeAsync() > 0;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Domain;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.ProductionManagement;
using AlnaseejErp.Domain.DTOs.SalesManagment.CashTrans;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder.VoucherReceipt;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;
using AlnaseejErp.Shared.Helpers.DateTimeOperation;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.SalesManagment.Implementation
{
    public class SalesOrderServices : ISalesOrderServices
    {
        private readonly ISPSalesManagementRepository _sPSalesManagementRepository;
        private readonly ITransInHdrRepository _transInHdrRepository;
        private readonly ISPMainSystemRepository _sPMainSystemRepository;
        private readonly ITransOutHdrRepository _transOutHdrRepository;
        private readonly ITransOutDtlRepository _transOutDtlRepository;
        private readonly IUsersRepository _usersRepository;
        private readonly IProductionSettingRepository _productionSettingRepository;
        private readonly ICashTransRepository _cashTransRepository;
        private readonly IManOrderHdrRepository _manOrderHdrRepository;
        private readonly IArApNotificationRepository _arApNotificationRepository;
        private readonly IArApPrePaidRepository _arApPrePaidRepository;
        private readonly IManItemPropertyRepository _manItemPropertyRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IItemRepository _itemRepository;
        private readonly ITatreezOptionsRepository _tatreezOptionsRepository;
        private readonly IGLSettingsRepository _gLSettingsRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        private readonly ITransReturnHDRRepository _transReturnHDRRepository;
        private readonly ISalesOrdersHdrRepository _salesOrdersHdrRepository;
        private readonly ITransReturnDtlRepository _transReturnDtlRepository;
        private readonly IItemsStoresRepository _itemsStoresRepository;
        private readonly IJournalHdrRepository _journalHdrRepository;
        private readonly IJournalTypeRepository _journalTypeRepository;
        private readonly IJournalDtlRepository _journalDtlRepository;
        private readonly ICurrencyRepository _currencyRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly ICashRepository _cashRepository;
        private readonly ITransferHdrRepository _transferHdrRepository;
        private readonly ISalesOrdersReadyDtlRepository _salesOrdersDtlRepository;
        private readonly ITransOutBomRepository _transOutBomRepository;
        private readonly IManItemProductionCostRepostiory _manItemProductionCostRepostiory;
        private readonly ICostRepository _costRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly IManItemForProductionRepository _manItemForProductionRepository;
        private readonly IManItemForProductionDtlRepostiory _manItemForProductionDtlRepostiory;
        private readonly IManRawMaterialRepository _manRawMaterialRepository;
        private readonly ITransOutManRepository _transOutManRepository;

        public SalesOrderServices(ISPSalesManagementRepository sPSalesManagementRepository,
            ISPMainSystemRepository sPMainSystemRepository,
            IProductionSettingRepository productionSettingRepository,
            IUsersRepository usersRepository,
            ITransInHdrRepository transInHdrRepository,
            ICashTransRepository cashTransRepository,
            IArApPrePaidRepository arApPrePaidRepository,
            ITransOutHdrRepository transOutHdrRepository,
            ITransOutDtlRepository transOutDtlRepository,
            IManOrderHdrRepository manOrderHdrRepository,
            IArApNotificationRepository arApNotificationRepository,
            ITransOutManRepository transOutManRepository,
            IManItemPropertyRepository manItemPropertyRepository,
            ICompanyRepository companyRepository,
            IItemRepository itemRepository,
            ITatreezOptionsRepository tatreezOptionsRepository,
            IGLSettingsRepository gLSettingsRepository,
            IMapper mapper,
            IUnitOfWork uow,
            ITransReturnHDRRepository transReturnHDRRepository,
            ISalesOrdersHdrRepository salesOrdersHdrRepository,
            ITransReturnDtlRepository transReturnDtlRepository,
            IItemsStoresRepository itemsStoresRepository,
            IJournalHdrRepository journalHdrRepository,
            IJournalTypeRepository journalTypeRepository,
            IJournalDtlRepository journalDtlRepository,
            ICurrencyRepository currencyRepository,
            ICustomerRepository customerRepository,
            ICashRepository cashRepository,
            ITransferHdrRepository transferHdrRepository,
            ISalesOrdersReadyDtlRepository salesOrdersDtlRepository,
            ITransOutBomRepository transOutBomRepository,
            IManItemProductionCostRepostiory manItemProductionCostRepostiory,
            ICostRepository costRepository,
            IStoreRepository storeRepository,
            IManItemForProductionRepository manItemForProductionRepository,
            IManItemForProductionDtlRepostiory manItemForProductionDtlRepostiory,
            IManRawMaterialRepository manRawMaterialRepository

            )
        {
            _sPSalesManagementRepository = sPSalesManagementRepository;
            _productionSettingRepository = productionSettingRepository;
            _transOutHdrRepository = transOutHdrRepository;
            _transOutDtlRepository = transOutDtlRepository;
            _usersRepository = usersRepository;
            _arApPrePaidRepository = arApPrePaidRepository;
            _transInHdrRepository = transInHdrRepository;
            _sPMainSystemRepository = sPMainSystemRepository;
            _cashTransRepository = cashTransRepository;
            _manOrderHdrRepository = manOrderHdrRepository;
            _cashTransRepository = cashTransRepository;
            _arApNotificationRepository = arApNotificationRepository;
            _arApPrePaidRepository = arApPrePaidRepository;
            _transOutManRepository = transOutManRepository;
            _manItemPropertyRepository = manItemPropertyRepository;
            _companyRepository = companyRepository;
            _itemRepository = itemRepository;
            _tatreezOptionsRepository = tatreezOptionsRepository;
            _gLSettingsRepository = gLSettingsRepository;
            _mapper = mapper;
            _uow = uow;
            _transReturnHDRRepository = transReturnHDRRepository;
            _salesOrdersHdrRepository = salesOrdersHdrRepository;
            _transReturnDtlRepository = transReturnDtlRepository;
            _itemsStoresRepository = itemsStoresRepository;
            _journalHdrRepository = journalHdrRepository;
            _journalTypeRepository = journalTypeRepository;
            _journalDtlRepository = journalDtlRepository;
            _currencyRepository = currencyRepository;
            _customerRepository = customerRepository;
            _cashRepository = cashRepository;
            _transferHdrRepository = transferHdrRepository;
            _salesOrdersDtlRepository = salesOrdersDtlRepository;
            _transOutBomRepository = transOutBomRepository;
            _manItemProductionCostRepostiory = manItemProductionCostRepostiory;
            _costRepository = costRepository;
            _storeRepository = storeRepository;
            _manItemForProductionRepository = manItemForProductionRepository;
            _manItemForProductionDtlRepostiory = manItemForProductionDtlRepostiory;
            _manRawMaterialRepository = manRawMaterialRepository;
        }

        #region Utilities

        private bool ValidateDtls(List<TblTransOutDtl> tblTransOutDtls)
        {
            return (bool)!tblTransOutDtls?.Any(x => x.FPrice <= 0);
        }

        private async Task<bool> Post(TblTransOutHdr tblTransOutHdrEtity, UserInfoDTO userInfo)
        {
            try
            {
                // var transoutApprepaid = _transOutHdrRepository.GetTranoutHdrApPrepaid(tblTransOutHdrEtity.ManualSalesOrderNo).FirstOrDefault();
                //  var SalesemanEntity = _usersRepository.Get(u => u.UigId == transoutApprepaid.SalesManId);

                //if (transoutApprepaid.Val <= 0)
                //{
                //    return (false, "paid value less than the required !");
                //}
                //if (transoutApprepaid.Val > (double)SalesemanEntity.DiscountValue)
                //{
                //    return (false, "paid value Greater than allowed !");
                //}

                var ManOrderTypeID = tblTransOutHdrEtity?.ManOrderTypeId;
                var ApPrePaidAdd = new ArApPrePaid();
                string fNote = string.Empty;
                ApPrePaidAdd.Id = _arApPrePaidRepository.GetAll().Max(x => x.Id) + 1;
                ApPrePaidAdd.FDate = DateOperation.lomardatetime;
                ApPrePaidAdd.CustId = tblTransOutHdrEtity.FCustId;
                ApPrePaidAdd.Val = tblTransOutHdrEtity.FValue;
                ApPrePaidAdd.FDueDate = DateTime.Now;
                ApPrePaidAdd.Rate = 1;
                ApPrePaidAdd.PayType = 1;
                ApPrePaidAdd.Posted = true;
                ApPrePaidAdd.Type = 1;

                string Notes = string.Empty;
                //if (ApPrePaidAdd.Val == transoutApprepaid.NetValue)
                //{
                //    Notes = "Completed Sales Order  " + tblTransOutHdrEtity.ManualSalesOrderNo;
                //}
                //else
                //{
                //    Notes = "PrePaid Sales Order  " + tblTransOutHdrEtity.ManualSalesOrderNo;
                //}
                var Currentbss = await _sPMainSystemRepository.GetBranchStoreSettingByBranchID((int)userInfo.BranchId);

                ApPrePaidAdd.BranchId = (int)userInfo.BranchId;
                ApPrePaidAdd.CashId = Currentbss.fBranchID;
                ApPrePaidAdd.SalesManId = tblTransOutHdrEtity.AgentId; //salse man 
                ApPrePaidAdd.AuditDate = DateOperation.lomardatetime;
                await _arApPrePaidRepository.AddAsync(ApPrePaidAdd);
                var updateEntity = (_transOutHdrRepository.Get(x => x.FId == tblTransOutHdrEtity.FId));
                updateEntity.FPosted = true;
                updateEntity.Lomar = 2;
                updateEntity.ProductionOperationsTypeId = 1;
                updateEntity.FUserId = userInfo.Userid;

                // tbltrans cache
                TblCashTran addCashTrans = new TblCashTran();
                addCashTrans.FId = _cashTransRepository.GetAll().Max(x => x.FId) + 1;
                addCashTrans.FBranchId = (int)userInfo.BranchId;
                addCashTrans.FCashId = Currentbss.CashID;
                //addCashTrans.FValue = (decimal)transoutApprepaid.Val;
                addCashTrans.FDate = DateOperation.lomardatetime;
                addCashTrans.FBillNo = tblTransOutHdrEtity.ManualSalesOrderNo.ToString();
                addCashTrans.CustId = tblTransOutHdrEtity.FCustId;
                await _cashTransRepository.AddAsync(addCashTrans);
                var addTransInHDR = new TblTransInHdr();

                //addTransInHDR.FId = _transInHdrRepository.GetAll().Max(x => x.FId) + 1;
                addTransInHDR.FStoreIn = Convert.ToInt32(Currentbss.CustomStoreID);
                addTransInHDR.FSubStoreIn = Convert.ToInt32(Currentbss.CustomSubStoreID);
                addTransInHDR.FSupId = 0;
                addTransInHDR.FStoreOut = 0;
                addTransInHDR.FSubStoreOut = 0;
                addTransInHDR.FDate = DateOperation.lomardatetime;
                addTransInHDR.FDesc = "أستلام بضاعة من فاتورة تصليح " + tblTransOutHdrEtity.Repairid;
                addTransInHDR.FPosted = false;
                addTransInHDR.FCustId = tblTransOutHdrEtity.FCustId;
                addTransInHDR.NetValue = 0;
                addTransInHDR.FDuedate = DateOperation.lomardatetime;
                addTransInHDR.FUserId = (int)userInfo.Kadiid;
                addTransInHDR.TransDate = DateOperation.lomardatetime;
                addTransInHDR.FInvValue = 0;
                addTransInHDR.ShippingDate = DateOperation.lomardatetime;
                //  addTransInHDR.SalesmanId = (int)SalesemanEntity.UigId;
                var manOrderDtlList = new List<ManOrderDtl>();

                foreach (var objTransOutDTL in tblTransOutHdrEtity.TblTransOutDtls)
                {
                    TblTransInDtl objadd = new TblTransInDtl();
                    //objadd.FTransId = addTransInHDR.FId;
                    objadd.FItemId = objTransOutDTL.FItemId;
                    objadd.FQuantity = objTransOutDTL.FQuantity;
                    objadd.FPrice = 0;
                    objadd.FRest = objTransOutDTL.FQuantity;
                    objadd.FUnitId = 1;// objTransOutDTL.FUnitId;
                    objadd.FRate = 1;
                    objadd.FUserId = (int)userInfo.Kadiid;

                    addTransInHDR.TblTransInDtls.Add(objadd);
                    manOrderDtlList.Add(new ManOrderDtl()
                    {
                        // HdrId = 
                        ItemProducedId = objTransOutDTL.ModelId,
                        FDesc = objTransOutDTL.ItemDesc,
                        FQuantity = objTransOutDTL.FQuantity
                    });

                    //AddRawMaterial(objTransOutDTL);
                }
                await _transInHdrRepository.AddAsync(addTransInHDR);


                if (ManOrderTypeID != 4)
                {

                    updateEntity.ManOrderHdrs.Add(new ManOrderHdr()
                    {
                        //HdrId = tblTransOutHdrEtity.SalesOrderNo,
                        FDesc = Notes,
                        SalesOrderId = tblTransOutHdrEtity.FId,
                        LineId = 4,
                        CustomerId = tblTransOutHdrEtity.FCustId,
                        ManOrderDtls = manOrderDtlList
                    });

                }

                _transOutHdrRepository.Update(updateEntity);

                if (_uow.SaveChange() > 0)
                {
                    foreach (var objTransOutDTL in tblTransOutHdrEtity.TblTransOutDtls)
                    {
                        AddRawMaterial(objTransOutDTL, updateEntity.ManOrderHdrs.FirstOrDefault().HdrId);
                    }
                    if (_uow.SaveChange() > 0)
                        return true;
                    else
                        return false;
                }
                else

                    return false;
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        private void AddRawMaterial(TblTransOutDtl objTransOutDTL, long orderID)
        {
            //
            var rowmat = objTransOutDTL.ItemDesc.Split(',');
            List<manItemForProductionDTO> listmanItem;
            if (objTransOutDTL.FUnitId == 6 && rowmat[14] != "0")
            {
                listmanItem = _itemRepository.GetList(x => x.FId == long.Parse(rowmat[14])).ProjectTo<manItemForProductionDTO>(_mapper.ConfigurationProvider).ToList();

            }
            else if (objTransOutDTL.FUnitId == 11 && rowmat[7] != "0")
            {
                listmanItem = _itemRepository.GetList(x => x.FId == long.Parse(rowmat[14])).ProjectTo<manItemForProductionDTO>(_mapper.ConfigurationProvider).ToList();
            }
            else
            {
                listmanItem = _manItemForProductionDtlRepostiory.GetListIncluding(i => i.Hdr, x => x.Hdr.ItemId == objTransOutDTL.FItemId && x.Selected).ProjectTo<manItemForProductionDTO>(_mapper.ConfigurationProvider).ToList();
            }
            List<ManRawMaterial> manRawList = new List<ManRawMaterial>();
            var productionSetting = _productionSettingRepository.Get(x => x.OperationId == 1 && x.Active == true && !x.IsDeleted);
            if (listmanItem != null)
            {
                List<ManRawMaterial> manRawMaterials = new List<ManRawMaterial>();// listNewmanItem 

                foreach (manItemForProductionDTO manItemForProductionHdr in listmanItem)
                {
                    int x = 0;

                    foreach (ManRawMaterial manRawMaterial in manRawMaterials)//listHeadnews
                    {
                        if (manItemForProductionHdr.ItemIDDTL == manRawMaterial.ItemId)
                        {
                            x++;
                            manRawMaterial.FQuantity = 0;
                            manRawMaterial.ItemId = manItemForProductionHdr.ItemIDDTL;
                            manRawMaterial.FRate = 1;
                            manRawMaterial.FeatureId = 0;
                            manRawMaterial.UnitId = manItemForProductionHdr.UnitID;
                            manRawMaterial.StoreId = 1;
                            manRawMaterial.StoreOperationId = 2;
                            manRawMaterial.SubStoreId = 101;
                            manRawMaterial.SubStoreOperationId = 201;
                        }


                    }
                    if (x == 0)
                    {

                        ManRawMaterial objmanRawMaterial = new ManRawMaterial();

                        objmanRawMaterial.FQuantity = manItemForProductionHdr.fquantity * objTransOutDTL.FQuantity ?? 0;
                        objmanRawMaterial.OrderId = Convert.ToInt32(orderID);
                        objmanRawMaterial.ItemId = manItemForProductionHdr.ItemIDDTL;
                        objmanRawMaterial.FRate = 1;
                        objmanRawMaterial.FeatureId = manItemForProductionHdr.FeatureID;
                        objmanRawMaterial.UnitId = manItemForProductionHdr.UnitID;
                        objmanRawMaterial.StoreId = 1;
                        objmanRawMaterial.StoreOperationId = 2;
                        objmanRawMaterial.SubStoreId = 101;
                        objmanRawMaterial.SubStoreOperationId = 201;
                        manRawMaterials.Add(objmanRawMaterial);
                    }
                }
                // add range manRawMaterials


                var manItemForProductionList = _manItemForProductionDtlRepostiory.GetList(x => x.HdrId == objTransOutDTL.ModelId && !x.Selected).ToList(); // ListmanItemForProductionDtl
                List<ManRawMaterial> manRawMaterialList = new List<ManRawMaterial>();// listNewmanItemDtl 

                foreach (var manItemForProductionDtl in manItemForProductionList)
                {
                    int x = 0;
                    foreach (var listHeadnews in manRawMaterialList)
                    {
                        if (manItemForProductionDtl.ItemId == listHeadnews.ItemId)
                        {
                            x++;
                            listHeadnews.FQuantity = 0;//listHeadnews.fQuantity + (manItemForProductionHdr.fquantity * row.fQuantity);
                                                       //listHeadnews.OrderID = transferid;
                            listHeadnews.ItemId = manItemForProductionDtl.ItemId;
                            listHeadnews.FRate = 1;
                            listHeadnews.FeatureId = 0;// manItemForProductionHdr.FeatureID;
                            listHeadnews.UnitId = manItemForProductionDtl.UnitId;
                            listHeadnews.StoreId = 1;
                            listHeadnews.StoreOperationId = 2;
                            listHeadnews.SubStoreId = 101;
                            listHeadnews.SubStoreOperationId = 201;
                        }


                    }
                    if (x == 0)
                    {

                        ManRawMaterial objmanRawMaterial = new ManRawMaterial();
                        objmanRawMaterial.FQuantity = (float)(manItemForProductionDtl.FQuantity) * objTransOutDTL.FQuantity;
                        // objmanRawMaterial.OrderID = transferid;
                        objmanRawMaterial.ItemId = manItemForProductionDtl.ItemId;
                        objmanRawMaterial.FRate = 1;
                        objmanRawMaterial.FeatureId = manItemForProductionDtl.FeatureId;
                        objmanRawMaterial.UnitId = manItemForProductionDtl.UnitId;
                        objmanRawMaterial.StoreId = 1;
                        objmanRawMaterial.StoreOperationId = 2;
                        objmanRawMaterial.SubStoreId = 101;
                        objmanRawMaterial.SubStoreOperationId = 201;
                        manRawMaterialList.Add(objmanRawMaterial);

                    }
                }
                manRawMaterials.AddRange(manRawMaterialList);
                _manRawMaterialRepository.AddRange(manRawMaterials);
                // add range manRawMaterialList
                /*
                sqlinsert += " insert into manRawMaterial (OrderID,ItemID,FeatureID,fQuantity,UnitID,frate,storeid,StoreOperationID,SubStoreID,SubStoreOperationID)  " +
                "values (@HdrID," + listlistNewmanItem.ItemID + "," + listlistNewmanItem.FeatureID + "," + listlistNewmanItem.fQuantity + "," + listlistNewmanItem.UnitID + ",1," + settings[0].StoreOUT + "," + settings[0].StoreIN + "," + settings[0].SubStoreOUT + "," + settings[0].SubStoreIN + ")  ";

                 */

                //
            }
        }

        #endregion

        public async Task<List<CashTransDto>> GetSalesOrderCashTrans(int fID)
        {
            try
            {
                var cashTrans = await _cashTransRepository.GetAllAsync(cash => cash.FBillNo == fID.ToString());
                return _mapper.Map<List<CashTransDto>>(cashTrans);
            }
            catch (Exception ex)
            {
                if (ex is BusinessException businessException)
                    throw;

                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Failed);
            }
        }

        private async Task<double> GetOrderPayments(int fID)
        {
            try
            {
                var arApNotificationValues = await _arApNotificationRepository.GetAllAsync(x => x.Salesorderno == fID && x.FNoteType == 1);
                var arApPrePaidValues = await _arApPrePaidRepository.GetAllAsync(x => x.ManSalesOrder == fID);

                return arApPrePaidValues.Sum(x => x.Val) - arApNotificationValues.Sum(x => Convert.ToDouble(x.FNoteValue));
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public async Task<int> PostSalesOrder(long salesOdredID, UserInfoDTO userInfo)
        {
            try
            {
                //string Allstorefinish = string.Join(",", _productionSettingRepository.GetAll().Select(x => x.StoreFinish).ToArray());
                //var transOutHdrEntity = _sPSalesManagementRepository.Getorderhdr(salesOdredID, "");
                var transOutHdrEntity = await _transOutHdrRepository.GetAll(x => x.FId == salesOdredID)
                                                                        .Include(x => x.TblTransOutDtls)
                                                                            .ThenInclude(x => x.TblTransOutMen).AsNoTracking().FirstOrDefaultAsync();

                // var transOutHdrEntitiy = await _transOutHdrRepository.GetAsync(t => t.FId == transId);
                if (transOutHdrEntity == null)
                {
                    throw new BusinessException(StatusCodes.Status200OK, ErrorMessages.Error_NotFound_Order);
                }
                if (transOutHdrEntity.FPosted)
                {
                    throw new BusinessException(StatusCodes.Status200OK, ErrorMessages.Erorr_posted_Befor);
                }

                // check if foront or back length  sizes equals to zero
                if (!transOutHdrEntity.TblTransOutDtls.SelectMany(x => x.TblTransOutMen).ToList().ValidateSizes())
                {
                    throw new BusinessException(StatusCodes.Status200OK, ErrorMessages.Error_In_Sizes);
                }

                if (userInfo?.BranchId == transOutHdrEntity.FBranchId)
                {

                    if (!ValidateDtls(transOutHdrEntity.TblTransOutDtls.ToList()))// testing if any salse order detail has a zero price 
                    {
                        throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Erorr_in_prices, 0);
                    }
                    if (transOutHdrEntity.Repairid == 0)
                    {
                        var araprepaid = _arApPrePaidRepository.Get(x => x.Type == 1 && x.ManSalesOrder == transOutHdrEntity.FId);

                        if (true/*araprepaid!=null && transOutHdrEntity.FInvValue >= araprepaid.Val*/)
                        {
                            await Post(transOutHdrEntity, userInfo);

                        }
                        else
                        {
                            throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_Prepaid);
                        }
                    }

                }
                else
                {
                    await Post(transOutHdrEntity, userInfo);

                }

                return 200;
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public SalesOrderDto GetById(int transOutHdrID)
        {
            try
            {
                var x = _transOutHdrRepository.Get(t => t.FId == transOutHdrID);
                var transOutrHdrEntity =
                    _transOutHdrRepository.GetAll(t => t.FId == transOutHdrID)
                    .Include(t => t.TblTransOutDtls)
                    .ThenInclude(t => t.TblTransOutMen)
                    .Include(t => t.TblTransOutDtls)
                    .ThenInclude(t => t.TblTransOutDtlmodelTypeDtls).FirstOrDefault();
                var transOutHdrDto = _mapper.Map<SalesOrderDto>(transOutrHdrEntity);
                return transOutHdrDto;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<SalesOrderDto> Create(int branchID, int userID, SalesOrderDto salesOrderDto)
        {
            try
            {
                //" INSERT INTO tblTransOutBom (BomSerial, ItemID, fQuantity, UnitID, FeatureID)
                //SELECT @BomSerial, ItemID, fQuantity, UnitID, FeatureID FROM tblTransOutBom WHERE
                //BomSerial = (SELECT BomSerial FROM tblTransOutDTL WHERE fTransID = " + SalesOrderNo + " AND fItemID = " + ItemNo + " AND Seq = " + Seq + ")


                var Currentbss = await _sPMainSystemRepository.GetBranchStoreSettingByBranchID(branchID);
                var transOutHdrEntity = new TblTransOutHdr()
                {
                    FId = 0,
                    FBranchId = branchID,
                    HoldingId = 1,
                    FCustId = salesOrderDto.FCustID,
                    CashId = Currentbss != null ? Currentbss.CashID : 0,
                    SubType = salesOrderDto.SubType,
                    StatusId = 1,
                    ManStatusId = 1,
                    ManOrderTypeId = salesOrderDto.ManOrderTypeId,
                    AgentId = salesOrderDto.AgentID,
                    SizeManId = salesOrderDto.AgentID,
                    FUserId = userID,
                    FType = 77,
                    FPosted = false,
                    FDate = salesOrderDto.FDate,
                    ValidUntil = salesOrderDto.ValidUntil,
                    InvoiceDate = DateTime.Now,
                    TransIssuDate1 = DateTime.Now,
                    TransIssuDate2 = DateTime.Now,
                    TransDate = DateTime.Now,
                    TimeIn = DateTime.Now,
                    DateOut = DateTime.Now,
                    TimeOut = DateTime.Now,
                    ExpectedDate = DateTime.Now,
                    ProductionOperationsTypeId = 1,
                    FInvValue = salesOrderDto.FInvValue,
                    FValue = salesOrderDto.FValue,
                    TaxPercent = salesOrderDto.TaxPercent,
                    TaxValue = salesOrderDto.TaxValue,
                    UrgentValue = salesOrderDto.UrgentValue,
                    DiscValue = salesOrderDto.DiscValue,
                    DiscPercent = salesOrderDto.DiscPercentage,
                    FDesc = salesOrderDto.FDesc,
                };
                var transOutDtls = new List<TblTransOutDtl>();
                var maxBomSerial = _transOutDtlRepository.GetList(x => true).Max(x => x.BomSerial);
                maxBomSerial++;

                salesOrderDto.salesOrderDtls.ToList().ForEach(dtl =>
                {
                    var x = new TblTransOutDtl()
                    {
                        //FTransId = fID,
                        FItemId = dtl.FItemID,
                        Seq = 1,
                        FUnitId = dtl.FUnitID,
                        FeatureId = dtl.FeatureID,
                        ModelId = dtl.ModelID,
                        FQuantity = dtl.FQuantity,
                        FRest = dtl.FQuantity,
                        FRate = 1,
                        FPrice = dtl.FPrice,
                        ModelDesc = dtl.ModelDesc,
                        ItemDesc = dtl.ItemDesc,
                        ItemDescAr = dtl.ItemDescAr,
                        ThobeDescription = dtl.Notes,
                        FabricId = dtl.FabricID,
                        FExpDate = new DateTime(2500, 12, 1),
                        FLastQuant = dtl.FQuantity,
                        Remain = dtl.FQuantity,
                        QuantityRemain = dtl.FQuantity,
                        InvoiceOrder = 0, // get max then add 1
                        BomSerial = maxBomSerial, // get max then add 1
                        FtatreezOptionId = dtl.FTatreezOptionId,
                        IsOuterFabric = dtl.IsOuterFabric,
                        FabricName = dtl.FabricName,
                        FfabricWidthId = dtl.FFabricWidthId,
                        TblTransOutDtlmodelTypeDtls = dtl.salesOrderDetailModelTypeDtls.Select(modelType => new TblTransOutDtlmodelTypeDtl()
                        {
                            ModelTypeDtlid = modelType.ModelTypeDtlid
                        }).ToList(),

                        TblTransOutMen = dtl.salesOrderMeasurements.Select(transOutMan => new TblTransOutMan()
                        {
                            FItemId = transOutMan.FItemId,
                            Seq = transOutMan.Seq,
                            PropertyId = transOutMan.PropertyId,
                            FValue = transOutMan.FValue,
                            FExpDate = new DateTime(2500, 12, 1),
                            FeatureId = transOutMan.FeatureId
                        }).ToList(),
                        TblTransOutBoms = new List<TblTransOutBom>()
                        {
                            new TblTransOutBom()
                        {
                            BomSerial = maxBomSerial,
                            ItemId = dtl.FItemID,
                            FQuantity = (decimal)dtl.FQuantity,
                            UnitId = dtl.FUnitID,
                            FeatureId = dtl.FeatureID
                        }
                        }
                    };
                    transOutHdrEntity.TblTransOutDtls.Add(x);
                });
                var i = await _transOutHdrRepository.AddAsync(transOutHdrEntity);
                return await _uow.SaveChangeAsync() > 0 ? _mapper.Map<SalesOrderDto>(transOutHdrEntity) : null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public void Update(SalesOrderDto salesOrderDto)
        {
            try
            {
                var transOutHdrEntity = _transOutHdrRepository.GetIncludes(x => x.FId == salesOrderDto.FID, x => x.TblTransOutDtls);
                transOutHdrEntity.FCustId = salesOrderDto.FCustID;
                transOutHdrEntity.SubType = salesOrderDto.SubType;
                transOutHdrEntity.ManOrderTypeId = salesOrderDto.ManOrderTypeId;
                transOutHdrEntity.ValidUntil = salesOrderDto.ValidUntil;
                transOutHdrEntity.FInvValue = salesOrderDto.FInvValue;
                transOutHdrEntity.TaxPercent = salesOrderDto.TaxPercent;
                transOutHdrEntity.TaxValue = salesOrderDto.TaxValue;
                transOutHdrEntity.UrgentValue = salesOrderDto.UrgentValue;
                transOutHdrEntity.DiscValue = salesOrderDto.DiscValue;
                transOutHdrEntity.DiscPercent = salesOrderDto.DiscPercentage;
                transOutHdrEntity.FDesc = salesOrderDto.FDesc;

                var IDs = transOutHdrEntity.TblTransOutDtls.Select(x => x.FId);
                var removedDetailsIDs = transOutHdrEntity.TblTransOutDtls.Where(d => !IDs.Contains(d.FId)).Select(t => t.FId).ToList();
                var newDetails = salesOrderDto.salesOrderDtls.Where(t => t.FID == 0).ToList();
                var updatedDetails = salesOrderDto.salesOrderDtls.Where(t => t.FID != 0 && !removedDetailsIDs.Contains(t.FID)).Select(dtl => new TblTransOutDtl()
                {
                    FTransId = dtl.FTransId,
                    FId = dtl.FID,
                    FItemId = dtl.FItemID,
                    Seq = 1,
                    FUnitId = dtl.FUnitID,
                    FeatureId = dtl.FeatureID,
                    ModelId = dtl.ModelID,
                    FQuantity = dtl.FQuantity,
                    FRest = dtl.FQuantity,
                    FRate = 1,
                    FPrice = dtl.FPrice,
                    ModelDesc = dtl.ModelDesc,
                    ItemDesc = dtl.ItemDesc,
                    ItemDescAr = dtl.ItemDescAr,
                    ThobeDescription = dtl.Notes,
                    FabricId = dtl.FabricID,
                    FExpDate = new DateTime(2500, 12, 1),
                    FLastQuant = dtl.FQuantity,
                    Remain = dtl.FQuantity,
                    QuantityRemain = dtl.FQuantity,
                    InvoiceOrder = 0, // get max then add 1
                    BomSerial = 0, // get max then add 1
                    FtatreezOptionId = dtl.FTatreezOptionId,
                    IsOuterFabric = dtl.IsOuterFabric,
                    FabricName = dtl.FabricName,
                    FfabricWidthId = dtl.FFabricWidthId,
                    BatchNo = "",
                });
                transOutHdrEntity.TblTransOutDtls = new System.Collections.ObjectModel.ObservableCollection<TblTransOutDtl>(updatedDetails.ToList().Distinct());
                _transOutHdrRepository.Update(transOutHdrEntity);

                //updatedDetails.ToList().ForEach(dtl => _transOutDtlRepository.Update(dtl));
                newDetails.ToList().ForEach(dtl => _transOutDtlRepository.Delete(dtl));
                var dtls = newDetails.ToList().Select(dtl => new TblTransOutDtl()
                {
                    FTransId = dtl.FTransId,
                    FItemId = dtl.FItemID,
                    Seq = 1,
                    FUnitId = dtl.FUnitID,
                    FeatureId = dtl.FeatureID,
                    ModelId = dtl.ModelID,
                    FQuantity = dtl.FQuantity,
                    FRest = dtl.FQuantity,
                    FRate = 1,
                    FPrice = dtl.FPrice,
                    ModelDesc = dtl.ModelDesc,
                    ItemDesc = dtl.ItemDesc,
                    ItemDescAr = dtl.ItemDescAr,
                    ThobeDescription = dtl.Notes,
                    FabricId = dtl.FabricID,
                    FExpDate = new DateTime(2500, 12, 1),
                    FLastQuant = dtl.FQuantity,
                    Remain = dtl.FQuantity,
                    QuantityRemain = dtl.FQuantity,
                    InvoiceOrder = 0, // get max then add 1
                    BomSerial = 0, // get max then add 1
                    FtatreezOptionId = dtl.FTatreezOptionId,
                    IsOuterFabric = dtl.IsOuterFabric,
                    FabricName = dtl.FabricName,
                    FfabricWidthId = dtl.FFabricWidthId,
                    TblTransOutDtlmodelTypeDtls = dtl.salesOrderDetailModelTypeDtls.Select(modelType => new TblTransOutDtlmodelTypeDtl()
                    {
                        ModelTypeDtlid = modelType.ModelTypeDtlid
                    }).ToList(),
                    TblTransOutMen = dtl.salesOrderMeasurements.Select(transOutMan => new TblTransOutMan()
                    {
                        FItemId = transOutMan.FItemId,
                        Seq = transOutMan.Seq,
                        PropertyId = transOutMan.PropertyId,
                        FValue = transOutMan.FValue,
                        FExpDate = new DateTime(2500, 12, 1),
                        FeatureId = transOutMan.FeatureId
                    }).ToList()
                }).ToList();
                _transOutDtlRepository.AddRange(dtls);
                _uow.SaveChange();

            }
            catch (Exception ex)
            {

            }
        }

        public PaginationObject<SP_SearchSalesOrdersDto> SearchSalesOrders(SalesOrderSearchDto salesOrderSearchDto, int pageNum, int pageSize)
        {
            try
            {
                var result = _sPSalesManagementRepository.SearchSalesOrders(salesOrderSearchDto, pageNum, pageSize);
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<TransOutManListItemDto> GetCustomerSizes(int customerId)
        {
            try
            {
                var customerSizes = (from tbltransOutHdr in _transOutHdrRepository.GetAll()

                                     join tbltransoutdtl in _transOutDtlRepository.GetAll()
                                     on tbltransOutHdr.FId equals tbltransoutdtl.FTransId

                                     join tbltransOutMan in _transOutManRepository.GetAll()
                                     on tbltransoutdtl.FId equals tbltransOutMan.FTransDtlId

                                     join manItemProperty in _manItemPropertyRepository.GetAll()
                                     on tbltransOutMan.PropertyId equals manItemProperty.PropertyId

                                     where tbltransOutHdr.FCustId == customerId && tbltransOutMan.Seq == 1
                                     select new TransOutManListItemDto
                                     {
                                         FValue = tbltransOutMan.FValue,
                                         PropertyId = tbltransOutMan.PropertyId,
                                         NameA = manItemProperty.FNameA,
                                         Name = manItemProperty.FName
                                     });

                return customerSizes.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<SalesOrderCostDto> CalculateItemsCost(SalesOrderCostDto salesOrderCost)
        {
            try
            {
                // get company settings to select item price with the man size.
                var company = await _companyRepository.GetAsync(c => c.Active);
                var generalSettings = _gLSettingsRepository.Get(g => g.Active);
                for (int i = 0; i < salesOrderCost.SalesOrderItems.Count; i++)
                {
                    var item = salesOrderCost.SalesOrderItems[i];
                    var thobe = await _itemRepository.GetAsync(i => i.FId == item.ItemID);
                    var fabric = await _itemRepository.GetAsync(i => i.FId == item.FabricID);
                    var tatreez = await _tatreezOptionsRepository.GetAsync(t => t.FId == item.TatreezID);
                    decimal itemTotalPrice = 0;

                    // calculate model price depending on man front size.
                    if (item.FrontSize > 0 && item.FrontSize < company.XsmallLength)
                    {
                        itemTotalPrice += thobe.FUnitPriceXs + fabric.FUnitPriceXs;
                    }
                    else if (item.FrontSize >= company.XsmallLength && item.FrontSize < company.SmallLength)
                    {
                        itemTotalPrice += thobe.FUnitPrice + fabric.FUnitPrice;
                    }
                    else if (item.FrontSize >= company.SmallLength && item.FrontSize < company.MediumLength)
                    {
                        itemTotalPrice += thobe.FUnitPriceM + fabric.FUnitPriceM;
                    }
                    else
                    {
                        itemTotalPrice += thobe.FUnitPriceL + fabric.FUnitPriceL;
                    }

                    itemTotalPrice += tatreez != null && tatreez.Price.HasValue ? (decimal)tatreez.Price.Value : 0;
                    item.Price = itemTotalPrice;
                }

                SalesOrderCostDto salesOrderCostDto = new SalesOrderCostDto();
                salesOrderCostDto.SalesOrderItems = salesOrderCost.SalesOrderItems;
                salesOrderCostDto.InvoiceTotal = salesOrderCost.SalesOrderItems.Sum(i => i.Price) + salesOrderCost.UrgentValue;
                salesOrderCostDto.TaxPercentage = generalSettings.Vatpercent.HasValue ? generalSettings.Vatpercent.Value : 0;
                salesOrderCostDto.TaxValue = salesOrderCostDto.InvoiceTotal * (salesOrderCostDto.TaxPercentage / 100);
                if (salesOrderCost.DiscountValue > 0)
                {
                    salesOrderCostDto.DiscountPercentage = salesOrderCost.DiscountValue / salesOrderCostDto.InvoiceTotal;
                    salesOrderCostDto.InvoiceTotalAfterDiscount = salesOrderCostDto.InvoiceTotal - salesOrderCost.DiscountValue;
                }
                else if (salesOrderCost.DiscountPercentage > 0)
                {
                    salesOrderCostDto.DiscountValue = salesOrderCostDto.InvoiceTotal * (salesOrderCost.DiscountPercentage / 100);
                    salesOrderCostDto.InvoiceTotalAfterDiscount = salesOrderCostDto.InvoiceTotal - salesOrderCostDto.DiscountValue;
                }
                else
                {
                    salesOrderCostDto.InvoiceTotalAfterDiscount = salesOrderCostDto.InvoiceTotal;
                }

                return salesOrderCostDto;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<SalesOrderDto> CopySalesOrder(int transOutHdrID, int branchID, int userID)
        {
            try
            {
                var transOutHdrEntity = _transOutHdrRepository.GetAll(transOut => transOut.FId == transOutHdrID)
                                        .Include(transOut => transOut.TblTransOutDtls).ThenInclude(dtl => dtl.TblTransOutDtlmodelTypeDtls)
                                        .Include(transOut => transOut.TblTransOutDtls).ThenInclude(dtl => dtl.TblTransOutMen).FirstOrDefault();

                if (transOutHdrEntity != null)
                {
                    transOutHdrEntity.FId = 0;
                    transOutHdrEntity.FBranchId = branchID;
                    transOutHdrEntity.FUserId = userID;
                    transOutHdrEntity.AgentId = userID;
                    transOutHdrEntity.SizeManId = userID;
                    transOutHdrEntity.FDate = DateTime.Now;
                    transOutHdrEntity.TransIssuDate1 = DateTime.Now;
                    transOutHdrEntity.TransIssuDate2 = DateTime.Now;
                    transOutHdrEntity.TimeIn = DateTime.Now;
                    transOutHdrEntity.InvoiceDate = DateTime.Now;
                    transOutHdrEntity.TransDate = DateTime.Now;

                    await _transOutHdrRepository.AddAsync(transOutHdrEntity);
                    return await _uow.SaveChangeAsync() > 0 ? _mapper.Map<SalesOrderDto>(transOutHdrEntity) : null;
                }
                else
                    return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> CreateCashReceipt(PostCashReceiptDto cashReceiptDto, CashReceiptDto newCashReceipt, double userPrePaid, int language)
        {
            try
            {
                if (userPrePaid == 0)
                {
                    newCashReceipt.FDate = cashReceiptDto.FDate.ToString("yyyy-MM-dd");
                    newCashReceipt.AuditDate = cashReceiptDto.FDate.ToString("yyyy-MM-dd 08:00:00");
                }
                else
                {
                    newCashReceipt.FDate = DateTime.Now.ToString("yyyy-MM-dd");
                    newCashReceipt.AuditDate = DateTime.Now.ToString("yyyy-MM-dd HH':'mm':'ss");
                }

                double PaidValue = await GetOrderPayments(cashReceiptDto.FID);
                if (Convert.ToDouble((cashReceiptDto.NetPrice - PaidValue).ToString("#,##0.00")) >= cashReceiptDto.Value)
                {
                    if (language == Convert.ToInt32(AlnaseejErp.Shared.Enum.Language.En))
                    {
                        newCashReceipt.FNote = "Repayment On Salesorder No " + cashReceiptDto.FID;
                        newCashReceipt.CashReceiptText = "Cash Receipt No : ";
                        newCashReceipt.SalesOrderText = " From Salesorder No : ";
                    }
                    else
                    {
                        newCashReceipt.FNote = "سداد على امر بيع رقم " + cashReceiptDto.FID;
                        newCashReceipt.CashReceiptText = " ســند قبـض نقــدية رقم : ";
                        newCashReceipt.SalesOrderText = " من أمر بيع رقم : ";
                    }

                    newCashReceipt.FID = cashReceiptDto.FID;
                    newCashReceipt.CustomerID = cashReceiptDto.CustomerID;
                    newCashReceipt.CashType = cashReceiptDto.CashType;
                    newCashReceipt.Value = cashReceiptDto.Value;

                    bool result = _sPSalesManagementRepository.CreateCashReceipt(newCashReceipt);
                }
                else
                {
                    // return msg
                }

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> CreateVoucherReceipt(PostVoucherReceiptDto voucherReceiptDto, VoucherReceiptDto newVoucherReceipt, double userPrePaid, int language)
        {
            try
            {
                if (userPrePaid == 0)
                {
                    newVoucherReceipt.FDate = voucherReceiptDto.FDate.ToString("yyyy-MM-dd");
                    newVoucherReceipt.AuditDate = voucherReceiptDto.FDate.ToString("yyyy-MM-dd 08:00:00");
                }
                else
                {
                    newVoucherReceipt.FDate = DateTime.Now.ToString("yyyy-MM-dd");
                    newVoucherReceipt.AuditDate = DateTime.Now.ToString("yyyy-MM-dd HH':'mm':'ss");
                }

                if (_transOutHdrRepository.Count(transOut => transOut.FId == voucherReceiptDto.FID) > 1)
                {
                    // return msg 
                    // error in sales order no.

                    return false;
                }
                else
                {
                    double PaidValue = await GetOrderPayments(voucherReceiptDto.FID);
                    if (PaidValue >= voucherReceiptDto.Value)
                    {
                        if (language == Convert.ToInt32(AlnaseejErp.Shared.Enum.Language.En))
                        {
                            newVoucherReceipt.FNote = "Cancel sales order no : " + voucherReceiptDto.FID;
                        }
                        else
                        {
                            newVoucherReceipt.FNote = "إلغاء أمر بيع رقم : " + voucherReceiptDto.FID;
                        }

                        newVoucherReceipt.FID = voucherReceiptDto.FID;
                        newVoucherReceipt.CustomerID = voucherReceiptDto.CustomerID;
                        newVoucherReceipt.CashType = voucherReceiptDto.CashType;
                        newVoucherReceipt.Value = voucherReceiptDto.Value;

                        bool result = _sPSalesManagementRepository.CreateVoucherReceipt(newVoucherReceipt);
                        return result;
                    }
                    else
                    {
                        // return msg
                        // error in value

                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public IEnumerable<ReturnDtlDto> GetReturns(int salesOrderID)
        {
            var res = _transOutDtlRepository.GetListIncluding(i => i.FItem, x => x.FTransId == salesOrderID);
            return _transOutDtlRepository.GetListIncluding(i => i.FItem, x => x.FTransId == salesOrderID).ProjectTo<ReturnDtlDto>(_mapper.ConfigurationProvider);
        }

        public IEnumerable<ReturnViewDto> GetReturnView(int salesOrderID)
        {
            var res = _transReturnDtlRepository.GetListIncluding(i => i.Item, x => x.Trans.SalesOrderNo == salesOrderID);
            return _transReturnDtlRepository.GetListIncluding(i => i.Item, x => x.Trans.SalesOrderNo == salesOrderID).ProjectTo<ReturnViewDto>(_mapper.ConfigurationProvider);
        }

        public async Task<string> PostReturns(ReturnDto returnobj, UserInfoDTO userInfo)
        {
            try
            {
                double totalQuantity = 0;
                double totalReturnedQuantity = 0;
                double totalReturnCost = 0;
                double totalReturnValue = 0;

                double vatValue = 0;
                double costValue = 0;
                double salesValue = 0;
                double customerValue = 0;
                double discountValue = 0;


                returnobj.Details.ForEach(item =>
                {
                    totalQuantity = totalQuantity + item.FQuantity;
                    totalReturnedQuantity = totalReturnedQuantity + item.QuantityReturned;
                });
                if (totalReturnedQuantity == 0)
                    throw new Exception("برجاء ادخال كمية المرتجع");
                var tranOutHdr = _transOutHdrRepository.Get(x => x.FId == returnobj.SalesOrderID);
                var currentbss = await _sPMainSystemRepository.GetBranchStoreSettingByBranchID((int)userInfo.BranchId);

                var serial = _transReturnHDRRepository.GetList(x => x.ReturnTypeId == 29).OrderByDescending(x => x.FId).Select(x => x.Serial).FirstOrDefault() + 1;
                var invoiceNo = _salesOrdersHdrRepository.Get(x => x.SalesOrderNo == returnobj.SalesOrderID).FInvId;
                var returnHdr = new TblTransReturnHdr()
                {
                    Serial = serial,
                    BranchId = userInfo.BranchId.GetValueOrDefault(),
                    StoreIn = currentbss.ReadyStoreID,
                    SubStoreIn = currentbss.ReadySubStoreID,
                    ReturnTypeId = 29,
                    TransDate = returnobj.Date,
                    CashId = currentbss.CashID,
                    CustomerId = returnobj.CustomerID,
                    Description = returnobj.Description,
                    SalesInvoiceNo = returnobj.SalesOrderID,
                    SalesOrderInvoiceNo = invoiceNo,
                    UserId = userInfo.Userid
                };
                returnHdr = _transReturnHDRRepository.Add(returnHdr);

                returnobj.Details.ForEach(item =>
                {
                    if (item.QuantityReturned > 0)
                    {
                        if (item.Returnquantity <= item.FQuantity - item.QuantityReturned)
                        {
                            _transReturnDtlRepository.Add(new TblTransReturnDtl()
                            {
                                TransId = returnHdr.FId,
                                ItemId = item.FItemId,
                                UnitId = item.FUnitId,
                                FeatureId = 0,
                                Quantity = (float)item.Returnquantity,
                                Price = item.FPrice,
                                CostRate = (float)item.CostValue / item.FQuantity
                            });
                            var transOutDtls = _transOutDtlRepository.GetList(x => x.BomSerial == item.BomSerial).ToList();
                            transOutDtls.ForEach(dtl =>
                            {
                                dtl.QuantityReturned = (float)(dtl.QuantityReturned + item.Returnquantity);
                                _transOutDtlRepository.Update(dtl);
                            });
                            var itemsStores = _itemsStoresRepository.GetList(x => x.FItemId == item.FItemId && x.FStoreId == currentbss.ReadyStoreID && x.FSubStoreId == currentbss.ReadySubStoreID && x.FBranchId == userInfo.BranchId && x.FeatureId == 0).ToList();
                            if (itemsStores.Count > 0)
                                _itemsStoresRepository.Add(new TblItemsStore()
                                {
                                    FBranchId = userInfo.BranchId,
                                    FStoreId = currentbss.ReadyStoreID,
                                    FSubStoreId = currentbss.ReadySubStoreID,
                                    FItemId = item.FItemId,
                                    FQuantity = (float)item.Returnquantity,
                                    FeatureId = 0
                                });
                            else
                            {
                                itemsStores.ForEach(i =>
                                {
                                    i.FQuantity = (float)item.Returnquantity;
                                    _itemsStoresRepository.Update(i);
                                });
                            }
                        }
                        else
                            throw new Exception("الكميه المرتجعة غير صحيحه للصنف رقم :" + item.FItemId);

                    }
                });
                var note = "مرتجع فاتورة مبيعات رقم : " + tranOutHdr.FId + " لفاتورة أمر بيع رقم : " + returnobj.SalesOrderID;

                //tblJournalHdr
                var journalhdr = _journalHdrRepository.Add(new TblJournalHdr()
                {
                    TransactionTypeId = 12,
                    Serial = _journalHdrRepository.GetList(x => x.TransactionTypeId == 12).Select(x => x.Serial).OrderByDescending(x => x).FirstOrDefault() + 1,
                    FEntryId = tranOutHdr.FId.ToString(),
                    FEntryDate = returnobj.Date,
                    FJournalType = 1,
                    FCompId = 1,
                    FBranchId = userInfo.BranchId.GetValueOrDefault(),
                    FAccSystem = 1,
                    FNotes = note,
                    FSaverMan = userInfo.Userid,
                    Manual = false
                });
                returnHdr.Posted = true;
                _transReturnHDRRepository.Update(returnHdr);


                if (tranOutHdr.DiscValue == 0)
                {
                    customerValue = totalReturnValue;
                    salesValue = totalReturnValue * 100 / (100 + tranOutHdr.TaxPercent);
                    vatValue = totalReturnValue * tranOutHdr.TaxPercent / (100 + tranOutHdr.TaxPercent);
                    costValue = totalReturnCost;
                }
                else if (tranOutHdr.DiscValue > 0)
                {
                    double ItemDiscount = tranOutHdr.DiscValue / totalQuantity;
                    salesValue = totalReturnValue * 100 / (100 + tranOutHdr.TaxPercent);
                    discountValue = ItemDiscount * totalReturnedQuantity;
                    vatValue = (salesValue - discountValue) * tranOutHdr.TaxPercent / 100;
                    customerValue = salesValue - discountValue + vatValue;
                    costValue = totalReturnCost;
                }
                var journalDtl = new TblJournalDtl()
                {
                    FId = 1,
                    FJournalId = journalhdr.FId,
                    //FAccountId = Currentbss.ReturnAccountID,
                    FSubAcc = "",
                    FDocId = "مرتجع فاتورة مبيعات رقم : " + "' + CONVERT(nvarchar(100), @MaxHdrID) + '" + " لفاتورة أمر بيع رقم : " + returnobj.SalesOrderID,
                    FDocDate = returnobj.Date,
                    FDeptLoc = (decimal)salesValue,
                    FCrdtLoc = 0,
                    FDeptFrgn = 0,
                    FCrdtFrgn = 0,
                    FCurrencyId = _currencyRepository.Get(x => x.FCurStatus == true).FCurCode,
                    Cc = 0,
                    Cc2 = 0,
                    FRate = 1,
                    Documented = true
                };

                if (tranOutHdr.DiscValue == 0)
                {

                    _journalDtlRepository.Add(journalDtl); // (Return Custom Sales Account)

                    journalDtl.FId = 2;
                    journalDtl.FAccountId = currentbss.VATAccountID;
                    journalDtl.FDeptLoc = (decimal)vatValue;
                    _journalDtlRepository.Add(journalDtl); // (Sales VAT Account)

                    journalDtl.FId = 3;
                    journalDtl.FAccountId = currentbss.CustomerAccountID;
                    journalDtl.FDeptLoc = 0;
                    journalDtl.FCrdtLoc = (decimal)customerValue;
                    _journalDtlRepository.Add(journalDtl); // (Customer Account)

                    journalDtl.FId = 4;
                    journalDtl.FAccountId = long.Parse(currentbss.ReadyStoreAccount);
                    journalDtl.FDeptLoc = (decimal)costValue;
                    journalDtl.FCrdtLoc = 0;
                    _journalDtlRepository.Add(journalDtl); // (Store Account)

                    journalDtl.FId = 5;
                    journalDtl.FAccountId = currentbss.CostCenterID;
                    journalDtl.FDeptLoc = 0;
                    journalDtl.FCrdtLoc = (decimal)costValue;
                    _journalDtlRepository.Add(journalDtl); //(Sales Cost Account)

                    journalDtl.FId = 6;
                    journalDtl.FAccountId = currentbss.CustomerAccountID;
                    journalDtl.FDeptLoc = (decimal)customerValue;
                    journalDtl.FCrdtLoc = 0;
                    _journalDtlRepository.Add(journalDtl); //(Customer Account)

                    journalDtl.FId = 7;
                    journalDtl.FAccountId = long.Parse(currentbss.PayAccount);
                    journalDtl.FDeptLoc = 0;
                    journalDtl.FCrdtLoc = (decimal)customerValue;
                    _journalDtlRepository.Add(journalDtl); //(Customer Account)

                }
                else if (tranOutHdr.DiscValue > 0)
                {
                    journalDtl.FId = 1;
                    journalDtl.FAccountId = currentbss.SalesAccountID;
                    journalDtl.FDeptLoc = (decimal)salesValue;
                    journalDtl.FCrdtLoc = 0;
                    _journalDtlRepository.Add(journalDtl); //Return Custom Sales Account

                    journalDtl.FId = 2;
                    journalDtl.FAccountId = currentbss.VATAccountID;
                    journalDtl.FDeptLoc = (decimal)vatValue;
                    _journalDtlRepository.Add(journalDtl); //Sales VAT Account

                    journalDtl.FId = 3;
                    journalDtl.FAccountId = currentbss.CustomerAccountID;
                    journalDtl.FDeptLoc = 0;
                    journalDtl.FCrdtLoc = (decimal)customerValue;
                    _journalDtlRepository.Add(journalDtl); //Customer Account

                    journalDtl.FId = 4;
                    journalDtl.FAccountId = currentbss.DiscountAccountID;
                    journalDtl.FDeptLoc = 0;
                    journalDtl.FCrdtLoc = (decimal)discountValue;
                    _journalDtlRepository.Add(journalDtl); //Discount Account

                    journalDtl.FId = 5;
                    journalDtl.FAccountId = long.Parse(currentbss.ReadyStoreAccount);
                    journalDtl.FDeptLoc = (decimal)costValue;
                    journalDtl.FCrdtLoc = 0;
                    _journalDtlRepository.Add(journalDtl); //Store Account

                    journalDtl.FId = 6;
                    journalDtl.FAccountId = currentbss.CostCenterID;
                    journalDtl.FDeptLoc = 0;
                    journalDtl.FCrdtLoc = (decimal)costValue;
                    _journalDtlRepository.Add(journalDtl); //Sales Cost Account

                    journalDtl.FId = 7;
                    journalDtl.FAccountId = currentbss.CustomerAccountID;
                    journalDtl.FDeptLoc = (decimal)customerValue;
                    journalDtl.FCrdtLoc = 0;
                    _journalDtlRepository.Add(journalDtl); //Customer Account

                    journalDtl.FId = 8;
                    journalDtl.FAccountId = long.Parse(currentbss.PayAccount);
                    journalDtl.FDeptLoc = 0;
                    journalDtl.FCrdtLoc = (decimal)customerValue;
                    _journalDtlRepository.Add(journalDtl); //CashBox Account

                }

                string Note = "";
                string CashReceipt = "";
                string SalesOrder = "";
                decimal PaymentValue = (decimal)customerValue;
                note = "سند صرف نقدية لمرتجع امر بيع رقم : " + returnobj.SalesOrderID;

                _cashTransRepository.Add(new TblCashTran()
                {
                    Receiver = _customerRepository.Get(x => x.FId == tranOutHdr.FCustId).FName,
                    FBranchId = userInfo.BranchId.GetValueOrDefault(),
                    FCashId = currentbss.CashID,
                    FCurId = 1,
                    FValue = PaymentValue,
                    FRate = 1,
                    FLocalValue = PaymentValue,
                    FDate = GetDate().Date,
                    FNote = note,
                    FType = 2,
                    Serial = _cashTransRepository.GetList(x => x.FType == 2).Select(x => x.Serial).Max() + 1,
                    Gl = true,
                    Cc = false,
                    Acc1 = long.Parse(currentbss.PayAccount),
                    Acc2 = currentbss.CustomerAccountID,
                    GlType = 1,
                    CostCenterId = 0,
                    SubType = 1,
                    CustId = tranOutHdr.FCustId,
                    FBillNo = returnobj.SalesOrderID.ToString(),
                    JournalId = journalhdr.FId
                });
                var cash = _cashRepository.Get(x => x.FId == currentbss.CashID);
                cash.FCurBlnc = cash.FCurBlnc - (float)PaymentValue;
                _cashRepository.Update(cash);
                _arApPrePaidRepository.Add(new ArApPrePaid()
                {
                    FDate = GetDate(),
                    CustId = returnobj.CustomerID,
                    Val = (double)PaymentValue,
                    FCurCode = 1,
                    Type = 2,
                    Posted = true,
                    Notes = note,
                    PayType = 2,
                    BranchId = currentbss.fBranchID,
                    CashId = currentbss.CashID,
                    Rate = 1,
                    SalesManId = userInfo.Userid,
                    FDueDate = DateTime.Now,
                    ManSalesOrder = returnobj.SalesOrderID,
                    AuditDate = GetDate(),
                    JournalId = journalhdr.FId
                });
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

            DateTime GetDate()
            {
                DateTime time = DateTime.Now;
                int hour = time.Hour;

                if (hour >= 0 && hour < 7)
                {
                    DateTime datefrom = DateTime.Today.AddDays(-1);
                    string fromdate = datefrom.ToString("yyyy-MM-dd 11:30:00");

                    return DateTime.ParseExact(fromdate, "yyyy-MM-dd HH:mm:ss", null);

                }
                else
                {
                    DateTime datefrom = DateTime.Today.AddDays(0);
                    string fromdate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");

                    return DateTime.ParseExact(fromdate, "yyyy-MM-dd HH:mm:ss.fff", null);
                }

            }
        }

        public async Task<string> DeliveredToCustomer(DeliverToCustomerDto dto, UserInfoDTO userInfo)
        {

            if (userInfo != null)
            {


                if (userInfo.BranchId != 0)
                {
                    var finishedBranchesID = _productionSettingRepository.GetList(x => x.IsDeleted == false).Select(x => x.StoreFinish).ToList();

                    int companyType = _companyRepository.Get(x => x.Id == 1)?.CompanyType ?? 0;
                    if (companyType == 1000)
                    {

                        try
                        {
                            await AddSalesOrderHdrValue(dto, companyType, finishedBranchesID, userInfo);
                            return "تم ترحيل البيانات بنجاح";
                        }
                        catch (Exception ex)
                        {
                            return "لم يتم ترحيل البيانات بنجاح";
                        }

                    }
                    else
                    {
                        int statusID = _transferHdrRepository.Get(x => x.TypeId == 63 && finishedBranchesID.Contains(x.FStoreOut) && x.ToBranch == userInfo.BranchId && x.FPosted == true && x.SalesOrderNo == dto.SalesOrderID).StatusId;
                        if (statusID == 3)
                        {

                            try
                            {
                                await AddSalesOrderHdrValue(dto, companyType, finishedBranchesID, userInfo);
                                return "تم ترحيل البيانات بنجاح";
                            }
                            catch (Exception ex)
                            {
                                return "لم يتم ترحيل البيانات بنجاح";
                            }


                        }
                        else return "";
                    }

                }
                else
                    return "لم يتم ترحيل البيانات بنجاح";


            }
            else return "لم يتم ترحيل البيانات بنجاح";

        }

        private async Task AddSalesOrderHdrValue(DeliverToCustomerDto dto, int companyType, List<int?> finishedBranchesID, UserInfoDTO userInfo)
        {
            string sqlinsert = string.Empty;

            sqlinsert += " DECLARE  @journalmaxhdr int ";
            sqlinsert += " Select @journalmaxhdr=ISNULL(max(fid),0) from tblJournalHdr  WITH (nolock) ";

            //string transidstart2;
            //int transidstart, leftlen, x1, JournalID = 0;
            Double costitem = 0;
            int Result = 0;

            var lisTransOutHDRs = new List<TransOutHdrSummaryDto>();
            if (companyType == 1000)
            {
                var salesOrderdrIDs = _salesOrdersHdrRepository.GetAll().Select(x => x.SalesOrderNo).ToList();
                lisTransOutHDRs = _transOutHdrRepository.GetList(x => x.FId == dto.SalesOrderID && x.FType == 77 && x.FPosted == true && salesOrderdrIDs.Contains((int)x.FId))
                    .Select(x => new TransOutHdrSummaryDto() { Id = (int)x.FId, BranchId = x.FBranchId }).ToList();
            }
            else
            {
                var transferHdrIDs = _transferHdrRepository.GetList(x => x.TypeId == 63 && finishedBranchesID.Contains(x.FStoreOut) && x.StatusId == 3 && x.FPosted == true).Select(x => x.SalesOrderNo).ToList();
                var salesOrderdrIDs = _salesOrdersHdrRepository.GetAll().Select(x => x.SalesOrderNo).ToList();

                lisTransOutHDRs = _transOutHdrRepository.GetList(x => x.FType == 77 && x.FPosted == true && transferHdrIDs.Contains((int)x.FId) && salesOrderdrIDs.Contains((int)x.FId) && x.ManStatusId > 2).Select(x => new TransOutHdrSummaryDto() { Id = (int)x.FId, BranchId = x.FBranchId }).ToList();

            }

            if (lisTransOutHDRs.Count() > 0)
            {
                List<TransOutHdrDTlDto> lisTransOutHDR = new List<TransOutHdrDTlDto>();

                if (companyType == 1000)
                {
                    lisTransOutHDR = _transOutHdrRepository.GetListIncluding(i => i.TblTransOutDtls, x => x.FId == dto.SalesOrderID).ProjectTo<TransOutHdrDTlDto>(_mapper.ConfigurationProvider).ToList();
                }
                else
                {
                    lisTransOutHDR = _transOutHdrRepository.GetListIncluding(i => i.TblTransOutDtls, x => x.FId == dto.SalesOrderID).ProjectTo<TransOutHdrDTlDto>(_mapper.ConfigurationProvider).ToList();
                }

                Double transway1 = 0;
                TblSalesOrderHdr AddSalesOrderHdr = new TblSalesOrderHdr();
                var currentbss = await _sPMainSystemRepository.GetBranchStoreSettingByBranchID((int)userInfo.BranchId);

                // transway1 = Convert.ToDouble(new MgateCMS.BLL.Sales.tblSalesOrderHdrBL().NewID());
                var firstTransOuthdr = lisTransOutHDR.FirstOrDefault() ?? new TransOutHdrDTlDto();
                firstTransOuthdr.Brantrans = _transferHdrRepository.Get(x => x.TypeId == 63 && finishedBranchesID.Contains(x.FStoreOut) && x.SalesOrderNo == firstTransOuthdr.FId).ToBranch;
                firstTransOuthdr.Val = _arApPrePaidRepository.GetList(x => x.ManSalesOrder == firstTransOuthdr.FId).Sum(x => x.Val);
                AddSalesOrderHdr.FInvId = Convert.ToInt32(transway1);
                AddSalesOrderHdr.FCustomerId = firstTransOuthdr.FCustId;
                AddSalesOrderHdr.FUserId = userInfo.Kadiid.GetValueOrDefault();
                AddSalesOrderHdr.FDiscount = firstTransOuthdr.DiscPercent;
                AddSalesOrderHdr.FTotal = firstTransOuthdr.fTotal;
                AddSalesOrderHdr.FInvValue = firstTransOuthdr.FInvValue;
                AddSalesOrderHdr.FInvRemain = (decimal)firstTransOuthdr.FInvValue;
                AddSalesOrderHdr.FDescription = "امر بيع رقم  " + dto.SalesOrderID;
                AddSalesOrderHdr.FBranchId = Convert.ToInt32(firstTransOuthdr.Brantrans);
                AddSalesOrderHdr.FPlayer = firstTransOuthdr.AgentId;
                AddSalesOrderHdr.Credit = true;
                AddSalesOrderHdr.FType = 29;
                AddSalesOrderHdr.FStoreId = Convert.ToInt32(currentbss.CustomStoreID);
                AddSalesOrderHdr.FSubStoreId = Convert.ToInt32(currentbss.CustomSubStoreID);
                AddSalesOrderHdr.FDiscVal = firstTransOuthdr.DiscValue;
                AddSalesOrderHdr.CostCenterId = Convert.ToInt32(currentbss.CostCenterID);
                AddSalesOrderHdr.Currency = 1;
                AddSalesOrderHdr.Rate = 1;
                AddSalesOrderHdr.SalesOrderNo = dto.SalesOrderID;
                AddSalesOrderHdr.CashId = Convert.ToInt32(currentbss.CashID);
                AddSalesOrderHdr.FValue = (float)firstTransOuthdr.Val;
                AddSalesOrderHdr.FDate = DateOperation.lomardatetime;

                _salesOrdersHdrRepository.Add(AddSalesOrderHdr);
                var updateTransoutHdr = _transOutHdrRepository.Get(x => x.FId == dto.SalesOrderID);
                updateTransoutHdr.StatusId = 3;
                updateTransoutHdr.ManStatusId = 4;
                _transOutHdrRepository.Update(updateTransoutHdr);
                List<TransOutDtlSUMDto> ListTransOutDTL = _transOutDtlRepository.GetList(x => x.FTransId == dto.SalesOrderID).GroupBy(x => new { x.FItemId, x.FUnitId, x.FRate, x.ModelId, x.FPrice, x.Repairmainprice, x.BomSerial })
                        .Select(x => new TransOutDtlSUMDto()
                        {
                            BomSerial = x.Key.BomSerial,
                            Price = x.Key.Repairmainprice == 0 ? x.Key.Repairmainprice : x.Key.FPrice,
                            ItemID = x.Key.FItemId,
                            ModelID = x.Key.ModelId,
                            Quantity = x.Sum(i => i.FQuantity),
                            Rate = x.Key.FRate,
                            UnitID = x.Key.FUnitId
                        }).ToList();

                double CostRateTotal = 0;
                double CostRateSumTotal = 0;
                double OverHeadCostTotal = 0;

                ListTransOutDTL.ForEach(obj =>
                {
                    double CostRate = 0;
                    double ItemCostValue = 0;
                    double OverHeadCost = _manItemProductionCostRepostiory.GetList(x => x.ModelId == obj.ModelID).Sum(x => x.FValue);
                    List<TblTransOutBom> objBom = _transOutBomRepository.GetList(x => x.BomSerial == obj.BomSerial).ToList();

                    if (objBom.Count > 0)
                    {
                        CostRate = (float)objBom.Sum(S => (S.FQuantity.GetValueOrDefault() * (decimal)S.CostValue));
                    }

                    CostRate = CostRate / obj.Quantity;
                    ItemCostValue = CostRate + OverHeadCost;

                    CostRateTotal += (CostRate * obj.Quantity);
                    OverHeadCostTotal += (OverHeadCost * obj.Quantity);

                    //Double costfrom = 0;
                    //Double costfromins = 0;
                    //tblCostBLL objCostBLL = new tblCostBLL();
                    //List<tblCost> listtblCost = objCostBLL.GettblCostByfCostRate(obj.ItemID, Convert.ToDouble(currentbss.CustomStoreID));



                    TblSalesOrderDtlgl AddSalesOrderDTLGL = new TblSalesOrderDtlgl();
                    AddSalesOrderDTLGL.FInvId = Convert.ToInt32(transway1);
                    AddSalesOrderDTLGL.ModelId = obj.ModelID;
                    AddSalesOrderDTLGL.FItemCode = Convert.ToInt64(obj.ItemID);
                    AddSalesOrderDTLGL.FUnitId = obj.UnitID;
                    AddSalesOrderDTLGL.FQuantity = (float)obj.Quantity;
                    AddSalesOrderDTLGL.FRest = (float)obj.Quantity;
                    AddSalesOrderDTLGL.FPrice = (decimal)obj.Price;
                    AddSalesOrderDTLGL.FRate = (decimal)obj.Rate;
                    AddSalesOrderDTLGL.CostRate = (float)CostRateTotal;
                    AddSalesOrderDTLGL.LastCostRate = (float)CostRateTotal;
                    _salesOrdersDtlRepository.Add(AddSalesOrderDTLGL);
                    var updateTransOutDtlObj = _transOutDtlRepository.Get(x => x.FTransId == dto.SalesOrderID && x.FItemId == obj.ItemID);
                    updateTransOutDtlObj.Previous = (float)(updateTransOutDtlObj.Previous + obj.Quantity);
                    _transOutDtlRepository.Update(updateTransOutDtlObj);


                    var storeQuantity = _itemsStoresRepository.GetList(x => x.FItemId == obj.ItemID && x.FStoreId == currentbss.CustomStoreID).Sum(x => x.FQuantity);

                    TblCost ADDcost = new TblCost();
                    ADDcost.FItemId = Convert.ToInt64(obj.ItemID);
                    ADDcost.FCostRate = (float)CostRateTotal;
                    ADDcost.FQuantity = (float)(storeQuantity - obj.Quantity);
                    ADDcost.FUserId = userInfo.Kadiid.GetValueOrDefault();
                    ADDcost.FActive = true;
                    ADDcost.FBranchId = Convert.ToInt32(currentbss.fBranchID);
                    ADDcost.TypeId = 29;
                    ADDcost.StoreId = Convert.ToInt32(currentbss.CustomStoreID);
                    var costUpdateObj = _costRepository.Get(x => x.FItemId == obj.ItemID && x.FBranchId == currentbss.fBranchID && x.StoreId == currentbss.CustomStoreID && x.FActive);
                    costUpdateObj.FActive = false;
                    costitem = costitem + (CostRateTotal * Convert.ToDouble(obj.Quantity));
                    _costRepository.Add(new TblCost()
                    {
                        FItemId = Convert.ToInt64(obj.ItemID),
                        FCostRate = (float)CostRateTotal,
                        FQuantity = (float)(storeQuantity - obj.Quantity),
                        FUserId = userInfo.Kadiid.GetValueOrDefault(),
                        FActive = true,
                        FBranchId = currentbss.fBranchID,
                        TypeId = 29,
                        StoreId = currentbss.CustomStoreID
                    });
                });

                CostRateSumTotal = CostRateTotal + OverHeadCostTotal;

                sqlinsert += " Update tblSalesOrderHdr set fTransed = 1 Where fInvID = " + transway1 + " ";
                var salesOrderObjHdr = _salesOrdersHdrRepository.Get(x => x.FInvId == transway1);
                salesOrderObjHdr.FTransed = true;
                _salesOrdersHdrRepository.Update(salesOrderObjHdr);

                string Usercode = _storeRepository.Get(x => x.FId == dto.SalesOrderID && x.UserCode != "0").UserCode;

                //tblJournalHdrBLL objJournalHdrBLL = new tblJournalHdrBLL();
                TblJournalHdr objJournalHdr = new TblJournalHdr();
                objJournalHdr.FEntryId = "فاتوره من أمر بيع" + dto.SalesOrderID;
                objJournalHdr.FEntryDate = DateOperation.lomardatetime;
                objJournalHdr.FJournalType = 1;
                objJournalHdr.FCompId = 1;
                objJournalHdr.FBranchId = Convert.ToInt32(currentbss.fBranchID);
                objJournalHdr.FNotes = "فاتوره من أمر بيع" + transway1;
                objJournalHdr.FSaverMan = userInfo.Kadiid.GetValueOrDefault();
                objJournalHdr.FTotalD = (decimal)costitem + lisTransOutHDR[0].fTotal;
                objJournalHdr.FTotalC = (decimal)costitem + lisTransOutHDR[0].fTotal;
                objJournalHdr.FAccSystem = 2;
                objJournalHdr.FSaveDate = DateOperation.lomardatetime;
                objJournalHdr.FEditDate = DateOperation.lomardatetime;
                objJournalHdr.FOkDate = DateOperation.lomardatetime;
                objJournalHdr.FOkMan = 0;
                objJournalHdr.FOk = false;
                objJournalHdr.FDeleted = false;
                objJournalHdr.LomarRp = false;
                objJournalHdr.Manual = false;


                string JournalNotes = "فاتورة نقدية رقم : " + transway1 + " من أمر بيع رقم : " + dto.SalesOrderID;

                double JournalValue = 0;
                JournalValue = costitem + (double)lisTransOutHDR[0].fTotal;

                var journalHdrObj = _journalHdrRepository.Add(new TblJournalHdr()
                {
                    TransactionTypeId = 5,
                    Serial = _journalHdrRepository.Get(x => x.TransactionTypeId == 5).Serial + 1,
                    FEntryId = transway1.ToString(),
                    FEntryDate = DateOperation.lomardatetime,
                    FJournalType = 1,
                    FCompId = 1,
                    FBranchId = currentbss.fBranchID,
                    FNotes = JournalNotes,
                    FSaveDate = DateOperation.lomardatetime,
                    FSaverMan = userInfo.Userid,
                    FEditDate = DateOperation.lomardatetime,
                    FEditorMan = 0,
                    FOkDate = DateOperation.lomardatetime,
                    FOkMan = 0,
                    FTotalD = (decimal)JournalValue,
                    FTotalC = (decimal)JournalValue,
                    FOk = false,
                    FDeleted = false,
                    FAccSystem = 2,
                    LomarRp = false,
                    Manual = false
                });
                var journaldtlObj = new TblJournalDtl()
                {
                    FId = 1,
                    FJournalId = journalHdrObj.FId,
                    FAccountId = currentbss.CustomerAccountID,
                    FSubAcc = 0.ToString(),
                    FDocId = JournalNotes,
                    FDocDate = DateOperation.lomardatetime,
                    FDeptLoc = dto.Netprice,
                    FCrdtLoc = 0,
                    FDeptFrgn = 0,
                    FCrdtFrgn = 0,
                    FCurrencyId = 1,
                    FRate = 1,
                    CostCenterId = 0,
                    Cc2 = 0,
                    Documented = false,

                };
                if (lisTransOutHDR[0].DiscValue == 0)
                {

                    _journalDtlRepository.Add(journaldtlObj);

                    journaldtlObj.FId = 2;
                    journaldtlObj.FAccountId = currentbss.SalesAccountID;
                    journaldtlObj.CostCenterId = currentbss.CostCenterID;
                    journaldtlObj.FDeptLoc = 0;
                    journaldtlObj.FCrdtLoc = dto.OriginalValue;
                    _journalDtlRepository.Add(journaldtlObj);

                    journaldtlObj.FId = 3;
                    journaldtlObj.FDeptLoc = 0;
                    journaldtlObj.FCrdtLoc = dto.VATValue;
                    journaldtlObj.FAccountId = currentbss.VATAccountID;
                    journaldtlObj.CostCenterId = 0;
                    _journalDtlRepository.Add(journaldtlObj);

                    journaldtlObj.FId = 4;
                    journaldtlObj.FDeptLoc = (decimal)CostRateSumTotal;
                    journaldtlObj.FCrdtLoc = 0;
                    journaldtlObj.FAccountId = currentbss.VATAccountID;
                    journaldtlObj.CostCenterId = currentbss.CostCenterID;
                    _journalDtlRepository.Add(journaldtlObj);

                    journaldtlObj.FId = 5;
                    journaldtlObj.FDeptLoc = 0;
                    journaldtlObj.FCrdtLoc = (decimal)CostRateSumTotal;
                    journaldtlObj.FAccountId = long.Parse(Usercode);
                    journaldtlObj.CostCenterId = 0;
                    _journalDtlRepository.Add(journaldtlObj);
                }
                else
                {


                    _journalDtlRepository.Add(journaldtlObj);


                    journaldtlObj.FId = 2;
                    journaldtlObj.FAccountId = currentbss.DiscountAccountID;
                    journaldtlObj.CostCenterId = currentbss.CostCenterID;
                    journaldtlObj.FDeptLoc = (decimal)lisTransOutHDR[0].DiscValue;
                    journaldtlObj.FCrdtLoc = 0;
                    _journalDtlRepository.Add(journaldtlObj);


                    journaldtlObj.FId = 3;
                    journaldtlObj.FDeptLoc = 0;
                    journaldtlObj.FCrdtLoc = dto.OriginalValue;
                    journaldtlObj.FAccountId = currentbss.SalesAccountID;
                    journaldtlObj.CostCenterId = currentbss.CostCenterID;
                    _journalDtlRepository.Add(journaldtlObj);

                    journaldtlObj.FId = 4;
                    journaldtlObj.FDeptLoc = 0;
                    journaldtlObj.FCrdtLoc = dto.VATValue;
                    journaldtlObj.FAccountId = currentbss.VATAccountID;
                    journaldtlObj.CostCenterId = 0;
                    _journalDtlRepository.Add(journaldtlObj);

                    journaldtlObj.FId = 5;
                    journaldtlObj.FDeptLoc = (decimal)CostRateSumTotal;
                    journaldtlObj.FCrdtLoc = dto.VATValue;
                    journaldtlObj.FAccountId = currentbss.CostCenterID;
                    journaldtlObj.CostCenterId = currentbss.CostCenterID;
                    _journalDtlRepository.Add(journaldtlObj);

                    journaldtlObj.FId = 6;
                    journaldtlObj.FDeptLoc = 0;
                    journaldtlObj.FCrdtLoc = (decimal)CostRateSumTotal;
                    journaldtlObj.FAccountId = long.Parse(Usercode);
                    journaldtlObj.CostCenterId = 0;
                    _journalDtlRepository.Add(journaldtlObj);

                }

                var salesOrderUpdateObj = _salesOrdersHdrRepository.Get(x => x.FInvId == transway1);
                salesOrderUpdateObj.JournalId = journalHdrObj.FId;
                _salesOrdersHdrRepository.Update(salesOrderUpdateObj);

                var transOtdtls = _transOutDtlRepository.GetList(x => x.FTransId == dto.SalesOrderID).Select(x => new { x.FItemId, x.FabricId }).ToList();
                var modelPoints = _itemRepository.GetList(x => transOtdtls.Select(i => i.FItemId).Contains(x.FId)).Sum(x => x.FHighPoint);

                var fabricPoints = _itemRepository.GetList(x => transOtdtls.Select(i => i.FabricId).Contains(x.FId)).Sum(x => x.FHighPoint);

                var customerupdateObj = _customerRepository.Get(x => x.FId == dto.CustomerID);
                customerupdateObj.CommPercent = (customerupdateObj.CommPercent + modelPoints + fabricPoints).GetValueOrDefault();
                _customerRepository.Update(customerupdateObj);
            }

        }

        public async Task<bool> Delete(int language, long salesOrderId, int branchId, int userId)
        {
            try
            {
                string Note = "Cancel Salesorder No " + salesOrderId;
                string CashReceiptText = "Cash Repayment No : ";
                string SalesOrderText = " For Salesorder No : ";
                if (language == Convert.ToInt32(AlnaseejErp.Shared.Enum.Language.Ar))
                {
                    Note = "إلغاء أمر بيع رقم " + salesOrderId;
                    CashReceiptText = " ســند صرف نقــدية رقم : ";
                    SalesOrderText = " الى أمر بيع رقم : ";
                }

                var branchStoreSetting = await _sPMainSystemRepository.GetBranchStoreSettingByBranchID(branchId);
                if (branchStoreSetting != null)
                    return _sPSalesManagementRepository.DeleteSalesOrder(salesOrderId, branchId, branchStoreSetting.CashID, Note, branchStoreSetting.PayAccount, branchStoreSetting.CustomerAccountID, userId, CashReceiptText, SalesOrderText);

                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> Invoice(UserInfoDTO userData)
        {
            try
            {
                var companyType = (await _companyRepository.GetAllAsync()).FirstOrDefault().CompanyType;
                if (companyType == 1000)
                {

                }
                else
                {

                }

                return true;
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}


using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Core.Services.InventoryManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.InventoryManagement;
using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.DTOs.InventoryManagement.TransIN;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Shared.Helpers;
using AlnaseejErp.Shared.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using AlnaseejErp.Domain.Abstraction.MainSystem;

namespace AlnaseejErp.Core.Services.InventoryManagement
{
    public class TransINServices : ITransINServices
    {
        private readonly ITransInHdrRepository _transINRepository;
        private readonly ITransInHdlRepository _transInDtlRepository;
        private readonly ICostRepository _costRepository;
        private readonly ISPInventoryManagementRepository _sPInventoryManagementRepository;
        private readonly IUnitsConversionRepository _unitsConversionRepository;
        private readonly ITransferServices _transferServices;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IPurchasePriceRepository _purchasePriceRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly IBranchesRepository _branchRepository;
        private readonly ISupplierRepository _supplierRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public TransINServices(ITransInHdrRepository transInHdrRepository
            , ITransInHdlRepository transInDtlRepository
            , ISPInventoryManagementRepository sPInventoryManagementRepository
            , ICostRepository costRepository
            , IPurchasePriceRepository purchasePriceRepository
            , IInvoiceRepository invoiceRepository
            , IUnitsConversionRepository unitsConversionRepository
            , ITransferServices transferServices
            , IStoreRepository storeRepository
            , IBranchesRepository branchRepository
            , ISupplierRepository supplierRepository
            , IMapper mapper, IUnitOfWork uow)
        {
            _transINRepository = transInHdrRepository;
            _transInDtlRepository = transInDtlRepository;
            _sPInventoryManagementRepository = sPInventoryManagementRepository;
            _costRepository = costRepository;
            _purchasePriceRepository = purchasePriceRepository;
            _invoiceRepository = invoiceRepository;
            _unitsConversionRepository = unitsConversionRepository;
            _transferServices = transferServices;
            _storeRepository = storeRepository;
            _branchRepository = branchRepository;
            _supplierRepository = supplierRepository;
            _mapper = mapper;
            _uow = uow;
        }

        #region Utilities 
        private void SetDtls(ref TblTransInHdr entityHdr, List<TransInDtlUpdateDto> transInDtlDtos, int type)
        {
            foreach (var Dtlitem in transInDtlDtos)
            {

                decimal conversionRate = 1;
                var entityDtl = _mapper.Map<TblTransInDtl>(Dtlitem);
                var unit = _unitsConversionRepository.Get(u => u.MeasurementUnitFrom == Dtlitem.FUnitId);
                if (unit != null)
                    conversionRate = unit.ConversionRate;
                if (type == 0 || ((type == 32 || type == 35) &&
                    (entityHdr.StatusId == 1 || entityHdr.StatusId == 2 || entityHdr.StatusId == 3)))
                {
                    if (Dtlitem.FItemId != 0)
                    {
                        float Quantity = 0;
                        float Price = 0;
                        float DiscPerc = 0;
                        float DiscValue = 0;
                        float Total = 0;
                        if (conversionRate > 0 && Dtlitem.FQuantity > 0)
                        {
                            Quantity = Dtlitem.FQuantity * (float)conversionRate;
                            Price = Dtlitem.FQuantity * (float)Dtlitem.FPrice / Quantity;
                        }
                        else if (conversionRate == 0)
                        {
                            Quantity = Dtlitem.FQuantity;
                            Price = (float)Dtlitem.FPrice;
                        }

                        if (type == 32 || type == 35)
                        {
                            Total = Quantity * Price;

                            if (Dtlitem.FDisc > 0)
                            {
                                DiscPerc = Dtlitem.FDisc;
                                DiscValue = Total * DiscPerc / 100;
                            }
                            else if (Dtlitem.FDiscValue > 0 && Total > 0)
                            {
                                DiscValue = Dtlitem.FDiscValue;
                                DiscPerc = DiscValue * 100 / Total;
                            }

                            entityDtl.FDisc = DiscPerc;
                            entityDtl.FDiscValue = DiscValue;
                        }

                        entityDtl.FQuantity = (float)Quantity;
                        entityDtl.FPrice = (decimal)Price;
                        entityDtl.Total = Total;

                    }
                    else
                    {
                        //TODO : Log Error 
                        throw new BusinessException(StatusCodes.Status400BadRequest,"Please Select Item First", "يرجى تحديد العنصر أولاً");
                    }
                }
                else
                {
                    //TODO : Log Error 
                    throw new BusinessException(StatusCodes.Status400BadRequest,"Please Select Price Type First", "يرجى تحديد نوع السعر أولاً");
                }
                entityDtl.FRate = 1; // cos there is no currency conversion 
                entityHdr.TblTransInDtls.Add(entityDtl);
                entityHdr.FInvTotal += (decimal)entityDtl.Total;
                // entityHdr.NetValue  computed 
                entityHdr.FNet += ((decimal)entityDtl.FQuantity * entityDtl.FPrice);
                if (entityHdr.FInvTotal > 0)
                {
                    entityHdr.FDiscVal += (decimal)entityDtl.FDiscValue;
                    entityHdr.FDiscPerc = (float)(entityHdr.FDiscVal * 100 / entityHdr.FInvTotal);
                }
                entityHdr.FInvValue += ((decimal)entityDtl.Total - (decimal)entityDtl.FDiscValue);

            }
        }

        private async Task PostStockOpeningBalance(TblTransInHdr transINHdrentity, UserInfoDTO userInfo)
        {
            //ALTER TABLE tblCost ENABLE TRIGGER ALL !
            var list = transINHdrentity.TblTransInDtls.GroupBy(x => x.FItemId).Select(x => new TblTransInDtl()
            {
                FItemId =x.Key,
                FQuantity = x.Sum(i=>i.FQuantity),
                Total = x.Sum(i=>i.Total),
                CostRate = x.Sum(i=>i.CostRate),
                FPrice = x.Sum(i=> i.FPrice),
                LastCostRate = x.Sum(i=>i.LastCostRate),
                
            });
            foreach (var itemdtl in transINHdrentity.TblTransInDtls)
            {
                var costEntity = new TblCost();
                costEntity = (await _costRepository.GetAllAsync(c => c.FItemId == itemdtl.FItemId && c.FActive == true)).AsNoTracking().FirstOrDefault();
                float costRate = 0;
                float lastQuantity = 0;
                //set costRate & lastQuantity values & deactive the last cost entry 
                if (costEntity != null)
                {
                    costEntity.FActive = false;
                    costRate = costEntity.FCostRate;
                    lastQuantity = costEntity.FQuantity;
                    await _costRepository.UpdateAsync(costEntity);
                }
                costEntity = new TblCost
                {
                    FItemId = itemdtl.FItemId,
                    FQuantity = itemdtl.FQuantity + lastQuantity,//To add quantity to last exist  quantitiy
                    FCostRate = (costRate * lastQuantity) + (float)itemdtl.Total / itemdtl.FQuantity + lastQuantity,
                    FUserId = userInfo.Userid,
                    FBranchId = transINHdrentity.BranchId,
                    StoreId = transINHdrentity.FStoreIn,
                    TypeId = 32,
                    FActive = true,
                    FDate = transINHdrentity.FDate

                };
                //INSERT INTO tblCost
                await _costRepository.AddAsync(costEntity);
                itemdtl.CostRate = costRate;
                itemdtl.LastCostRate = (costRate * lastQuantity) + (float)itemdtl.Total / itemdtl.FQuantity + lastQuantity;
                // Update tblTransInDTL
                await _transInDtlRepository.UpdateAsync(itemdtl);

                if(transINHdrentity.FType==(int)TransINTypesEnum.CashPurchaseInvoice || transINHdrentity.FType== (int)TransINTypesEnum.CreditPurchaseInvoice)
                {
                    var purchaseEntity = _purchasePriceRepository.GetAll().FirstOrDefault(p => p.ItemId == itemdtl.FItemId);
                    if (purchaseEntity != null)
                    {
                        purchaseEntity.Price =(float) itemdtl.FPrice;
                        await _purchasePriceRepository.UpdateAsync(purchaseEntity);
                    }
                }
                
                await _transferServices.UpdateItemStore(itemdtl.FItemId, transINHdrentity.FStoreIn, transINHdrentity.FSubStoreIn, transINHdrentity.BranchId, itemdtl.FeatureId, itemdtl.FLabQuantity);
            }

        }


        private async Task PostPurchaseInvoice( TblTransInHdr   transINHdrentity, UserInfoDTO userInfo)
        {
            //tblInvoice
            var maxfInvID = _invoiceRepository.GetAll().Max(i => i.FInvId) + 1;
            var transIN = _transINRepository.GetAll().Include(t=>t.TblTransInDtls).AsNoTracking().FirstOrDefault(t => t.FId == transINHdrentity.FId);
            var invoiceEntity = new TblInvoice()
            {
                //FInvId = maxfInvID,
                FBranchId = userInfo.BranchId.Value,
                FInvDesc = transIN.FDesc,
                FInvDate = transIN.FDate,
                FInvSupplier = transIN.FSupId,
                FInvTotal = transIN.FInvTotal,
                FNet = transIN.FNet,
                FInvValue = transIN.FInvValue,
                FDiscPerc = transIN.FDiscPerc,
                FDiscVal = transIN.FDiscVal,
                FTaxPerc = transIN.FTaxPerc,
                FTaxVal = transIN.FTaxVal,
                FCurrency = 1,
                Rate = 1,
                FDueDate = DateTime.Now,
                FPosted = true,
                FType = transIN.FType,
                AddedTaxPercent = transIN.AddedTaxPercent,
                AddedTaxValue = transIN.AddedTaxValue
            };
            //tblInvoiceDTL
            foreach (var item in transIN.TblTransInDtls)
            {
                invoiceEntity.TblInvoiceDtls.Add(new TblInvoiceDtl()
                {
                    //FInvId=maxfInvID,
                    FItemCode=item.FItemId,
                    FExpDate=item.FExpDate.ToString(),
                    FeatureId=item.FeatureId,
                    FQuantity=item.FQuantity,
                    FPrice=item.FPrice,
                    FDisc=item.FDisc,
                    FNet=item.FNet.Value,
                    FRest=(int)item.FRest,
                    FUnitId=item.FUnitId,
                    FRate=(float)item.FRate

                });
            }
            await _invoiceRepository.AddAsync(invoiceEntity);
            transINHdrentity.InvId = maxfInvID;
            await PostStockOpeningBalance(transINHdrentity, userInfo);

        }
        #endregion

        public async Task<TransINHdrDto> SaveTransIN(TransINHdrUpdateDto transactionINDto)

        {
            try
            {

                int StatusID = 0;
                decimal TotalValue = 0;
                var transInEntity = _mapper.Map<TblTransInHdr>(transactionINDto);
                /*set Default values for the HDR*/
                /*incase of Stock Opening Balances */
                if (transactionINDto.FType == 0)
                {
                    StatusID = 0;
                    transInEntity.FSupId = 0;
                    transInEntity.CashId = 0;
                    transInEntity.AccountNo = "0";
                    //////
                    transInEntity.FType = transactionINDto.FType;
                    transInEntity.FDuedate = DateTime.Now;
                    transInEntity.FDiscPerc = 0;
                    transInEntity.FDiscVal = 0;
                    transInEntity.FTaxPerc = 0;
                    transInEntity.FTaxVal = 0;
                    //
                    transInEntity.FInvTotal = TotalValue;
                    transInEntity.NetValue = TotalValue;
                    transInEntity.FInvValue = TotalValue;
                    transInEntity.StatusId = 0;


                }
                /*incase of Credit Purchase Invoice */
                else if (transactionINDto.FType == 32)
                {
                    if (transactionINDto.chkWithoutVat == true)
                    {
                        StatusID = 1;
                    }
                    else if (transactionINDto.chkPriceWithVat == true)
                    {
                        StatusID = 2;
                    }
                    else if (transactionINDto.chkPriceWithoutVat == true)
                    {
                        StatusID = 3;
                    }
                    transInEntity.CashId = 0;
                    transInEntity.AccountNo = "0";
                    //////
                    transInEntity.FType = transactionINDto.FType;
                    transInEntity.FDuedate = DateTime.Now;
                    transInEntity.FDiscPerc = transactionINDto.TransInSummeryDto.DiscountPercent;
                    transInEntity.FDiscVal = transactionINDto.TransInSummeryDto.DiscountValue;
                    transInEntity.FTaxPerc = transactionINDto.TransInSummeryDto.VatPercent;
                    transInEntity.FTaxVal = transactionINDto.TransInSummeryDto.VatValue;
                    transInEntity.FInvTotal = TotalValue;
                    transInEntity.NetValue = TotalValue;
                    transInEntity.FInvValue = TotalValue;
                    transInEntity.StatusId = StatusID;
                }
                /*incase of Cash Purchase Invoice */
                else if (transactionINDto.FType == 35)
                {
                    if (transactionINDto.chkWithoutVat == true)
                    {
                        StatusID = 1;
                    }
                    else if (transactionINDto.chkPriceWithVat == true)
                    {
                        StatusID = 2;
                    }
                    else if (transactionINDto.chkPriceWithoutVat == true)
                    {
                        StatusID = 3;
                    }

                    transInEntity.FSupId = 0;
                    ///////
                    transInEntity.FType = transactionINDto.FType;
                    transInEntity.FDuedate = DateTime.Now;
                    transInEntity.SupplierInvoiceNo = 0;
                    transInEntity.PurcahseOrderNo = 0;
                    transInEntity.FDiscPerc = transactionINDto.TransInSummeryDto.DiscountPercent;
                    transInEntity.FDiscVal = transactionINDto.TransInSummeryDto.DiscountValue;
                    transInEntity.FTaxPerc = transactionINDto.TransInSummeryDto.VatPercent;
                    transInEntity.FTaxVal = transactionINDto.TransInSummeryDto.VatValue;
                    transInEntity.FInvTotal = TotalValue;
                    transInEntity.NetValue = TotalValue;
                    transInEntity.FInvValue = TotalValue;
                    transInEntity.StatusId = StatusID;

                }

                //save and set defaults for  Dtls 
                if (transactionINDto.transInDtlUpdateDtos.Any())
                {
                    SetDtls(ref transInEntity, transactionINDto.transInDtlUpdateDtos, transactionINDto.FType);
                }
                await _transINRepository.AddAsync(transInEntity);


                var result = await _uow.SaveChangeAsync();
                return result > 0 ? _mapper.Map<TransINHdrDto>(transInEntity) : null;
            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                //TODO : Log Error 
                throw new BusinessException(StatusCodes.Status400BadRequest,"Invalid Reqiest ", "خطأ");
            }
        }

        public async Task<TransINHdrDto> AddTransInDtl(TransInDtlUpdateDto transINDtlDto, int type)
        {
            try
            {
                decimal conversionRate = 1;
                var unit = _unitsConversionRepository.Get(u => u.MeasurementUnitFrom == transINDtlDto.FUnitId);
                var entityHdr = await _transINRepository.GetIncludesAsync(h => h.FId == transINDtlDto.FTransId, h => h.TblTransInDtls);
                if (entityHdr == null)
                    return null;
                if (unit != null)
                    conversionRate = unit.ConversionRate;
                if (type == 0 || ((type == 32 || type == 35) &&
                    (entityHdr.StatusId == 1 || entityHdr.StatusId == 2 || entityHdr.StatusId == 3)))
                {
                    if (transINDtlDto.FItemId != 0)
                    {
                        float Quantity = 0;
                        float Price = 0;
                        float DiscPerc = 0;
                        float DiscValue = 0;
                        float Total = 0;
                        if (conversionRate != 0)
                        {
                            Quantity = transINDtlDto.FQuantity * (float)conversionRate;
                            Price = transINDtlDto.FQuantity * (float)transINDtlDto.FPrice / Quantity;
                        }
                        else if (conversionRate == 0)
                        {
                            Quantity = transINDtlDto.FQuantity;
                            Price = (float)transINDtlDto.FPrice;
                        }

                        if (type == 32 || type == 35)
                        {
                            Total = Quantity * Price;

                            if (transINDtlDto.FDisc > 0)
                            {
                                DiscPerc = transINDtlDto.FDisc;
                                DiscValue = Total * DiscPerc / 100;
                            }
                            else if (transINDtlDto.FDiscValue > 0)
                            {
                                DiscValue = transINDtlDto.FDiscValue;
                                DiscPerc = DiscValue * 100 / Total;
                            }
                        }

                        transINDtlDto.FQuantity = (float)Quantity;
                        transINDtlDto.FPrice = (decimal)Price;
                        transINDtlDto.Total = Total;

                        if (type == 32 || type == 35)
                        {
                            transINDtlDto.FDisc = DiscPerc;
                            transINDtlDto.FDiscValue = DiscValue;
                        }



                    }
                    else
                    {
                        //Please Select Item First

                        return null;
                    }
                }
                else
                {
                    //Please Select Price Type First"
                    return null;
                }
                var entityDtl = _mapper.Map<TblTransInDtl>(transINDtlDto);
                entityDtl.FRate = 1; // cos there is no currency conversion 
                entityHdr.TblTransInDtls.Add(entityDtl);
                entityHdr.FInvTotal += (decimal)entityDtl.Total;
                // entityHdr.NetValue  computed 
                entityHdr.FNet += ((decimal)entityDtl.FQuantity * entityDtl.FPrice);
                entityHdr.FDiscVal += (decimal)entityDtl.FDiscValue;
                //entityHdr.FDiscPerc = (float)(entityHdr.FDiscVal * 100 / entityHdr.FInvTotal);
                entityHdr.FInvValue += ((decimal)entityDtl.Total - (decimal)entityDtl.FDiscValue);
                await _transINRepository.UpdateAsync(entityHdr);
                var result = await _uow.SaveChangeAsync();
                return result > 0 ? _mapper.Map<TransINHdrDto>(entityHdr) : null;

            }
            catch (Exception Ex)
            {

                return null;
            }
        }

        public async Task<ReturnFloatingPointNumberDto> GetConversionRate(int unitID)
        {
            decimal conversionRate = 1;
            var unit = await _unitsConversionRepository.GetAsync(u => u.MeasurementUnitFrom == unitID);
            if (unit != null)
                conversionRate = unit.ConversionRate;
            return new ReturnFloatingPointNumberDto { Value = (double)conversionRate };
        }

        public async Task<bool> PostTransIn(int transInId, UserInfoDTO userInfo)
        {
            try
            {
                var transINHdrentity = (await _transINRepository.GetIncludesAsync(t => t.FId == transInId, t => t.TblTransInDtls));
                if (transINHdrentity == null)
                    throw new BusinessException(StatusCodes.Status400BadRequest,"Could not find the transIn number {0}", "غير قادر علي استخراج العنصر {0}", transInId);

                transINHdrentity.FPosted = true;
                transINHdrentity.PostedBy = userInfo.Userid;
                transINHdrentity.TransDate = DateTime.Now;
                
                // Stock Opening Balance
                if (transINHdrentity.FType == (int)TransINTypesEnum.StockOpeningBalance)
                {
                    await PostStockOpeningBalance(transINHdrentity, userInfo);
                }
                // Credit Purchase Invoice, Cash Purchase Invoice
                else if (transINHdrentity.FType == (int)TransINTypesEnum.CreditPurchaseInvoice || transINHdrentity.FType == (int)TransINTypesEnum.CashPurchaseInvoice)
                {
                    await PostPurchaseInvoice( transINHdrentity, userInfo);
                }
                await _transINRepository.UpdateAsync(transINHdrentity);
                var result = await _uow.SaveChangeAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                _uow.RollbackTransaction();
                if (ex is BusinessException)
                    throw;
                throw new BusinessException(StatusCodes.Status400BadRequest,Shared.Enum.ErrorMessages.Failed);
            }
        }
        public async Task<TransINSummaryDto> GetSummary(int transInId)
        {
            var entity = await _transINRepository.GetAsync(t => t.FId == transInId);
            if (entity == null)
                return null;
            return new TransINSummaryDto()
            {
                FInvTotal = entity.FInvTotal,
                FDiscVal = entity.FDiscVal,
                NetValue = entity.NetValue,
                FTaxPerc = entity.FTaxPerc,
                FTaxVal = entity.FTaxVal,
                FInvValue = entity.FInvValue

            };

        }

        public async Task<bool> UpdateTransIN(TransINHdrUpdateDto transactionINDto)
        {
            try
            {
                var TransInEntity = await _transINRepository.GetIncludesAsync(t => t.FId == transactionINDto.FId, t => t.TblTransInDtls);
                if (TransInEntity == null)
                    return false;

                // TransInEntity = _mapper.Map(transactionINDto, TransInEntity);

                // 1- remove trans in detail items.
                _transInDtlRepository.DeleteRange(TransInEntity.TblTransInDtls);

                // 2- update trans in hdr data.
                TransInEntity.TransDate = DateTime.Now;
                TransInEntity.FDate = transactionINDto.FDate != null ? transactionINDto.FDate.Value : TransInEntity.FDate;
                TransInEntity.SupplierReceivingNo = transactionINDto.SupplierReceivingNo;
                TransInEntity.FType = transactionINDto.FType;
                TransInEntity.BranchId = transactionINDto.BranchId;
                TransInEntity.FStoreIn = transactionINDto.FStoreIn;
                TransInEntity.FSubStoreIn = transactionINDto.FSubStoreIn;
                TransInEntity.FDesc = transactionINDto.FDesc;
                TransInEntity.TblTransInDtls = transactionINDto.transInDtlUpdateDtos.Select(dtl => new TblTransInDtl()
                {
                    FTransId = dtl.FTransId,
                    FItemId = dtl.FItemId,
                    FUnitId = dtl.FUnitId,
                    FPrice = dtl.FPrice,
                    FQuantity = dtl.FQuantity,
                    Total = dtl.Total,
                    FDesc = dtl.FDesc
                }).ToList();

                await _transINRepository.UpdateAsync(TransInEntity);
                return await _uow.SaveChangeAsync() > 0;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> DeleteTransIN(int transInId, int type)
        {
            try
            {
                var TransInEntity = await _transINRepository.GetAsync(t => t.FId == transInId);
                if (TransInEntity == null)
                    return false;
                _transINRepository.Remove(TransInEntity);
                var result = await _uow.SaveChangeAsync();
                return result > 0;
            }
            catch (Exception Ex)
            {

                return false;
            }
        }

        public async Task<bool> DeleteTransInDtl(int serial)
        {
            try
            {
                var entityDtl = await _transInDtlRepository.GetAsync(t => t.Serial == serial);
                if (entityDtl == null)
                    return false;
                var entityHdr = await _transINRepository.GetAsync(h => h.FId == entityDtl.FTransId);
                entityHdr.FInvTotal -= (decimal)entityDtl.Total;
                // entityHdr.NetValue  computed 
                entityHdr.FNet -= ((decimal)entityDtl.FQuantity * entityDtl.FPrice);
                entityHdr.FDiscVal -= (decimal)entityDtl.FDiscValue;
                entityHdr.FDiscPerc = entityHdr.FInvTotal == 0 ? 0 : (float)(entityHdr.FDiscVal * 100 / entityHdr.FInvTotal);
                entityHdr.FInvValue -= (decimal)entityDtl.Total - (decimal)entityDtl.FDiscValue;
                //entityHdr.TblTransInDtls.Remove(entityDtl);
                _transInDtlRepository.Remove(entityDtl);
                await _transINRepository.UpdateAsync(entityHdr);

                var result = await _uow.SaveChangeAsync();
                return result > 0;
            }
            catch (Exception ex)
            {

                return false;
            }
        }

        public async Task<PaginationObject<SP_TransInHdrDto>> SearchTransIn(InventorySearchDto transInSearchDto, int pageNum, int pageSize)
        {
            try
            {

                var TransInEntities = _sPInventoryManagementRepository.TransInHDR_SearchAll(transInSearchDto, pageNum, pageSize);
                return TransInEntities;
            }
            catch (Exception Ex)
            {

                return null;
            }
        }

        public async Task<TransINHdrDto> GetTransInById(int TransId)
        {
            try
            {
                var TransEntity = await _transINRepository.GetIncludesAsync(t => t.FId == TransId 
                                                                            &&( t.FType==(int)TransINTypesEnum.CreditPurchaseInvoice
                                                                            || t.FType == (int)TransINTypesEnum.CashPurchaseInvoice)
                                                                            , t => t.TblTransInDtls);
                if (TransEntity == null)
                    return null;
                var transInDto = _mapper.Map<TransINHdrDto>(TransEntity);
                return transInDto;
            }
            catch (Exception ex)
            {

                return null;
            }
        }

        public async Task<PrintStockOpeningBalanceDto> PrintStockOpeningBalance(int transactionINId, int language)
        {
            try
            {
                var transactionInEntity = _transINRepository.GetAll(t => t.FId == transactionINId && t.FType == (int)TransINTypesEnum.StockOpeningBalance)
                            .Include(t => t.TblTransInDtls).ThenInclude(x => x.FItem).FirstOrDefault();
                if (transactionInEntity == null)
                    return null;

                var store = await _storeRepository.GetAsync(store => store.FId == transactionInEntity.FStoreIn);
                var branch = await _branchRepository.GetAsync(branch => branch.FId == transactionInEntity.BranchId);
                var transactionINDto = _mapper.Map<PrintStockOpeningBalanceDto>(transactionInEntity);
                if(transactionINDto != null)
                {
                    transactionINDto.BranchName = branch != null ? language == (int)Shared.Enum.Language.Ar ? branch.FNameA : branch.FName : "";
                    transactionINDto.StoreName = store != null ? language == (int)Shared.Enum.Language.Ar ? store.FNameA : store.FName : "";
                }

                return transactionINDto;               
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<PrintInvoiceDto> PrintInvoice(int transactionINId, int transInType, int language)
        {
            try
            {
                var transactionInEntity = _transINRepository.GetAll(t => t.FId == transactionINId && t.FType == transInType)
                            .Include(t => t.TblTransInDtls).ThenInclude(x => x.FItem).FirstOrDefault();
                if (transactionInEntity == null)
                    return null;

                var store = await _storeRepository.GetAsync(store => store.FId == transactionInEntity.FStoreIn);
                var branch = await _branchRepository.GetAsync(branch => branch.FId == transactionInEntity.BranchId);
                var supplier = await _supplierRepository.GetAsync(branch => branch.FId == transactionInEntity.FSupId);
                var transactionINDto = _mapper.Map<PrintInvoiceDto>(transactionInEntity);
                if (transactionINDto != null)
                {
                    transactionINDto.BranchName = branch != null ? language == (int)Shared.Enum.Language.Ar ? branch.FNameA : branch.FName : "";
                    transactionINDto.StoreName = store != null ? language == (int)Shared.Enum.Language.Ar ? store.FNameA : store.FName : "";
                    transactionINDto.SupplierName = supplier != null ? language == (int)Shared.Enum.Language.Ar ? supplier.FNameA : supplier.FName : "";        
                }

                return transactionINDto;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}

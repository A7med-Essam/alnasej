using AlnaseejErp.Core.Services.ProductionManagment.Abstraction;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.ProductionManagement;
using AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders;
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

namespace AlnaseejErp.Core.Services.ProductionManagment.Implementation
{
    public class ProductionOrdersServices : IProductionOrdersServices
    {
        private readonly ITransOutHdrRepository _transOutHdrRepository;
        private readonly ITransOutDtlRepository _transOutDtlRepository;
        private readonly ITransOutBomRepository _transOutBomRepository;
        private readonly IManOrderHdrRepository _manOrderHdrRepository;
        private readonly IProductionOrderStatusRepository _productionOrderStatusRepository;
        private readonly IManOrderDtlRepository _manOrderDtlRepository;
        private readonly IProductionSettingRepository _productionSettingRepository;
        private readonly IManItemForProductionDtlRepository _manItemForProductionDtlRepository;
        private readonly IManRawMaterialRepository _manRawMaterialRepository;
        private readonly IManOrderDtlBarcodeRepository _manOrderDtlBarcodeRepository;
        private readonly IItemRepository _itemRepository;
        private readonly ITransferHdrRepository _transferHdrRepository;
        private readonly ITransferDtlRepository _transferDtlRepository;
        private readonly ICostRepository _costRepository;
        private readonly IJournalHdrRepository _journalHdrRepository;
        private readonly IJournalTypeRepository _journalTypeRepository;
        private readonly IJournalDtlRepository _journalDtlRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly ICurrencyRepository _currencyRepository;
        private readonly ITransInHdlRepository _transIndtlRepository;
        private readonly ITransInHdrRepository _transInHdrRepository;
        private readonly IManItemProductionCostRepostiory _manItemProductionCostRepostiory;
        private readonly IItemsStoresRepository _itemsStoresRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly ICompanySettingRepository _companySettingRepository;
        private readonly ITransOutManRepository _transOutManRepository;
        private readonly IUnitOfWork _uow;
        private readonly ISpSelectCustomMadeOrderRawQuantity _spSelectCustomMadeOrderRawQuantity;
        private readonly ISPUpdateItemStoreRepository _sPUpdateItemStoreRepository;
        private readonly IImItemUnitFeatureRepository _imItemUnitFeatureRepository;
        private readonly ISP_ProductionWorkers_SelectByOrderIDRepository _sP_ProductionWorkers_SelectByOrderIDRepository;
        private readonly IProductionWorkersOrderRepository _productionWorkersOrderRepository;
        private readonly ISP_OrderItemsProduced_ByOrderIDRepository _sP_OrderItemsProduced_ByOrderIDRepository;
        private readonly IMapper _mapper;

        public ProductionOrdersServices(ITransOutHdrRepository transOutHdrRepository,
            ITransOutDtlRepository transOutDtlRepository,
            ITransOutBomRepository transOutBomRepository,
            IManOrderHdrRepository manOrderHdrRepository,
            IManOrderDtlRepository manOrderDtlRepository,
            IProductionOrderStatusRepository productionOrderStatusRepository,
            IProductionSettingRepository productionSettingRepository,
            IManItemForProductionDtlRepository manItemForProductionDtlRepository,
            IManRawMaterialRepository manRawMaterialRepository,
            IManOrderDtlBarcodeRepository manOrderDtlBarcodeRepository,
            IItemRepository itemRepository,
            ITransferHdrRepository transferHdrRepository,
            ITransferDtlRepository transferDtlRepository,
            ICostRepository costRepository,
            IJournalHdrRepository journalHdrRepository,
            IJournalTypeRepository journalTypeRepository,
            IJournalDtlRepository journalDtlRepository,
            IStoreRepository storeRepository,
            ICurrencyRepository currencyRepository,
            ITransInHdlRepository transIndtlRepository,
            ITransInHdrRepository transInHdrRepository,
                       IManItemProductionCostRepostiory manItemProductionCostRepostiory,
                       IItemsStoresRepository itemsStoresRepository,
                       ICompanyRepository companyRepository,
                       ICompanySettingRepository companySettingRepository,
                       ITransOutManRepository transOutManRepository,
            IMapper mapper, IUnitOfWork uow,
            ISpSelectCustomMadeOrderRawQuantity spSelectCustomMadeOrderRawQuantity,
            ISPUpdateItemStoreRepository sPUpdateItemStoreRepository,
            IImItemUnitFeatureRepository imItemUnitFeatureRepository,
            ISP_ProductionWorkers_SelectByOrderIDRepository sP_ProductionWorkers_SelectByOrderIDRepository ,
            IProductionWorkersOrderRepository productionWorkersOrderRepository,
            ISP_OrderItemsProduced_ByOrderIDRepository sP_OrderItemsProduced_ByOrderIDRepository)
        {
            _transOutHdrRepository = transOutHdrRepository;
            _transOutDtlRepository = transOutDtlRepository;
            _transOutBomRepository = transOutBomRepository;
            _manOrderHdrRepository = manOrderHdrRepository;
            _manOrderDtlRepository = manOrderDtlRepository;
            _productionOrderStatusRepository = productionOrderStatusRepository;
            _productionSettingRepository = productionSettingRepository;
            _manItemForProductionDtlRepository = manItemForProductionDtlRepository;
            _manRawMaterialRepository = manRawMaterialRepository;
            _manOrderDtlBarcodeRepository = manOrderDtlBarcodeRepository;
            _itemRepository = itemRepository;
            _transferHdrRepository = transferHdrRepository;
            _transferDtlRepository = transferDtlRepository;
            _costRepository = costRepository;
            _journalHdrRepository = journalHdrRepository;
            _journalTypeRepository = journalTypeRepository;
            _journalDtlRepository = journalDtlRepository;
            _storeRepository = storeRepository;
            _currencyRepository = currencyRepository;
            _transIndtlRepository = transIndtlRepository;
            _transInHdrRepository = transInHdrRepository;
            _manItemProductionCostRepostiory = manItemProductionCostRepostiory;
            _itemsStoresRepository = itemsStoresRepository;
            _companyRepository = companyRepository;
            _companySettingRepository = companySettingRepository;
            _transOutManRepository = transOutManRepository;
            _mapper = mapper;
            _uow = uow;
            _spSelectCustomMadeOrderRawQuantity = spSelectCustomMadeOrderRawQuantity;
            _sPUpdateItemStoreRepository = sPUpdateItemStoreRepository;
            _imItemUnitFeatureRepository = imItemUnitFeatureRepository;
            _sP_ProductionWorkers_SelectByOrderIDRepository = sP_ProductionWorkers_SelectByOrderIDRepository;
            _productionWorkersOrderRepository = productionWorkersOrderRepository;
            _sP_OrderItemsProduced_ByOrderIDRepository = sP_OrderItemsProduced_ByOrderIDRepository;
        }

        public async Task<PaginationObject<TransOutHdrDto>> SearchTransOut(
            SearchProductionOrderDto searchProductionOrderDto, int pageNum, int pageSize)
        {
            try
            {
                // TODO : current user id.
                var query = await _transOutHdrRepository.GetAllAsync(transOut =>
                    transOut.FId > 0 && transOut.ProductionOperationsTypeId == 2 &&
                    transOut.PurchaseOrder == 0 && transOut.FUserId == 1);

                if (searchProductionOrderDto.SalesOrderID != null && searchProductionOrderDto.SalesOrderID != 0)
                {
                    query = query.Where(transOut => transOut.FId == searchProductionOrderDto.SalesOrderID);
                }
                if (searchProductionOrderDto.Date != null)
                {
                    query = query.Where(transOut => transOut.FDate.Date == searchProductionOrderDto.Date.Value.Date);
                }
                if (!String.IsNullOrWhiteSpace(searchProductionOrderDto.Description))
                {
                    query = query.Where(transOut =>
                        EF.Functions.Like(transOut.FDesc, "%[" + searchProductionOrderDto.Description + "]%"));
                }

                var res = query.OrderByDescending(transOut => transOut.FId).ProjectTo<TransOutHdrDto>(_mapper.ConfigurationProvider);

                return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<TransOutHdrDto> CreateProductionOrder(ProductionOrderDto productionOrderDto)
        {
            try
            {
                var transOutHdrEntity = _mapper.Map<TblTransOutHdr>(productionOrderDto);
                // TODO : change pk to identity column.
                long FID = _transOutHdrRepository.GetAll().Max(i => i.FId) + 1;
                transOutHdrEntity.FId = FID;
                transOutHdrEntity.FCustId = 0;
                transOutHdrEntity.FType = 77;
                transOutHdrEntity.StatusId = 1;
                transOutHdrEntity.ProductionOperationsTypeId = 2;
                // TODO : current user id and branch id.
                transOutHdrEntity.AgentId = 1;
                transOutHdrEntity.FBranchId = 1;
                transOutHdrEntity.CashId = 0;
                transOutHdrEntity.ManOrderTypeId = 1;
                transOutHdrEntity.FUserId = 1;
                transOutHdrEntity.TransIssuDate1 = DateTime.Now;
                transOutHdrEntity.TransIssuDate2 = DateTime.Now;
                transOutHdrEntity.TimeIn = DateTime.Now;
                transOutHdrEntity.InvoiceDate = DateTime.Now;
                transOutHdrEntity.TransDate = DateTime.Now;

                // set default values in trans out dtl.
                foreach (var dtl in transOutHdrEntity.TblTransOutDtls)
                {
                    dtl.FRest = dtl.FQuantity;
                    dtl.FRate = 1;
                    dtl.ItemDescAr = dtl.ItemDesc;
                    dtl.Seq = 2;
                    dtl.FDisc = 0;
                    dtl.BomSerial = 2004;
                    dtl.BatchNo = "";
                    dtl.FExpDate = new DateTime(2500, 12, 31);
                }

                await _transOutHdrRepository.AddAsync(transOutHdrEntity);

                var transOutBomEntities = _mapper.Map<List<TblTransOutBom>>(transOutHdrEntity.TblTransOutDtls);
                await _transOutBomRepository.AddRangeAsync(transOutBomEntities);

                var isAdded = await _uow.SaveChangeAsync();
                var result = isAdded > 0 ? _mapper.Map<TransOutHdrDto>(transOutHdrEntity) : null;
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> DeleteProductionOrder(int productionOrderID)
        {
            try
            {
                var transOutHdrEntity = await _transOutHdrRepository.GetAsync(t => t.FId == productionOrderID);
                if (transOutHdrEntity == null) return false;

                _transOutHdrRepository.Remove(transOutHdrEntity);
                var isDeleted = await _uow.SaveChangeAsync();
                return isDeleted > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<TransOutHdrDto> GetProductionOrderById(int productionOrderID)
        {
            try
            {
                var transOutHdrEntity =
                    await _transOutHdrRepository.GetIncludesAsync(t => t.FId == productionOrderID, t => t.TblTransOutDtls);
                var transOutHdrDto = _mapper.Map<TransOutHdrDto>(transOutHdrEntity);
                return transOutHdrDto;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> PostProductionOrder(PostProductionOrderDto postProductionOrderDto)
        {
            try
            {

                var transOutHdrEntity = await _transOutHdrRepository.GetAsync(transOut => transOut.FId == postProductionOrderDto.TransOutID);
                if (transOutHdrEntity != null)
                {
                    // 1- update TransOutHdr.
                    transOutHdrEntity.FPosted = true;
                    transOutHdrEntity.Lomar = 2;
                    transOutHdrEntity.PostedDate = DateTime.Now;
                    // TODO : add current user id.
                    transOutHdrEntity.PostedUser = 1;

                    // 2- insert new row in ManOrderHdr
                    long manOrderHdrID = _manOrderHdrRepository.GetAll().Max(i => i.HdrId) + 1;
                    ManOrderHdr manOrderHdr = new ManOrderHdr()
                    {
                        HdrId = manOrderHdrID,
                        FName = "Manufacturing Order from Sales Order No : " + postProductionOrderDto.TransOutID,
                        FNameA = "أمر تصنيع من أمر بيع رقم : " + postProductionOrderDto.TransOutID,
                        CustomerId = 0,
                        TypeId = 1,
                        StatusId = 1,
                        FDesc = postProductionOrderDto.Description,
                        FPosted = true,
                        LineId = 0,
                        SalesOrderId = postProductionOrderDto.TransOutID
                    };
                    await _manOrderHdrRepository.AddAsync(manOrderHdr);

                    // 3- insert row in production order status
                    ProductionOrderStatus productionOrderStatus = new ProductionOrderStatus() { ProductionOrderNo = Convert.ToInt32(manOrderHdrID) };
                    await _productionOrderStatusRepository.AddAsync(productionOrderStatus);

                    // 4- insert into man order dtl.
                    var transOutDtls = _transOutDtlRepository.GetAll(dtl => dtl.FTransId == postProductionOrderDto.TransOutID)
                                       .GroupBy(dtl => dtl.ModelId).ToList();

                    List<ManOrderDtl> manOrderDtls = new List<ManOrderDtl>();
                    foreach (var item in transOutDtls)
                    {
                        manOrderDtls.Add(new ManOrderDtl() { HdrId = manOrderHdrID, ItemProducedId = item.Key, FQuantity = item.Sum(x => x.FQuantity) });
                    }
                    await _manOrderDtlRepository.AddRangeAsync(manOrderDtls);

                    // 5- get production settings;
                    var productionSetting = await _productionSettingRepository.GetAsync(s => s.Id == 2);
                    List<ManRawMaterial> manRawMaterialList = null;
                    List<ManOrderDtlBarcode> ManOrderDtlBarcodeList = null;
                    int i = 1;
                    foreach (var item in postProductionOrderDto.Items)
                    {
                        // get all from manItemForProductionDtl and insert in manRawMaterial
                        manRawMaterialList = new List<ManRawMaterial>();
                        manRawMaterialList = _manItemForProductionDtlRepository.GetAll(i => i.HdrId == item.ModelID).Select(x => new ManRawMaterial()
                        {
                            OrderId = Convert.ToInt32(manOrderHdrID),
                            ItemId = x.ItemId,
                            UnitId = x.UnitId,
                            FeatureId = x.FeatureId,
                            FExpDate = DateTime.Now,
                            FQuantity = item.FQuantity * (x.FQuantity ?? 0),
                            FRate = x.FRate,
                            SalesOrderId = postProductionOrderDto.TransOutID,
                            StoreId = productionSetting.StoreOut ?? 0,
                            SubStoreId = productionSetting.SubStoreOut ?? 0,
                            StoreOperationId = productionSetting.StoreIn ?? 0,
                            SubStoreOperationId = productionSetting.SubStoreIn ?? 0
                        }).ToList();
                        await _manRawMaterialRepository.AddRangeAsync(manRawMaterialList);

                        // Quantity > 0.
                        ManOrderDtlBarcodeList = new List<ManOrderDtlBarcode>();
                        if (item.FQuantity > 0)
                        {
                            for (int x = 1; x <= item.FQuantity; x++)
                            {
                                ManOrderDtlBarcodeList.Add(new ManOrderDtlBarcode() { HdrId = manOrderHdrID, ItemProducedId = item.ModelID, BarCode = manOrderHdrID + "-" + item.ModelID + "-" + x });
                            }
                        }
                        else
                        {
                            ManOrderDtlBarcodeList.Add(new ManOrderDtlBarcode() { HdrId = manOrderHdrID, ItemProducedId = item.ModelID, BarCode = manOrderHdrID + "-" + item.ModelID + "-" + i });
                        }
                        await _manOrderDtlBarcodeRepository.AddRangeAsync(ManOrderDtlBarcodeList);
                    }

                    return await _uow.SaveChangeAsync() > 0;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public PaginationObject<ProductionOrderRawMaterialDtlDto> GetProductionOrderRawMaterials(ProductionOrderRawMaterialSearchDto seachViewModel, int pageNum, int pageSize)
        {
            try
            {
                var predicate = PredicateBuilder.New<ManOrderHdr>();
                predicate = predicate.And(x => x.SalesOrder.Lomar == 3 && x.SalesOrder.FType == 77 && x.StatusId == 1 &&
                ((x.SalesOrder.FCustId == 0 && x.SalesOrder.PurchaseOrder == 0) || (x.SalesOrder.FCustId == 0 && x.SalesOrder.PurchaseOrder > 0) || (x.SalesOrder.FCustId > 0 && x.SalesOrder.PurchaseOrder == 0)));
                if (seachViewModel.SalesOrderID.HasValue && seachViewModel.SalesOrderID != 0)
                    predicate = predicate.And(x => x.SalesOrderId == seachViewModel.SalesOrderID.GetValueOrDefault());

                if (seachViewModel.ProductionOrderID.HasValue && seachViewModel.ProductionOrderID != 0)
                    predicate = predicate.And(x => x.HdrId == seachViewModel.ProductionOrderID.GetValueOrDefault());

                if (seachViewModel.ProductionOperationsTypeID.HasValue && seachViewModel.ProductionOperationsTypeID != 0)
                    predicate = predicate.And(x => x.SalesOrder.ProductionOperationsTypeId == seachViewModel.ProductionOperationsTypeID.GetValueOrDefault());

                if (!String.IsNullOrEmpty(seachViewModel.Description))
                    predicate = predicate.And(x => x.FDesc.Contains(seachViewModel.Description));

                if (!String.IsNullOrEmpty(seachViewModel.CustomerName))
                    predicate = predicate.And(x => x.SalesOrder.Holding.ArabicName.Contains(seachViewModel.CustomerName) || x.SalesOrder.Holding.EnglishName.Contains(seachViewModel.CustomerName));

                var result = _manOrderHdrRepository.GetListIncluding2(predicate,
                x => x.SalesOrder, x => x.SalesOrder.Holding).OrderByDescending(x => x.HdrId).ProjectTo<ProductionOrderRawMaterialDtlDto>(_mapper.ConfigurationProvider);
                var x = result.Count();
                var z = _manOrderHdrRepository.GetList(predicate).ToQueryString();
                return Shared.Helpers.PaginationHelper.Create(result, pageNum, pageSize);

            }
            catch (Exception ex)
            {
                if (ex is BusinessException businessException)
                    throw;
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Failed);
            }
        }

        public PaginationObject<CloseProductionOrderDtlDto> GetCloseProductionOrders(CloseProductionOrderSearchDto seachViewModel, int pageNum, int pageSize)
        {
            ExpressionStarter<ManOrderHdr> predicate = CloseValidation(seachViewModel);

            //var x = _manOrderHdrRepository.GetListIncluding2(predicate, x => x.SalesOrder.FCust).ToList();
            //    .AsEnumerable().Select(x => new CloseProductionOrderDtlDto()
            //{
            //    //CustomerID = x.FCustId,
            //    Date = x.FDate,
            //    //DeliverDate = x.ValidUntil,
            //    Description = x.FDesc,
            //    //ProductionOperationsTypeID = x.ProductionOperationsTypeId,
            //    SalesOrderID = x.SalesOrderId,
            //    ProductionOrderID = x.HdrId,
            //    //Quantity = x.Sum(i => i.ManOrderDtls.Sum(z => z.FQuantity)),
            //    CustomerName = x.FNameA
            //}).ToList();

            IEnumerable<CloseProductionOrderDtlDto> res = GetCloseProductionOrders(predicate);
            return Shared.Helpers.PaginationHelper.Create(res.AsQueryable(), pageNum, pageSize);

        }

        private IEnumerable<CloseProductionOrderDtlDto> GetCloseProductionOrders(ExpressionStarter<ManOrderHdr> predicate)
        {
            return _manOrderHdrRepository.GetListIncluding2(predicate,
            x => x.SalesOrder, x => x.SalesOrder.FCust).Select(x => new CloseProductionOrderDtlDto()
            {
                CustomerID = x.SalesOrder.FCustId,
                Date = x.FDate,
                DeliverDate = x.SalesOrder.ValidUntil,
                Description = x.FDesc,
                ProductionOperationsTypeID = x.SalesOrder.ProductionOperationsTypeId,
                SalesOrderID = x.SalesOrderId,
                ProductionOrderID = x.HdrId,
                Quantity = x.ManOrderDtls.Sum(z => z.FQuantity),
                CustomerName = x.SalesOrder.FCust.FNameA,
                HoldingId = x.SalesOrder.HoldingId

            }).AsEnumerable().GroupBy(x => new
            {
                x.Date,
                x.Description,
                x.SalesOrderID,
                x.DeliverDate,
                x.CustomerID,
                x.ProductionOperationsTypeID,
                x.CustomerName,
                x.ProductionOrderID,
                x.HoldingId
            }).Select(x => new CloseProductionOrderDtlDto()
            {
                CustomerID = x.Key.CustomerID,
                Date = x.Key.Date,
                DeliverDate = x.Key.DeliverDate,
                Description = x.Key.Description,
                ProductionOperationsTypeID = x.Key.ProductionOperationsTypeID,
                SalesOrderID = x.Key.SalesOrderID,
                ProductionOrderID = x.Key.ProductionOrderID,
                Quantity = x.Sum(x => x.Quantity),
                CustomerName = x.Key.CustomerName,
                HoldingId = x.Key.HoldingId
            });
        }

        private static ExpressionStarter<ManOrderHdr> CloseValidation(CloseProductionOrderSearchDto seachViewModel)
        {
            var predicate = PredicateBuilder.New<ManOrderHdr>();
            predicate = predicate.And(x => (x.StatusId == 2 && x.SalesOrder.FCustId > 0 && x.SalesOrder.PurchaseOrder == 0)
                                     || (x.StatusId == 2 && x.SalesOrder.FCustId == -2)
                                     || (x.StatusId == 2 && x.SalesOrder.FCustId == -2)
                                     || (x.StatusId == 2 && x.SalesOrder.FCustId == 0 && x.SalesOrder.PurchaseOrder == 0));
            //predicate = predicate.And(x => x.SalesOrder.Lomar == 3 && x.SalesOrder.FType == 77 && x.SalesOrder.FCustId != 0 && x.SalesOrder.PurchaseOrder > 0);
            if (seachViewModel.SalesOrderID.HasValue && seachViewModel.SalesOrderID != 0)
                predicate = predicate.And(x => x.SalesOrderId == seachViewModel.SalesOrderID.GetValueOrDefault());

            if (seachViewModel.ProductionOrderID.HasValue && seachViewModel.ProductionOrderID != 0)
                predicate = predicate.And(x => x.HdrId == seachViewModel.ProductionOrderID.GetValueOrDefault());

            if (seachViewModel.ProductionOperationsTypeID.HasValue && seachViewModel.ProductionOperationsTypeID != 0)
                predicate = predicate.And(x => x.SalesOrder.ProductionOperationsTypeId == seachViewModel.ProductionOperationsTypeID.GetValueOrDefault());
            if (!String.IsNullOrEmpty(seachViewModel.Description))
                predicate = predicate.And(x => x.FDesc.Contains(seachViewModel.Description));
            if (!String.IsNullOrEmpty(seachViewModel.CustomerName))
                predicate = predicate.And(x => x.SalesOrder.Holding.ArabicName.Contains(seachViewModel.CustomerName) || x.SalesOrder.Holding.EnglishName.Contains(seachViewModel.CustomerName));

            return predicate;
        }

        public string SaveIssueCustomMade(ProductionOrderSaveRawMaterialDto viewModel)
        {
            string errorMessage = "";

            var productionSetting = _productionSettingRepository.Get(x => x.OperationId == viewModel.ProductionOperationsTypeID);
            if (productionSetting == null) return "برجاء تعريف خصائص حركة المستودع";
            if (viewModel.List.Any(x => x.FabricQuantity <= 0)) return "برجاء ادخال كمية القماش";
            foreach (var item in viewModel.List)
            {
                float FabricWidth;

                var fabric = _itemRepository.Get(x => x.FId == item.FabricID);
                if (fabric != null)
                {
                    if (item.FabricQuantity > 0 && fabric.Fitemtype == 3)
                    {
                        double QuantityPerModel = item.FabricQuantity / item.ItemQuantity;
                        FabricWidth = fabric.FabricWidth.GetValueOrDefault();
                        if ((FabricWidth < 132 && QuantityPerModel > 6.5) || (FabricWidth >= 132 && QuantityPerModel > 5))
                        {
                            errorMessage = "برجاء ادخال كمية صحيحة";
                            break;
                        }

                        // To Check The Fabric Balance ???

                    }
                }
            };

            if (!String.IsNullOrEmpty(errorMessage))
                return errorMessage;
            if (viewModel.List.Count > 0)
            {
                var desc = "وثيقة صرق المواد الخام لأمر تصنيع رقم : " + " " + viewModel.ProductionOrderID;
                var transferHdr = AddtranferHdr(viewModel, productionSetting);
                Addtransferdtl(viewModel);
                var manRawMaterial = _manRawMaterialRepository.Get(x => x.OrderId == viewModel.ProductionOrderID);
                if (manRawMaterial != null) { 
                    manRawMaterial.TransferDocId = transferHdr.FId;
                    _manRawMaterialRepository.Update(manRawMaterial);
                }
                UpdateManOrderHdr(viewModel.ProductionOrderID);
                UpdateTransoutHdr(viewModel.SalesOrderID);

                var notes = "صرف مواد خام رقم : " + "' + CONVERT(nvarchar(100), @MaxHdrID) + '" + " الي أمر تصنيع رقم : " + viewModel.ProductionOrderID + " ";
                var transferDtl = _transferDtlRepository.GetList(x => x.FTransId == transferHdr.FId);
                var jornalValue = (decimal)transferDtl.Sum(x => x.FQuantity * x.CostRateOut);
                var serial = _journalHdrRepository.GetList(x => x.TransactionTypeId == 7).OrderByDescending(x => x.FId).Select(x => x.Serial).FirstOrDefault();
                var journalID = _journalHdrRepository.GetAll().Select(x => x.FId).OrderByDescending(x => x).FirstOrDefault() + 1;
                var journalHdr = _journalHdrRepository.Add(new TblJournalHdr()
                {
                    FId = journalID,
                    TransactionTypeId = 7,
                    Serial = serial,
                    FEntryId = transferHdr.FId.ToString(),
                    FEntryDate = getentryDate(),
                    FJournalType = 1,
                    FCompId = 1,
                    FBranchId = 1, //Current User branch
                    FAccSystem = 1,
                    FNotes = notes,
                    FSaverMan = 1, // current user id
                    Manual = false,
                    FTotalD = jornalValue,
                    FTotalC = jornalValue
                });
                _uow.SaveChange();
                transferHdr.JournalId = journalHdr.FId;
                _transferHdrRepository.Update(transferHdr);
                var CurCode = _currencyRepository.Get(x => x.FCurStatus == true).FCurCode;
                _journalDtlRepository.Add(new TblJournalDtl()
                {
                    FJournalId = journalHdr.FId,
                    FAccountId = long.Parse(_storeRepository.Get(x => x.FId == productionSetting.StoreIn.GetValueOrDefault())?.UserCode ?? "0"),
                    FSubAcc = "0",
                    FDocId = notes,
                    FDocDate = getentryDate(),
                    FDeptLoc = jornalValue,
                    FCrdtLoc = 0,
                    FDeptFrgn = 0,
                    FCrdtFrgn = 0,
                    FCurrencyId = CurCode,//Select fCurCode FROM tblCurrency WHERE fcurstatus = 1
                    Cc = 0,
                    Cc2 = 0,
                    FRate = 1,
                    Documented = true

                });

                _journalDtlRepository.Add(new TblJournalDtl()
                {
                    FJournalId = journalHdr.FId,
                    FAccountId = long.Parse(_storeRepository.Get(x => x.FId == productionSetting.StoreOut.GetValueOrDefault())?.UserCode ?? "0"),
                    FSubAcc = "0",
                    FDocId = notes,
                    FDocDate = getentryDate(),
                    FDeptLoc = 0,
                    FCrdtLoc = jornalValue,
                    FDeptFrgn = 0,
                    FCrdtFrgn = 0,
                    FCurrencyId = CurCode,//Select fCurCode FROM tblCurrency WHERE fcurstatus = 1
                    Cc = 0,
                    Cc2 = 0,
                    FRate = 1,
                    Documented = true

                });
            }
            else
            {

                UpdateManOrderHdr(viewModel.ProductionOrderID);
                UpdateTransoutHdr(viewModel.SalesOrderID);
            }
            _uow.SaveChange();
            return errorMessage;
            DateTime getentryDate()
            {
                int hour = DateTime.Now.Hour;
                if (hour >= 0 && hour < 7)
                {
                    DateTime datefrom = DateTime.Today.AddDays(-1);
                    string fromdate = string.Empty;

                    TimeSpan ts = new TimeSpan(7, 0, 0);
                    return datefrom.Date + ts;
                }
                else
                {
                    DateTime datefrom = DateTime.Today.AddDays(0);
                    string fromdate = string.Empty;
                    TimeSpan ts = new TimeSpan(7, 0, 0);
                    return datefrom.Date + ts;
                }
            }
        }

        private void Addtransferdtl(ProductionOrderSaveRawMaterialDto viewModel)
        {
            foreach (var item in viewModel.List)
            {
                var cost = _costRepository.Get(x => x.FItemId == item.FabricID && x.FActive == true)?.FCostRate??0;

                _transferDtlRepository.Add(new TblTransferDtl()
                {
                    //FTransId= //primary Key
                    FItemId = item.FabricID,
                    FUnitId = item.FabricUnitID,
                    FeatureId = 0,
                    FRate = 1,
                    FQuantity = (float)item.FabricQuantity,
                    CostRateIn = cost,
                    CostRateOut = cost
                });
                var rawMaterial = _manRawMaterialRepository.Get(x => x.OrderId == viewModel.ProductionOrderID && x.ItemId == item.FabricID);
                if (rawMaterial != null)
                {
                    rawMaterial.FQuantity = (float)item.FabricQuantity;
                    _manRawMaterialRepository.Update(rawMaterial);
                }
                //UpdateItemStore StoreIN
                //UpdateItemStore StoreOut


                var transOutBom = _transOutBomRepository.Get(x => x.ItemId == item.FabricID && x.BomSerialNavigation.FTransId == viewModel.SalesOrderID);
                transOutBom.FQuantity = (decimal)item.FabricQuantity;
                transOutBom.CostValue = cost;
                _transOutBomRepository.Update(transOutBom);

            }
        }

        public string SaveIssue(ProductionOrderSaveRawMaterialDto viewModel)
        {
            string res = "";
            if (viewModel.ProductionOperationsTypeID == 1)
            {
                res = SaveIssueCustomMade(viewModel);
                _uow.SaveChange();

            }
            else
            {
                res = SaveIssueReadyMade(viewModel);
            }
            _uow.SaveChange();
            return res;
        }

        public string SaveIssueReadyMade(ProductionOrderSaveRawMaterialDto viewModel)
        {
            string errorMessage = "";

            var productionSetting = _productionSettingRepository.Get(x => x.OperationId == viewModel.ProductionOperationsTypeID);
            if (productionSetting == null) return "برجاء تعريف خصائص حركة المستودع";
            // To Check The Fabric Balance ???????????????
             
            if (CheckIssueRawMaterial(viewModel.ProductionOrderID)) return "تم صرف المواد الخام مسبقا";
            try
            {
                var transferHdr = AddtranferHdr(viewModel, productionSetting);
                Addtransferdtl(viewModel);
                var manOrderHdr = _manOrderHdrRepository.Get(x => x.HdrId == viewModel.ProductionOrderID);
                manOrderHdr.IssuedDoc = true;
                _manOrderHdrRepository.Update(manOrderHdr);
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

            bool CheckIssueRawMaterial(int hdrID)
            {
                var lsttblTransferHDR = _transferHdrRepository.GetList(x => x.ManOrderId == hdrID);
                if (lsttblTransferHDR.Count() > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        private TblTransferHdr AddtranferHdr(ProductionOrderSaveRawMaterialDto viewModel, ProductionSetting productionSetting)
        {
            var desc = "وثيقة صرق المواد الخام لأمر تصنيع رقم : " + " " + viewModel.ProductionOrderID;
            var maxID = _transferHdrRepository.GetAll().Select(x => x.FId).Max() + 1;
            var transferHdr = _transferHdrRepository.Add(new TblTransferHdr()
            {
                FId = maxID,
                FStoreIn = productionSetting.StoreIn.GetValueOrDefault(),
                FSubStoreIn = productionSetting.SubStoreIn.GetValueOrDefault(),
                FStoreOut = productionSetting.StoreOut.GetValueOrDefault(),
                FSubStoreOut = productionSetting.SubStoreOut.GetValueOrDefault(),
                FDesc = desc,
                TypeId = 703,
                StatusId = 1,
                FUserId = 0,//current user
                FPosted = true,
                PostedBy = 0,// current user
                FDate = DateTime.Now,
                FromBranch = productionSetting.BranchId.GetValueOrDefault(),
                ManOrderId = viewModel.ProductionOrderID,
                SalesOrderNo = viewModel.SalesOrderID
            });
            return transferHdr;
        }

        private void UpdateManOrderHdr(int hdrID)
        {
            var manOrderHdr = _manOrderHdrRepository.Get(x => x.HdrId == hdrID);
            manOrderHdr.StatusId = 2;
            _manOrderHdrRepository.Update(manOrderHdr);

        }

        public void UpdateTransoutHdr(int salesOrderID)
        {
            var transoutHdr = _transOutHdrRepository.Get(x => x.FId == salesOrderID);
            transoutHdr.ManStatusId = 2;
            _transOutHdrRepository.Update(transoutHdr);

        }

        public string CloseProductionOrder(List<CloseProductionOrderDto> list, UserInfoDTO user)
        {
            try
            {
                int i = 0;
                while (i < list.Count)
                {
                    var viewmodel = list[i];
                    var x = GetCloseProductionOrders(CloseValidation(new CloseProductionOrderSearchDto() { ProductionOrderID = viewmodel.ProductionOrderID })).FirstOrDefault();
                    if (x == null) throw new Exception("برجاء تعريف خصائص حركة المستودع ");
                    var productionSetting = _productionSettingRepository.Get(x => x.OperationId == viewmodel.ProductionOperationsTypeID);
                    if (productionSetting == null) throw new Exception("برجاء تعريف خصائص حركة المستودع ");
                    //var transOutHdrID = _transOutHdrRepository.GetAll().Max(x => x.FId) + 1 + i;
                    var transOutbomList = _transOutBomRepository.GetList(x => x.BomSerialNavigation.FTransId == viewmodel.SalesOrderID)
                     .GroupBy(x => new { x.ItemId, x.UnitId, x.FeatureId, x.CostValue })
                     .Select(x => new
                     {
                         x.Key.ItemId,
                         x.Key.UnitId,
                         x.Key.FeatureId,
                         x.Key.CostValue,
                         quantity = x.Sum(i => i.FQuantity),
                     });
                    var transoutHdrModel = new TblTransOutHdr()
                    {
                        FStoreOut = productionSetting.StoreIn.GetValueOrDefault(),
                        FSubStoreOut = productionSetting.SubStoreIn.GetValueOrDefault(),
                        FDesc = " استهلاك مواد خام لامر تصنيع رقم : " + " " + viewmodel.ProductionOrderID,
                        FType = 712,
                        ManStatusId = 1,
                        FDate = GetDate(),
                        ManOrderId = viewmodel.ProductionOrderID,
                        FCustId = viewmodel.CustomerID,
                        HoldingId = x.HoldingId
                    };
                    transOutbomList.ToList().ForEach(item =>
                    {
                        var seq = _transOutBomRepository.GetAll().OrderBy(x => x.ItemId).ToList().FindIndex(x => x.ItemId == item.ItemId);
                        transoutHdrModel.TblTransOutDtls.Add(new TblTransOutDtl()
                        {
                            FItemId = item.ItemId.GetValueOrDefault(),
                            FUnitId = item.UnitId.GetValueOrDefault(),
                            FeatureId = item.FeatureId.GetValueOrDefault(),
                            FRate = 1,
                            FQuantity = (float)item.quantity.GetValueOrDefault(),
                            //FExpDate=
                            CostRate = item.CostValue,
                            Seq = seq,
                            FExpDate = DateTime.Now.AddSeconds(seq),
                           
                        }); ;
                        var featureID = _imItemUnitFeatureRepository.GetIncludes(x => x.FItemId == item.ItemId, z => z.Feature).Feature.FeatureId;
                        _sPUpdateItemStoreRepository.UpdateItemStore(item.ItemId.GetValueOrDefault(), productionSetting.StoreIn.GetValueOrDefault(), productionSetting.SubStoreIn.GetValueOrDefault(), user.BranchId.GetValueOrDefault(), featureID, item.quantity.GetValueOrDefault());

                    });
                    var transOutModel = _transOutHdrRepository.Add(transoutHdrModel);

                    var transInHdr = new TblTransInHdr()
                    {
                        //FId = transInHDRID,
                        FStoreIn = productionSetting.StoreFinish.GetValueOrDefault(),
                        FSubStoreIn = productionSetting.SubStoreFinish.GetValueOrDefault(),
                        FDesc = "إستلام بضاعة من امر تصنيع رقم :" + " " + viewmodel.ProductionOrderID,
                        FType = 711,
                        ManOrderId = viewmodel.ProductionOperationsTypeID,
                        Rate = 1,
                        RecivedBefore = true,
                        FUserId = user.EmployeeId.GetValueOrDefault(),//Logged user,
                        PostedBy = user.EmployeeId.GetValueOrDefault(),//Logged user,
                        FDate = GetDate(),
                        FPosted = true
                    };
                    var transOutDetails = _transOutDtlRepository.GetList(x => x.FTransId == viewmodel.SalesOrderID)
                        .GroupBy(x => new { x.FItemId, x.ModelId, x.FUnitId, x.FeatureId, x.FRate, x.FPrice, x.CostRate, x.LastCostRate, x.BomSerial }).Select(x => new
                        {
                            x.Key.ModelId,
                            x.Key.FeatureId,
                            x.Key.FItemId,
                            x.Key.FRate,
                            x.Key.FPrice,
                            x.Key.CostRate,
                            x.Key.LastCostRate,
                            x.Key.FUnitId,
                            x.Key.BomSerial,
                            quantity = x.Sum(i => i.FQuantity)
                        }).ToList();


                    float OverHeadCostTotal = 0;
                    double CostRateTotal = 0;
                    double CostRateSumTotal = 0;
                    var costUpdated = false;
                    transOutDetails.ForEach(item =>
                    {
                        var OverHeadCost = _manItemProductionCostRepostiory.GetList(x => x.ModelId == item.ModelId)?.Select(x => x.FValue).Sum(x => x) ?? 0;
                        var objBom = _transOutBomRepository.GetList(x => x.BomSerial == item.BomSerial)?.Sum(x => x.FQuantity.GetValueOrDefault() * (decimal)x.CostValue);
                        var costModel = _costRepository.Get(x => x.FItemId == item.FItemId && x.FActive);
                        var cost = costModel.FCostRate;
                        var lastquantity = costModel.FQuantity;
                        var ItemCostVal = cost + OverHeadCost;
                        costModel.FActive = false;
                        if (!costUpdated)
                        {
                            costUpdated = true; 
                            _costRepository.Update(costModel);
                        }
                        _costRepository.Add(new TblCost()
                        {
                            FItemId = item.FItemId,
                            FQuantity = item.quantity + lastquantity,
                            FCostRate = (item.quantity + lastquantity) != 0 ? ((cost * lastquantity) + (ItemCostVal * OverHeadCost)) / (item.quantity + lastquantity) : 0,
                            FUserId = user.EmployeeId.GetValueOrDefault(), // current user 
                            FBranchId = user.BranchId.GetValueOrDefault(),//Current user branch
                            TypeId = 32,
                            StoreId = productionSetting.StoreFinish.GetValueOrDefault(),
                            FActive = true

                        });
                        transInHdr.TblTransInDtls.Add(new TblTransInDtl()
                        {
                            FItemId = item.FItemId,
                            ModelId = item.ModelId,
                            FUnitId =1, //item.FUnitId,
                            FeatureId = item.FeatureId,
                            FRate = (decimal)item.FRate,
                            FPrice = (decimal)item.FPrice,
                            CostRate = item.CostRate,
                            //LastCostRate = item.LastCostRate,
                            CurrencyId = 1,
                            CurrencyRate = 1,
                            FQuantity = item.quantity,
                            LastCostRate = (item.quantity + lastquantity) != 0 ? ((cost * lastquantity) + (ItemCostVal * item.quantity)) / (item.quantity + lastquantity) : 0,
                        });
                        CostRateTotal += (cost * item.quantity);
                        OverHeadCostTotal += (OverHeadCost * item.quantity);
                        var featureID = _imItemUnitFeatureRepository.GetIncludes(x => x.FItemId == item.FItemId, z => z.Feature).Feature.FeatureId;

                        _sPUpdateItemStoreRepository.UpdateItemStore(item.FItemId, productionSetting.StoreFinish.GetValueOrDefault(), productionSetting.SubStoreFinish.GetValueOrDefault(), user.BranchId.GetValueOrDefault(), featureID, (decimal)item.quantity);
                    });
                    _transInHdrRepository.Add(transInHdr);
                    _uow.SaveChange();
                    
                    CostRateSumTotal = CostRateTotal + OverHeadCostTotal;
                    var serial = _journalHdrRepository.GetList(x => x.TransactionTypeId == 10).Max(x => x.Serial) + 1 + i;
                    int journalHdrMaxID = _journalHdrRepository.GetAll().Max(i => i.FId) + 1 +i ;

                    var journalhdr = _journalHdrRepository.Add(new TblJournalHdr()
                    {
                        FId = journalHdrMaxID,
                        TransactionTypeId = 10,
                        Serial = serial,
                        FEntryId = transInHdr.FId.ToString(),
                        FEntryDate = GetDate(),
                        FJournalType = 1,
                        FCompId = 1,
                        FBranchId = 1,
                        FNotes = $" إغلاق أمر تصنيع رقم الاغلاق : {transInHdr.FId.ToString()} من أمر تصنيع رقم : " + viewmodel.ProductionOrderID,
                        FSaverMan = user.EmployeeId.GetValueOrDefault(),//current user
                        FTotalD = (decimal)CostRateTotal,
                        FTotalC = (decimal)CostRateTotal,
                        FAccSystem = 0,
                        TblJournalDtls = new List<TblJournalDtl>() {new TblJournalDtl()
                        {
                        FAccountId = long.Parse(_storeRepository.Get(x => x.FId == productionSetting.StoreFinish).UserCode),
                        FDocId = $" إغلاق أمر تصنيع رقم الاغلاق : {transInHdr.FId.ToString()} من أمر تصنيع رقم : " + viewmodel.ProductionOrderID,
                        FDocDate = GetDate(),
                        FDeptLoc = (decimal)CostRateTotal,
                        FCurrencyId = 0,
                        FCrdtLoc = 1,
                        Documented = true,
                        } }
                    });

                    // _transInHdrRepository.Update(transInHDR);
                    var manOrder = _manOrderHdrRepository.Get(x => x.HdrId == viewmodel.ProductionOrderID);
                    manOrder.StatusId = 4;
                    _manOrderHdrRepository.Update(manOrder);
                    //transInHDR.FPosted = true;
                    //_transInHdrRepository.Update(transInHDR);
                    var transoutHdr = _transOutHdrRepository.Get(x => x.FId == viewmodel.SalesOrderID);
                    transoutHdr.ManStatusId = 3;
                    _transOutHdrRepository.Update(transoutHdr);
                    if (viewmodel.CustomerID != -2)
                    {
                        var transferHdrs = _transferHdrRepository.GetList(x => x.SalesOrderNo == viewmodel.SalesOrderID && x.TypeId == 63).ToList();
                        transferHdrs.ForEach(x =>
                        {
                            x.FPosted = true;
                            x.FDate = GetDate();
                            _transferHdrRepository.Update(x);
                        });
                    }
                    i++;
                }
                _uow.SaveChange();
                return "";
            }
            catch (Exception ex)
            {
                _uow.RollbackTransaction();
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

        public IEnumerable<ReadyMadeBomDto> GetReadyMadBom(int productionOperationsTypeID, int salesOrderID)
        {
            if (productionOperationsTypeID == 2)
            {
                var productionSetting = _mapper.Map<ProductionSettingDto>(_productionSettingRepository.Get(x => x.OperationId == productionOperationsTypeID));

                var result = _transOutBomRepository.GetList(x => x.BomSerialNavigation.FTransId == salesOrderID).GroupBy(x => new { x.ItemId, x.Item.FName, x.UnitId, x.FeatureId }).Select(x => new ReadyMadeBomDto()
                {
                    UnitId = x.Key.UnitId,
                    FabricId = x.Key.ItemId,
                    FabricName = x.Key.FName,
                    FabricQuantity = x.Sum(i => i.FQuantity),

                }).ToList();
                result.ForEach(item =>
                {
                    var itemStore = _itemsStoresRepository.Get(x => x.FItemId == item.FabricId && x.FBranchId == productionSetting.BranchId && x.FStoreId == productionSetting.StoreOut && x.FSubStoreId == productionSetting.SubStoreOut);
                    item.AvailableQuantity = itemStore.FQuantity;
                    item.NewBalanceQuantity = itemStore.FQuantity - (float)item.FabricQuantity;
                });
                return result;
            }
            return null;
        }

        public IEnumerable<CustomeMadeBomDto> GetCustomMadeBom(int productionOperationsTypeID, int salesOrderID)
        {
            if (productionOperationsTypeID == 1)
            {
                var productionSetting = _mapper.Map<ProductionSettingDto>(_productionSettingRepository.Get(x => x.OperationId == productionOperationsTypeID));
                var objCompany = _companyRepository.Get(x => x.Id == 1);

                var objCompanySettings = _companySettingRepository.Get(x => x.Id == 1 && x.Active && !x.IsDeleted);
                InsertCustomMadeBom(salesOrderID, objCompanySettings);

                double ArmHole = 0;
                double SleveLength = 0;
                double FrontLength = 0;
                double Bottom = 0;
                double Shoulder = 0;
                double S_FrontLength = 0;
                var transOutManList = _transOutManRepository.GetList(x => x.FTransDtlId == salesOrderID && x.Seq == 1).Select(x => new
                {
                    x.FValue,
                    x.PropertyId
                });
                foreach (var obj in transOutManList)
                {
                    if (obj.PropertyId == 2)
                    {
                        ArmHole = obj.FValue;
                    }

                    if (obj.PropertyId == 3)
                    {
                        SleveLength = obj.FValue;
                    }

                    if (obj.PropertyId == 5)
                    {
                        FrontLength = obj.FValue;
                    }

                    if (obj.PropertyId == 11)
                    {
                        Bottom = obj.FValue;
                    }

                    if (obj.PropertyId == 17)
                    {
                        Shoulder = obj.FValue;
                    }

                    if (obj.PropertyId == 31)
                    {
                        S_FrontLength = obj.FValue;
                    }
                }

                if (objCompany.MeasurementsType == 1)
                {
                    ArmHole = ArmHole * 2.54;
                    SleveLength = SleveLength * 2.54;
                    FrontLength = FrontLength * 2.54;
                    Bottom = Bottom * 2.54;
                    Shoulder = Shoulder * 2.54;
                    S_FrontLength = S_FrontLength * 2.54;
                }


                //var result = _transOutBomRepository.GetListIncluding2(x => x.BomSerialNavigation.FTransId == salesOrderID).GroupBy(x => new
                //{
                //    x.BomSerialNavigation.BomSerial,
                //    x.BomSerialNavigation.FTransId,
                //    x.BomSerialNavigation.ModelId,
                //    x.BomSerialNavigation.FItemId,
                //    x.BomSerialNavigation.FItem.FName,
                //    x.BomSerialNavigation.FUnitId,
                //    x.BomSerialNavigation.FQuantity,
                //    x.ItemId,
                //    x.Serial,
                //    bomQuantity = x.FQuantity,

                //}).Select(x => new CustomeMadeBomDto()
                //{
                //    OrderID = x.Key.BomSerial,
                //    SalesOrderID = x.Key.FTransId,
                //    ModelID = x.Key.ModelId,
                //    ModelName = x.Key.FName,
                //    UnitId = x.Key.FUnitId,
                //    ItemQuantity = x.Key.FQuantity,
                //    Serial = x.Key.Serial,
                //    FabricId = x.Key.ItemId,
                //    FabricQuantity = x.Key.bomQuantity

                //}).ToList();

                var result = _spSelectCustomMadeOrderRawQuantity.GetCustomMadeBom(salesOrderID, productionSetting.BranchId, productionSetting.StoreOut, productionSetting.SubStoreOut);
                result.ForEach(item =>
                {
                    var itemObj = _itemRepository.Get(i => i.FId == item.FabricId);
                    item.FabricNameAR = itemObj?.FNameA;
                    item.FabricNameEN = itemObj?.FName;
                    item.FabricUnitID = itemObj?.Funit;
                    item.FabricWidth = itemObj?.FabricWidth;
                    var itemStore = _itemsStoresRepository.Get(x => x.FItemId == item.FabricId && x.FBranchId == productionSetting.BranchId && x.FStoreId == productionSetting.StoreOut && x.FSubStoreId == productionSetting.SubStoreOut);
                    item.AvailableQuantity = itemStore != null ? itemStore.FQuantity : 0;
                    var fquantity = itemStore != null ? itemStore.FQuantity : 0;
                    var fabricQuantity = (float)item.FabricQuantity.GetValueOrDefault();
                    item.NewBalanceQuantity = fquantity - fabricQuantity;
                    if (item.ItemUnitID == 6)
                    {
                        Double A = 0;
                        Double B = 0;
                        Double D = 0;
                        Double C = 0;
                        decimal CC = 0;
                        decimal? FabricQty = 0;

                        if (item.FabricWidth.HasValue && item.FabricWidth > 0)
                        {

                            A = (FrontLength + 20 * Shoulder) * 2;
                            B = (SleveLength + 17 * ArmHole) * 2;
                            D = Bottom - Shoulder;
                            C = (S_FrontLength + 25 * D) * 2;
                            CC = (decimal)(A + B + C);

                            FabricQty = Math.Round(((CC / ((decimal)item.FabricWidth.Value * 10)) * item.FabricQuantity).Value, 2);
                            item.FabricQuantity = FabricQty;
                        }
                        else
                        {
                            item.FabricQuantity = 0;
                        }
                    }
                });
                return result;
            }
            return null;
        }


        public void InsertCustomMadeBom(int salesOrderID, CompanySetting companySetting)
        {
            try
            {
                var lsttblTransOutDTLBO = _transOutDtlRepository.GetAll(x => x.FTransId == salesOrderID).ToList();
                for (int i = 0; i < lsttblTransOutDTLBO.Count(); i++)
                {

                    var deleteList = _transOutBomRepository.GetAll(x => x.BomSerial == lsttblTransOutDTLBO[i].BomSerial).ToList();
                    deleteList.ForEach(s =>
                    {
                        _transOutBomRepository.Delete(s);
                    });


                    string[] ModelDescArr = lsttblTransOutDTLBO[i].ModelDesc.Split(',');

                    // Fabric
                    if (ModelDescArr[14] != "0" && ModelDescArr[14] != "")
                    {

                        _transOutBomRepository.Add(new TblTransOutBom()
                        {
                            BomSerial = lsttblTransOutDTLBO[i].BomSerial,
                            ItemId = Int64.Parse(ModelDescArr[14]),
                            FQuantity = (decimal)3.5,
                            UnitId = _itemRepository.Get(x => x.FId == Int64.Parse(ModelDescArr[14])).Funit , 
                            FeatureId = 0
                        });
                    }

                    // Interline
                    if (companySetting.Interline == true && companySetting.PrinceInterline == false)
                    {
                        if (ModelDescArr[18] != "0" && ModelDescArr[18] != "")
                        {
                            _transOutBomRepository.Add(new TblTransOutBom()
                            {
                                BomSerial = lsttblTransOutDTLBO[i].BomSerial,
                                ItemId = Int64.Parse(ModelDescArr[18]),
                                FQuantity = (decimal)0.5,
                                UnitId = _itemRepository.Get(x => x.FId == Int64.Parse(ModelDescArr[18])).Funit,
                                FeatureId = 0
                            });
                        }
                    }
                    // Prince Interline
                    else if (companySetting.Interline == true && companySetting.PrinceInterline == true)
                    {
                        if (ModelDescArr[18] != "0" && ModelDescArr[18] != "")
                        {
                            _transOutBomRepository.Add(new TblTransOutBom()
                            {
                                BomSerial = lsttblTransOutDTLBO[i].BomSerial,
                                ItemId = Int64.Parse(ModelDescArr[18]),
                                FQuantity = (decimal)0.25,
                                UnitId = _itemRepository.Get(x => x.FId == Int64.Parse(ModelDescArr[18])).Funit,
                                FeatureId = 0
                            });
                        }

                        if (ModelDescArr[20] != "0" && ModelDescArr[20] != "")
                        {
                            _transOutBomRepository.Add(new TblTransOutBom()
                            {
                                BomSerial = lsttblTransOutDTLBO[i].BomSerial,
                                ItemId = Int64.Parse(ModelDescArr[20]),
                                FQuantity = (decimal)0.25,
                                UnitId = _itemRepository.Get(x => x.FId == Int64.Parse(ModelDescArr[20])).Funit,
                                FeatureId = 0
                            }) ;
                        }

                        if (ModelDescArr[22] != "0" && ModelDescArr[22] != "")
                        {
                            _transOutBomRepository.Add(new TblTransOutBom()
                            {
                                BomSerial = lsttblTransOutDTLBO[i].BomSerial,
                                ItemId = Int64.Parse(ModelDescArr[22]),
                                FQuantity = (decimal)0.25,
                                UnitId = _itemRepository.Get(x => x.FId == Int64.Parse(ModelDescArr[22])).Funit ,
                                FeatureId =0
                            });
                        }

                        if (ModelDescArr[24] != "0" && ModelDescArr[24] != "")
                        {
                            _transOutBomRepository.Add(new TblTransOutBom()
                            {
                                BomSerial = lsttblTransOutDTLBO[i].BomSerial,
                                ItemId = Int64.Parse(ModelDescArr[24]),
                                FQuantity = (decimal)0.25,
                                UnitId = _itemRepository.Get(x => x.FId == Int64.Parse(ModelDescArr[24])).Funit ,
                                FeatureId = 0
                            });
                        }
                    }

                    // Accessory
                    if (companySetting.ThobeAccessory == true && companySetting.PrinceThobeAccessory == false)
                    {
                        if (ModelDescArr[26] != "0" && ModelDescArr[26] != "")
                        {
                            _transOutBomRepository.Add(new TblTransOutBom()
                            {
                                BomSerial = lsttblTransOutDTLBO[i].BomSerial,
                                ItemId = Int64.Parse(ModelDescArr[26]),
                                FQuantity = (decimal)1,
                                UnitId = _itemRepository.Get(x => x.FId == Int64.Parse(ModelDescArr[26])).Funit , 
                                FeatureId =0
                            });
                        }
                    }
                    // PrinceAccessory
                    else if (companySetting.ThobeAccessory == true && companySetting.PrinceThobeAccessory == true)
                    {
                        if (ModelDescArr[26] != "0" && ModelDescArr[26] != "")
                        {
                            _transOutBomRepository.Add(new TblTransOutBom()
                            {
                                BomSerial = lsttblTransOutDTLBO[i].BomSerial,
                                ItemId = Int64.Parse(ModelDescArr[26]),
                                FQuantity = (decimal)1,
                                UnitId = _itemRepository.Get(x => x.FId == Int64.Parse(ModelDescArr[26])).Funit ,
                                FeatureId =0
                            });
                        }

                        if (ModelDescArr[28] != "0" && ModelDescArr[28] != "")
                        {
                            _transOutBomRepository.Add(new TblTransOutBom()
                            {
                                BomSerial = lsttblTransOutDTLBO[i].BomSerial,
                                ItemId = Int64.Parse(ModelDescArr[28]),
                                FQuantity = (decimal)1,
                                UnitId = _itemRepository.Get(x => x.FId == Int64.Parse(ModelDescArr[28])).Funit ,
                                FeatureId =0
                            });
                        }

                        if (ModelDescArr[30] != "0" && ModelDescArr[30] != "")
                        {
                            _transOutBomRepository.Add(new TblTransOutBom()
                            {
                                BomSerial = lsttblTransOutDTLBO[i].BomSerial,
                                ItemId = Int64.Parse(ModelDescArr[30]),
                                FQuantity = (decimal)1,
                                UnitId = _itemRepository.Get(x => x.FId == Int64.Parse(ModelDescArr[30])).Funit ,
                                FeatureId =0
                            });

                        }
                    }

                    // Logo
                    if (ModelDescArr[36] != "0" && ModelDescArr[36] != "")
                    {
                        _transOutBomRepository.Add(new TblTransOutBom()
                        {
                            BomSerial = lsttblTransOutDTLBO[i].BomSerial,
                            ItemId = Int64.Parse(ModelDescArr[36]),
                            FQuantity = (decimal)1,
                            UnitId = _itemRepository.Get(x => x.FId == Int64.Parse(ModelDescArr[36])).Funit ,
                            FeatureId=0
                        });

                    }
                }
            }
            catch (Exception Ex)
            {
            }
        }

        public List<Domain.DTOs.ProductManagement.ProductionOrderWorkerDto> GetProductionOrderWorkers(int orderID)
        {
            return _sP_ProductionWorkers_SelectByOrderIDRepository.GetProductionOrderWorkers(orderID);
        }

        public void UpdateProductionOrderWorkers(List<Domain.DTOs.ProductManagement.ProductionWorkerOrderEditDto> workers )
        {
         //   string SqlInsert = "INSERT INTO ProductionWorkersOrder (OrderID, TransactionDate, WorkerID, OperationID, ItemProducedID, Quantity, Notes)
         //                                     VALUES (" + Convert.ToInt32(ViewState["OrderID"].ToString()) + ", '" + DateTime.Today + "', " + rcbWorker.SelectedValue + ", " + rcbWorkerCategory.SelectedValue + ", " + rcbItemProduced.SelectedValue + ", " + txtQuantity.Text + ", '" + txtNotes.Text + "' ) ";
         int orderID = workers.FirstOrDefault()?.OrderId.GetValueOrDefault()??0;
            var existWorkers= _productionWorkersOrderRepository.GetList(x=>x.OrderId == orderID);
            var removedWorkers = existWorkers
                .Where(Detail => !workers.Select(x => x.Id).Contains(Detail.Id)).ToList();
            var updatedWorkers = workers
                          .Where(Detail => existWorkers.Select(x => x.Id).Contains(Detail.Id)).ToList();

            removedWorkers.ForEach(x =>{ _productionWorkersOrderRepository.Delete(x.Id);});
            var newDetails = workers.Where(t => !existWorkers.Select(x => x.Id).Contains(t.Id)).ToList();
            //var maxID = 
            newDetails.ForEach(x => { x.OrderId = orderID; _productionWorkersOrderRepository.Add(_mapper.Map<ProductionWorkersOrder>(x)); });
            updatedWorkers.ForEach(x => { x.OrderId = orderID; _productionWorkersOrderRepository.Update(_mapper.Map<ProductionWorkersOrder>(x)); });
            _uow.SaveChange();
        }

        public List<Domain.DTOs.SP.SP_OrderItemsProduced_ByOrderIDDTO> GetOrderItemsProductByOrderID(int orderID)
        {
            return _sP_OrderItemsProduced_ByOrderIDRepository.GetOrderItemsProductByOrderID(orderID);
        }
    }
}

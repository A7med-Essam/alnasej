using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Core.Services.InventoryManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.Abstraction.Administration;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.DTOs.InventoryManagement.Count;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using Microsoft.EntityFrameworkCore;
using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment.SealseOrederRady;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;
using Microsoft.AspNetCore.Http;

namespace AlnaseejErp.Core.Services.SalesManagement.Implementation
{
    public class SalesOrdersReadyServices : ISalesordersReadyServices
    {
        private readonly ISPMainSystemRepository _sPMainSystemRepository;
        private readonly ISPSalesManagementRepository _sPSalesManagementRepository;
        private readonly ISPInventoryManagementRepository _sPInventoryManagementRepository;
        private readonly ISalesOrdersReadyDtlRepository _salesOrdersReadyDtlRepository;
        private readonly ISubAccountSystemRepository _subAccountSystemRepository;
        private readonly ICashRepository _cashRepository;
        private readonly IJournalHdrRepository _journalHdrRepository;
        private readonly ICostRepository _costRepository;
        private readonly IItemRepository _itemRepository;
        private readonly IItemsStoresRepository _itemsStoresRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly ISalesOrdersHdrRepository _salesOrdersHdrRepository;
        private readonly ITransReturnHDRRepository _transReturnHDRRepository;
        private readonly ICachTypeRepository _cachTypeRepository;
        private readonly IArApPrePaidRepository _arApPrePaidRepository;
        private readonly ICashTransRepository _cashTransRepository;
        private readonly IGLSettingsRepository _GeneralSettingsRepository;
        private readonly ITransferServices _transferServices;
        private readonly ICompanyRepository _companyRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly Tbluser _Currtbluser = new Tbluser();

        public SalesOrdersReadyServices(
            ISPMainSystemRepository sPMainSystemRepository,
            ISPSalesManagementRepository sPSalesManagementRepository,
            ISPInventoryManagementRepository sPInventoryManagementRepository,
            ISalesOrdersReadyDtlRepository salesOrdersReadyDtlRepository,
            ISubAccountSystemRepository subAccountSystemRepository,
            ICashRepository cashRepository,
            IJournalHdrRepository journalHdrRepository,
            ISalesOrdersHdrRepository salesOrdersHdrRepository,
            ITransReturnHDRRepository transReturnHDRRepository,
            IItemRepository itemRepository,
            IItemsStoresRepository itemsStoresRepository,
            ICustomerRepository customerRepository,
            ICachTypeRepository cachTypeRepository,
            ICashTransRepository cashTransRepository,
            IArApPrePaidRepository arApPrePaidRepository,
            ICostRepository costRepository,
            IGLSettingsRepository gLSettingsRepository,
            ICompanyRepository companyRepository,
            ITransferServices transferServices,
            IMapper mapper, IUnitOfWork uow)
        {
            _sPMainSystemRepository = sPMainSystemRepository;
            _sPInventoryManagementRepository = sPInventoryManagementRepository;
            _salesOrdersHdrRepository = salesOrdersHdrRepository;
            _cashRepository = cashRepository;
            _journalHdrRepository = journalHdrRepository;
            _subAccountSystemRepository = subAccountSystemRepository;
            _transReturnHDRRepository = transReturnHDRRepository;
            _salesOrdersReadyDtlRepository = salesOrdersReadyDtlRepository;
            _customerRepository = customerRepository;
            _itemRepository = itemRepository;
            _costRepository = costRepository;
            _cachTypeRepository = cachTypeRepository;
            _arApPrePaidRepository = arApPrePaidRepository;
            _cashTransRepository = cashTransRepository;
            _sPSalesManagementRepository = sPSalesManagementRepository;
            _itemsStoresRepository = itemsStoresRepository;
            _mapper = mapper;
            _GeneralSettingsRepository = gLSettingsRepository;
            _transferServices = transferServices;
            _uow = uow;
            _companyRepository = companyRepository;
            _Currtbluser.Userid = 1;
            _Currtbluser.BranchId = 1;
            _Currtbluser.Kadiid = 0;
        }

        #region Utilities
        private void ValidateInvoice(SalesOrderHdrUpdateDto salesOrderHdrUpdateDto)
        {
            /*note the tax is calculated after the discount is applied */
            /*
                1-ckeck totalPrice (sum(item.fprice*quantity)
                    *check disc percent
                2-check the vat Value 
                  //3-check netValueWithoutVAT
                 //4-check netPrice
            */
            // 1 - ckeck totalPrice(sum(item.fprice * quantity)
            var vatPercent = _GeneralSettingsRepository.Get(s => s.Active && !s.IsDeleted)?.Vatpercent;
            var summary = salesOrderHdrUpdateDto.InvoiceSummaryDto;
            var invTotalPrice = salesOrderHdrUpdateDto.salesOrderDtlUpdateDtos.Sum(s => (s.FPrice * (decimal)s.SoldQuantity));
            if (summary.TotalPrice != Convert.ToDouble(invTotalPrice))
                throw new BusinessException(StatusCodes.Status200OK, ErrorMessages.Incorrect_TotalPrice);
            

            // 2 - check the vat Value
            var invVatValue = summary.TotalPrice * Convert.ToDouble(vatPercent / 100);
            if (summary.Tax != Convert.ToDouble(vatPercent.Value))
                throw new BusinessException(StatusCodes.Status200OK, ErrorMessages.Incorrect_vat);

            // 3-check netValueWithoutVAT
            //var netValueWithoutVAT = summary.TotalPrice - summary.TaxValue;
            //if (summary.NetValueWithoutVAT != netValueWithoutVAT)
            //    throw new ApplicationException(((int)ErrorMessages.Invalide_NetValue).ToString());

            //// 4 - check netPrice
            //if (summary.NetPrice != (summary.TotalPrice - summary.TaxValue - summary.DiscVal))
            //    throw new ApplicationException(((int)ErrorMessages.Invalide_NetValue).ToString());
        }
        #endregion

        public async Task<List<CommonSimpleDTO>> GetItemListOfValues(int CashInvoiceType)
        {
            var userbranchstoresetting = await _sPMainSystemRepository.GetBranchStoreSettingByBranchID((int)_Currtbluser.BranchId);
            int readyStore = 0, readySubstore = 0;
            switch (CashInvoiceType)
            {
                case 2: // فاتوره نقديه اكسسوار 
                    readyStore = userbranchstoresetting.ReadyStoreID;
                    readySubstore = userbranchstoresetting.ReadySubStoreID;
                    break;
                case 6:// فاتوره نقديه قماش 
                    readyStore = userbranchstoresetting.RawStoreID;
                    readySubstore = userbranchstoresetting.RawSubStoreID;
                    break;
                default: return null;

            }
            var itemsStore = (await _sPSalesManagementRepository.GetStoreItems(1/*cuur user branch*/, readyStore, readySubstore)).OrderByDescending(x => x.FId);
            return _mapper.Map<List<CommonSimpleDTO>>(itemsStore.ToList());
        }
        
        public async Task<SP_StoreItemDto> GetItemByID(int CashInvoiceType, long itemID)
        {
            var userbranchstoresetting = await _sPMainSystemRepository.GetBranchStoreSettingByBranchID((int)_Currtbluser.BranchId);
            int readyStore = 0, readySubstore = 0;
            switch (CashInvoiceType)
            {
                case 2: // فاتوره نقديه اكسسوار 
                    readyStore = userbranchstoresetting.ReadyStoreID;
                    readySubstore = userbranchstoresetting.ReadySubStoreID;
                    break;
                case 6:// فاتوره نقديه قماش 
                    readyStore = userbranchstoresetting.RawStoreID;
                    readySubstore = userbranchstoresetting.RawSubStoreID;
                    break;
                default: return null;

            }
            var itemsStore = await _sPSalesManagementRepository.GetStoreItems(1/*cuur user branch*/, readyStore, readySubstore);
            return itemsStore.FirstOrDefault(i => i.FId == itemID);
        }

        public async Task<SalesOrderHdrDto> Save(SalesOrderHdrUpdateDto salesOrderHdrUpdateDto, UserInfoDTO userInfo)
        {
            try
            {
                ValidateInvoice(salesOrderHdrUpdateDto);
                var userBranchStoreSettings = await _sPMainSystemRepository.GetBranchStoreSettingByBranchID(userInfo.BranchId.Value);
                int readyStore = 0, readySubstore = 0;
                switch (salesOrderHdrUpdateDto.CashInvoiceType)
                {
                    case 2: // فاتوره نقديه اكسسوار 
                        readyStore = userBranchStoreSettings.ReadyStoreID;
                        readySubstore = userBranchStoreSettings.ReadySubStoreID;
                        break;
                    case 6:// فاتوره نقديه قماش 
                        readyStore = userBranchStoreSettings.RawStoreID;
                        readySubstore = userBranchStoreSettings.RawSubStoreID;
                        break;
                    default:
                        throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.CashInvoiceTypeError);
                }

                var itemstores = await _sPSalesManagementRepository.GetStoreItems(userInfo.BranchId.Value, readyStore, readySubstore);
                int maxId = _salesOrdersHdrRepository.GetAll().Max(s => s.FInvId) + 1;
                var salesOrderHdr = new TblSalesOrderHdr()
                {
                    FInvId = maxId,
                    FType = 27,
                    FDate = System.DateTime.Now.Date,
                    FCustomerId = salesOrderHdrUpdateDto.CustomerId,
                    FUserId = userInfo.Userid,
                    FPlayer = userInfo.Userid,
                    FBranchId = userInfo.BranchId.Value,
                    FStoreId = readyStore,
                    FSubStoreId = readySubstore,
                    CashId = userBranchStoreSettings.CashID,
                    CashType = salesOrderHdrUpdateDto.CashType,
                    FDescription = salesOrderHdrUpdateDto.Description,
                    FTotal = (decimal)salesOrderHdrUpdateDto.InvoiceSummaryDto.TotalPrice,
                    FValue = (float)salesOrderHdrUpdateDto.InvoiceSummaryDto.TotalPrice,
                    FDiscount = (float)salesOrderHdrUpdateDto.InvoiceSummaryDto.DiscountPercent,
                    FDiscVal = (float)salesOrderHdrUpdateDto.InvoiceSummaryDto.DiscVal,
                    FTax = (float)salesOrderHdrUpdateDto.InvoiceSummaryDto.Tax,
                    FTaxVal = (float)salesOrderHdrUpdateDto.InvoiceSummaryDto.TaxValue,
                    FInvValue = salesOrderHdrUpdateDto.InvoiceSummaryDto.NetPrice,
                    FInvPaid = (decimal)salesOrderHdrUpdateDto.InvoiceSummaryDto.NetPrice,
                    TblSalesOrderDtlgls = new List<TblSalesOrderDtlgl>()
                };

                float costRate = 0;
                foreach (var item in salesOrderHdrUpdateDto.salesOrderDtlUpdateDtos)
                {
                    costRate = _costRepository.GetAll(c => c.FActive && c.FItemId == item.FItemCode).Select(c => c.FCostRate).DefaultIfEmpty().Sum();
                    salesOrderHdr.TblSalesOrderDtlgls.Add(new TblSalesOrderDtlgl
                    {
                        FInvId = maxId,
                        FItemCode = item.FItemCode,
                        FUnitId = itemstores.FirstOrDefault(i => i.FId == item.FItemCode).Funit ?? 0,
                        FeatureId = 0,
                        FQuantity = item.SoldQuantity,
                        FPrice = item.FPrice,
                        CostRate = costRate,
                        FRest = 1
                    });
                }

                await _salesOrdersHdrRepository.AddAsync(salesOrderHdr);
                if (await _uow.SaveChangeAsync() > 0)
                {
                    var result = _mapper.Map<SalesOrderHdrDto>(salesOrderHdr);
                    result.SalesOrderDtlDtos.ToList().ForEach(i => { i.ItemName = _itemRepository.Get(item => item.FId == i.ItemCode)?.FName; });
                    var customer = await _customerRepository.GetAsync(c => c.FId == result.CustomerId);
                    result.CustomerName = customer.FName;
                    result.CustomerMobile = customer.FMobile;
                    return result;
                }
                else
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Failed);
            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Failed);
            }
        }

        public async Task<PaginationObject<SalesOrderHdrSearchReturnDto>> SalesOrderHdrSearh(int? invID, string customerName, string customerMobile, DateTime? date, int pageNum, int pageSize)
        {
            try
            {
                int Skip = (pageNum - 1) * pageSize;
                var customers = await _customerRepository.GetAllAsync(c => c.FName.Contains(customerName ?? c.FName) && c.FMobile.Contains(customerMobile ?? c.FMobile));
                if (customers == null)
                    return null;

                var SalesOrderHdrEntities = _salesOrdersHdrRepository.GetAll(s => !s.FDeleted && s.FType == 27
                   && s.FInvId == (invID ?? s.FInvId)
                   && s.FDate.Date == (date ?? s.FDate.Date)
                   && customers.Any(c => c.FId == s.FCustomerId))
                    .Select(x => new SalesOrderHdrSearchReturnDto
                    {
                        CustomerId = x.FCustomerId,
                        Date = x.FDate,
                        InvId = x.FInvId,
                        Posted = x.FTransed,
                        Value = x.FInvValue,
                        CustomerName = customers.FirstOrDefault(c => c.FId == x.FCustomerId).FName,
                        CustomerMobile = customers.FirstOrDefault(c => c.FId == x.FCustomerId).FMobile
                    });
                var x = SalesOrderHdrEntities.OrderByDescending(x=>x.Date);
                return Shared.Helpers.PaginationHelper.Create(x.AsQueryable(), pageNum, pageSize);
            }
            catch (Exception Ex)
            {

                return null;
            }
        }

        public SalesOrderHdrDto GetSalesOrderReadyByID(int invID)
        {
            try
            {
                var salesOrderHdr = _salesOrdersHdrRepository.GetAll(s => s.FInvId == invID)
                    .Include(s => s.FCustomer)
                    .Include(s => s.TblSalesOrderDtlgls).ThenInclude(s => s.FItemCodeNavigation).FirstOrDefault();

                if (salesOrderHdr == null)
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_NotFound_Order);

                var salesOrderHdrDto = _mapper.Map<SalesOrderHdrDto>(salesOrderHdr);
                if(salesOrderHdrDto != null)
                {
                    var company = _companyRepository.Get(x => x.Active && !x.IsDeleted);
                    salesOrderHdrDto.TaxNo = company?.TaxNo;
                    TLVQRCode tLVQRCode = new TLVQRCode(company?.ArabicName, company?.TaxNo, salesOrderHdr.FDate, (double)salesOrderHdr.FTotal, salesOrderHdr.FTaxVal);
                    salesOrderHdrDto.QRCode = tLVQRCode.toQrCode();
                }
                return salesOrderHdrDto;
            }
            catch (Exception ex)
            {
                if (ex is BusinessException businessException)
                    throw;
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Failed);
            }
        }

        public async Task<bool> Update(SalesOrderHdrUpdateDto salesOrderHdrUpdateDto, int CashInvoiceType)
        {
            try
            {

                var salesOrderEntity = await _salesOrdersHdrRepository.GetIncludesAsync(s => s.FInvId == salesOrderHdrUpdateDto.InvId);
                if (salesOrderEntity == null)
                    return false;
                salesOrderEntity.FDescription = salesOrderHdrUpdateDto.Description;
                salesOrderEntity.CashType = salesOrderHdrUpdateDto.CashType;
                salesOrderEntity.FCustomerId = salesOrderHdrUpdateDto.CustomerId;
                var userbranchstoresetting = await _sPMainSystemRepository.GetBranchStoreSettingByBranchID((int)_Currtbluser.BranchId);
                int readyStore = 0, readySubstore = 0;
                switch (CashInvoiceType)
                {
                    case 2: // فاتوره نقديه اكسسوار 
                        readyStore = userbranchstoresetting.ReadyStoreID;
                        readySubstore = userbranchstoresetting.ReadySubStoreID;
                        break;
                    case 6:// فاتوره نقديه قماش 
                        readyStore = userbranchstoresetting.RawStoreID;
                        readySubstore = userbranchstoresetting.RawSubStoreID;
                        break;
                    default: return false;

                }
                var itemstores = await _sPSalesManagementRepository.GetStoreItems(1/*cuur user branch*/, readyStore, readySubstore);
                var salesOrderDtlEntities = await _salesOrdersReadyDtlRepository.GetAllAsync(s => s.FInvId == salesOrderHdrUpdateDto.InvId);
                _salesOrdersReadyDtlRepository.DeleteRange(salesOrderDtlEntities);
                // set default values 
                foreach (var item in salesOrderHdrUpdateDto.salesOrderDtlUpdateDtos)
                {
                    var cost = _costRepository.GetAll(c => c.FActive && c.FItemId == item.FItemCode);
                    float costRate = cost != null ? cost.Sum(c => c.FCostRate) : 0;
                    salesOrderEntity.TblSalesOrderDtlgls.Add(new TblSalesOrderDtlgl
                    {
                        FInvId = salesOrderEntity.FInvId,
                        FItemCode = item.FItemCode,
                        FUnitId = (int)itemstores.First(i => i.FId == item.FItemCode).Funit,
                        FeatureId = 0,
                        FQuantity = item.SoldQuantity,
                        FPrice = item.FPrice,
                        CostRate = costRate,
                        FRest = 1
                    }
                         );
                }

                await _salesOrdersHdrRepository.UpdateAsync(salesOrderEntity);
                return await _uow.SaveChangeAsync() > 0;

            }
            catch (System.Exception ex)
            {

                throw;

            }


        }

        public async Task<bool> Post(PostSalesOrderDto postSalesOrderDto, int branchId)
        {
            try
            {
                var salesOrderEntity = await _salesOrdersHdrRepository.GetIncludesAsync(s => s.FInvId == postSalesOrderDto.InvId && !s.FTransed && !s.FDeleted, inc => inc.TblSalesOrderDtlgls);
                if (salesOrderEntity == null)
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_NotFound_Order);

                SalesOrderHdrUpdateDto salesOrderHdrUpdateDto = _mapper.Map<SalesOrderHdrUpdateDto>(salesOrderEntity);
                var userbranchstoresetting = await _sPMainSystemRepository.GetBranchStoreSettingByBranchID((int)_Currtbluser.BranchId);
                int readyStore = 0, readySubstore = 0; string readyStoreAccount = "0";
                double CostValue = 0;

                switch (postSalesOrderDto.CashInvoiceType)
                {
                    case 2: // فاتوره نقديه اكسسوار 
                        readyStore = userbranchstoresetting.ReadyStoreID;
                        readySubstore = userbranchstoresetting.ReadySubStoreID;
                        readyStoreAccount = userbranchstoresetting.ReadyStoreAccount;
                        break;
                    case 6:// فاتوره نقديه قماش 
                        readyStore = userbranchstoresetting.RawStoreID;
                        readySubstore = userbranchstoresetting.RawSubStoreID;
                        readyStoreAccount = userbranchstoresetting.RawStoreAccount;
                        break;
                    default:
                        throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.CashInvoiceTypeError);
                }

                //var itemstores = await _sPSalesManagementRepository.GetStoreItems(branchId, readyStore, readySubstore);
                //var items = new List<TblItem>();
                //foreach (var item in itemstores)
                //{
                //    items.Add(_itemRepository.Get(i => i.FId == item.FId));
                //}

                int ItemPoints = 0;
                // Check the existance of the item in providing store and check for available quantitiy.
                foreach (var item in salesOrderHdrUpdateDto.salesOrderDtlUpdateDtos)
                {
                    // var itemInStore = items.FirstOrDefault(i => i.FId == item.FItemCode);
                    var itemInStore = GetStoreItem(item.FItemCode, branchId, readyStore, readySubstore);
                    if (itemInStore != null)
                    {
                        ItemPoints += itemInStore.ItemPoints;
                        if (!itemInStore.FService ?? false)
                        {
                            if (item.SoldQuantity > itemInStore.fQuantity)
                            {
                                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Not_Enough_Balance);
                                //return new Tuple<bool, string>(false, "Item : " + item.FItemCode + " does not has enough balance");
                            }
                        }
                    }
                    else
                    {
                        throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Not_Enough_Balance);
                        //return new Tuple<bool, string>(false, "Item : " + item.FItemCode + " does not has enough balance");
                    }
                }

                // update salesOrderEntity
                salesOrderEntity.FTransed = true;
                salesOrderEntity.TransDate = DateTime.Now;
                //evaluating cost value and update Item Store
                foreach (var item in salesOrderHdrUpdateDto.salesOrderDtlUpdateDtos)
                {
                    var salesOrderDtlEntity = salesOrderEntity.TblSalesOrderDtlgls.First(tdl => tdl.InvoiceOrder == item.InvoiceOrder);
                    CostValue += item.SoldQuantity * salesOrderDtlEntity.CostRate;
                    await _transferServices.UpdateItemStore(item.FItemCode, readyStore, readySubstore, (int)_Currtbluser.BranchId, 0, (-item.SoldQuantity));
                }

                string JournalNotes = "Cash Invoice";
                int JournalHdrMaxID = _journalHdrRepository.GetAll().Max(j => j.FId) + 1;
                long serialMaxID = _journalHdrRepository.GetAll().Max(j => j.Serial) + 1;
               
                // add JournalHdr and JournalDtls
                var tblJournalHdr = new TblJournalHdr()
                {
                    FId = JournalHdrMaxID,
                    TransactionTypeId = 5,
                    Serial = serialMaxID,
                    FEntryId = salesOrderHdrUpdateDto.InvId.ToString(),
                    FEntryDate = DateTime.Now.Date,
                    FJournalType = 5,
                    FCompId = 1,
                    FBranchId = branchId,
                    FNotes = JournalNotes + " " + salesOrderHdrUpdateDto.InvId.ToString(),
                    FSaverMan = (int)_Currtbluser.Kadiid, //currentUser.kadiid
                    FTotalD = (decimal)salesOrderHdrUpdateDto.InvoiceSummaryDto.NetPrice + (decimal)CostValue,
                    FTotalC = (decimal)salesOrderHdrUpdateDto.InvoiceSummaryDto.NetPrice + (decimal)CostValue,
                    FAccSystem = 1,
                    FSaveDate = DateTime.Now.Date,
                    FEditDate = DateTime.Now.Date,
                    FOkDate = DateTime.Now.Date,
                };
                if (salesOrderHdrUpdateDto.InvoiceSummaryDto.DiscVal == 0)
                {
                    // tblJournalDtl (CashBox Account)
                    tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                    {
                        FId = 1,
                        FJournalId = JournalHdrMaxID,
                        FAccountId = Convert.ToInt64(userbranchstoresetting.PayAccount),
                        FDocId = JournalNotes + " " + salesOrderHdrUpdateDto.InvId.ToString(),
                        FDocDate = DateTime.Now.Date,
                        FDeptLoc = (decimal)salesOrderHdrUpdateDto.InvoiceSummaryDto.NetPrice,
                        FCrdtLoc = 0,
                        FCurrencyId = 1,
                        CostCenterId = 0,
                        Documented = true

                    });
                    if (postSalesOrderDto.CashInvoiceType == 2)
                    {
                        //tblJournalDtl (Ready Sales Revenue Account)
                        tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                        {
                            FId = 2,
                            FJournalId = JournalHdrMaxID,
                            FAccountId = _subAccountSystemRepository.Get(sub => sub.FId == 0 && sub.FSubId == 4).FAccountNo,
                            FDocId = JournalNotes + " " + salesOrderHdrUpdateDto.InvId.ToString(),
                            FDocDate = DateTime.Now.Date,
                            FDeptLoc = 0,
                            FCrdtLoc = (decimal)salesOrderHdrUpdateDto.InvoiceSummaryDto.TotalPrice,
                            FCurrencyId = 1,
                            CostCenterId = userbranchstoresetting.CostCenterID,
                            Documented = true
                        });
                    }
                    else if (postSalesOrderDto.CashInvoiceType == 6)
                    {
                        // tblJournalDtl (Fabric Sales Revenue Account)
                        tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                        {
                            FId = 2,
                            FJournalId = JournalHdrMaxID,
                            FAccountId = _subAccountSystemRepository.Get(sub => sub.FId == 0 && sub.FSubId == 7).FAccountNo,
                            FDocId = JournalNotes + " " + salesOrderHdrUpdateDto.InvId.ToString(),
                            FDocDate = DateTime.Now.Date,
                            FDeptLoc = 0,
                            FCrdtLoc = (decimal)salesOrderHdrUpdateDto.InvoiceSummaryDto.TotalPrice,
                            FCurrencyId = 1,
                            CostCenterId = userbranchstoresetting.CostCenterID,
                            Documented = true
                        });
                    }

                    //tblJournalDtl (Sales VAT Account)
                    tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                    {
                        FId = 3,
                        FJournalId = JournalHdrMaxID,
                        FAccountId = userbranchstoresetting.VATAccountID,
                        FDocId = JournalNotes + " " + salesOrderHdrUpdateDto.InvId.ToString(),
                        FDocDate = DateTime.Now.Date,
                        FDeptLoc = 0,
                        FCrdtLoc = (decimal)salesOrderHdrUpdateDto.InvoiceSummaryDto.TaxValue,
                        FCurrencyId = 1,
                        CostCenterId = 0,
                        Documented = true
                    });
                    if (postSalesOrderDto.CashInvoiceType == 2)
                    {
                        // tblJournalDtl (Ready Sales Cost Account)
                        tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                        {
                            FId = 4,
                            FJournalId = JournalHdrMaxID,
                            FAccountId = _subAccountSystemRepository.Get(sub => sub.FId == 0 && sub.FSubId == 5).FAccountNo,
                            FDocId = JournalNotes + " " + salesOrderHdrUpdateDto.InvId.ToString(),
                            FDocDate = DateTime.Now.Date,
                            FDeptLoc = (decimal)CostValue,
                            FCrdtLoc = 0,
                            FCurrencyId = 1,
                            CostCenterId = userbranchstoresetting.CostCenterID,
                            Documented = true
                        });
                    }
                    else if (postSalesOrderDto.CashInvoiceType == 6)
                    {
                        //tblJournalDtl (Fabric Sales Cost Account)
                        tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                        {
                            FId = 4,
                            FJournalId = JournalHdrMaxID,
                            FAccountId = _subAccountSystemRepository.Get(sub => sub.FId == 0 && sub.FSubId == 8).FAccountNo,
                            FDocId = JournalNotes + " " + salesOrderHdrUpdateDto.InvId.ToString(),
                            FDocDate = DateTime.Now.Date,
                            FDeptLoc = (decimal)CostValue,
                            FCrdtLoc = 0,
                            FCurrencyId = 1,
                            CostCenterId = userbranchstoresetting.CostCenterID,
                            Documented = true

                        });
                    }

                    //tblJournalDtl (Store Account)
                    tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                    {
                        FId = 5,
                        FJournalId = JournalHdrMaxID,
                        FAccountId = Int64.Parse(readyStoreAccount),
                        FDocId = JournalNotes + " " + salesOrderHdrUpdateDto.InvId.ToString(),
                        FDocDate = DateTime.Now.Date,
                        FDeptLoc = 0,
                        FCrdtLoc = (decimal)CostValue,
                        FCurrencyId = 1,
                        CostCenterId = 0,
                        Documented = true

                    });
                }
                else if (salesOrderHdrUpdateDto.InvoiceSummaryDto.DiscVal > 0)
                {
                    // tblJournalDtl (CashBox Account)
                    tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                    {
                        FId = 1,
                        FJournalId = JournalHdrMaxID,
                        FAccountId = Convert.ToInt64(userbranchstoresetting.PayAccount),  //Currentbss.PayAccount
                        FDocId = JournalNotes + " " + salesOrderHdrUpdateDto.InvId.ToString(),
                        FDocDate = DateTime.Now.Date,
                        FDeptLoc = (decimal)salesOrderHdrUpdateDto.InvoiceSummaryDto.NetPrice,
                        FCrdtLoc = 0,
                        FCurrencyId = 1,
                        CostCenterId = 0,
                        Documented = true
                    });

                    // tblJournalDtl (Discount Account)
                    tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                    {
                        FId = 2,
                        FJournalId = JournalHdrMaxID,
                        FAccountId = userbranchstoresetting.DiscountAccountID,  //Currentbss.PayAccount
                        FDocId = JournalNotes + " " + salesOrderHdrUpdateDto.InvId.ToString(),
                        FDocDate = DateTime.Now.Date,
                        FDeptLoc = (decimal)salesOrderHdrUpdateDto.InvoiceSummaryDto.DiscVal,
                        FCrdtLoc = 0,
                        FCurrencyId = 1,
                        CostCenterId = userbranchstoresetting.CostCenterID,
                        Documented = true
                    });
                    if (postSalesOrderDto.CashInvoiceType == 2)
                    {
                        // tblJournalDtl (Ready Sales Revenue Account)
                        tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                        {
                            FId = 3,
                            FJournalId = JournalHdrMaxID,
                            FAccountId = _subAccountSystemRepository.Get(sub => sub.FId == 0 && sub.FSubId == 4).FAccountNo,
                            FDocId = JournalNotes + " " + salesOrderHdrUpdateDto.InvId.ToString(),
                            FDocDate = DateTime.Now.Date,
                            FDeptLoc = 0,
                            FCrdtLoc = (decimal)salesOrderHdrUpdateDto.InvoiceSummaryDto.TotalPrice,
                            FCurrencyId = 1,
                            CostCenterId = userbranchstoresetting.CostCenterID,
                            Documented = true
                        });
                    }

                    else if (postSalesOrderDto.CashInvoiceType == 6)
                    {
                        // tblJournalDtl (Fabric Sales Revenue Account)
                        tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                        {
                            FId = 3,
                            FJournalId = JournalHdrMaxID,
                            FAccountId = _subAccountSystemRepository.Get(sub => sub.FId == 0 && sub.FSubId == 7).FAccountNo,
                            FDocId = JournalNotes + " " + salesOrderHdrUpdateDto.InvId.ToString(),
                            FDocDate = DateTime.Now.Date,
                            FDeptLoc = 0,
                            FCrdtLoc = (decimal)salesOrderHdrUpdateDto.InvoiceSummaryDto.TotalPrice,
                            FCurrencyId = 1,
                            CostCenterId = userbranchstoresetting.CostCenterID,
                            Documented = true
                        });
                    }

                    // tblJournalDtl (Sales VAT Account)
                    tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                    {
                        FId = 4,
                        FJournalId = JournalHdrMaxID,
                        FAccountId = userbranchstoresetting.VATAccountID,
                        FDocId = JournalNotes + " " + salesOrderHdrUpdateDto.InvId.ToString(),
                        FDocDate = DateTime.Now.Date,
                        FDeptLoc = 0,
                        FCrdtLoc = (decimal)salesOrderHdrUpdateDto.InvoiceSummaryDto.TaxValue,
                        FCurrencyId = 1,
                        CostCenterId = 0,
                        Documented = true
                    });
                    if (postSalesOrderDto.CashInvoiceType == 2)
                    {
                        // tblJournalDtl (Ready Sales Cost Account)
                        tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                        {
                            FId = 5,
                            FJournalId = JournalHdrMaxID,
                            FAccountId = _subAccountSystemRepository.Get(sub => sub.FId == 0 && sub.FSubId == 5).FAccountNo,
                            FDocId = JournalNotes + " " + salesOrderHdrUpdateDto.InvId.ToString(),
                            FDocDate = DateTime.Now.Date,
                            FDeptLoc = (decimal)CostValue,
                            FCrdtLoc = 0,
                            FCurrencyId = 1,
                            CostCenterId = userbranchstoresetting.CostCenterID,
                            Documented = true
                        });
                    }
                    else if (postSalesOrderDto.CashInvoiceType == 6)
                    {
                        // tblJournalDtl (Fabric Sales Cost Account)
                        tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                        {
                            FId = 5,
                            FJournalId = JournalHdrMaxID,
                            FAccountId = _subAccountSystemRepository.Get(sub => sub.FId == 0 && sub.FSubId == 8).FAccountNo,
                            FDocId = JournalNotes + " " + salesOrderHdrUpdateDto.InvId.ToString(),
                            FDocDate = DateTime.Now.Date,
                            FDeptLoc = (decimal)CostValue,
                            FCrdtLoc = 0,
                            FCurrencyId = 1,
                            CostCenterId = userbranchstoresetting.CostCenterID,
                            Documented = true
                        });
                    }

                    //tblJournalDtl (Store Account)
                    tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                    {
                        FId = 6,
                        FJournalId = JournalHdrMaxID,
                        FAccountId = Int64.Parse(readyStoreAccount),
                        FDocId = JournalNotes + " " + salesOrderHdrUpdateDto.InvId.ToString(),
                        FDocDate = DateTime.Now.Date,
                        FDeptLoc = 0,
                        FCrdtLoc = (decimal)CostValue,
                        FCurrencyId = 1,
                        CostCenterId = 0,
                        Documented = true
                    });
                }

                await _journalHdrRepository.AddAsync(tblJournalHdr);
                salesOrderEntity.JournalId = JournalHdrMaxID;
                // Get Item Points
                // int ItemPoints = 0;
                // salesOrderHdrUpdateDto.salesOrderDtlUpdateDtos.ToList()
                    //.ForEach(i => { ItemPoints += items.FirstOrDefault(i2 => i2.FId == i.FItemCode).FHighPoint ?? 0; });

                var customer = await _customerRepository.GetAllAsync(c => c.FId == salesOrderHdrUpdateDto.CustomerId);
                customer.ToList().ForEach(c => { c.CommPercent += ItemPoints; });
                await _customerRepository.UpdateRangeAsync(customer);
                // tblCashTrans
                var cashtranmaxid = _cashTransRepository.GetAll().Max(c => c.FId) + 1;
                var cashtranserialmax = _cashTransRepository.GetAll().Max(c => c.Serial) + 1;
                string CashNotes = "Cash Invoice : " + salesOrderHdrUpdateDto.InvId.ToString();
                var TblCashTranEntity = new TblCashTran()
                {
                    FId = cashtranmaxid,
                    Serial = cashtranserialmax,
                    FBranchId = 1,
                    FCashId = userbranchstoresetting.CashID,
                    FCurId = 1,
                    FValue = (decimal)salesOrderHdrUpdateDto.InvoiceSummaryDto.NetPrice,
                    FRate = 1,
                    FLocalValue = (decimal)salesOrderHdrUpdateDto.InvoiceSummaryDto.NetPrice,
                    FDate = DateTime.Now,
                    FNote = CashNotes,
                    FType = 1,
                    FBillNoReady = salesOrderHdrUpdateDto.InvId,
                    Acc1 = Convert.ToInt64(userbranchstoresetting.PayAccount),
                    Acc2 = userbranchstoresetting.SalesAccountID,
                    CustId = salesOrderHdrUpdateDto.CustomerId,
                    AuditDate = DateTime.Now,
                    Gl = true,
                    GlType = 1,
                    SubType = salesOrderHdrUpdateDto.CashType
                };
                await _cashTransRepository.AddAsync(TblCashTranEntity);
                var TblcashEntity = _cashRepository.Get(x => x.FId == userbranchstoresetting.CashID);
                TblcashEntity.FCurBlnc += (float)salesOrderHdrUpdateDto.InvoiceSummaryDto.NetPrice;
                await _cashRepository.UpdateAsync(TblcashEntity);
                // ArApPrePaid
                int PrePaidMaxID = _arApPrePaidRepository.GetAll().Max(c => c.Id) + 1;
                var arApPrePaid = new ArApPrePaid()
                {
                    Id = PrePaidMaxID,
                    BranchId = (int)_Currtbluser.BranchId,//curr user branch 
                    CashId = userbranchstoresetting.CashID,
                    FCurCode = 1,
                    Val = salesOrderHdrUpdateDto.InvoiceSummaryDto.NetPrice,
                    Rate = 1,
                    FDate = DateTime.Now,
                    Notes = CashNotes,
                    Type = 1,
                    ManSalesOrderReady = salesOrderHdrUpdateDto.InvId,
                    CustId = salesOrderHdrUpdateDto.CustomerId,
                    FDueDate = DateTime.Now,
                    AuditDate = DateTime.Now,
                    PayType = salesOrderHdrUpdateDto.CashType

                };
                await _arApPrePaidRepository.AddAsync(arApPrePaid);
                await _salesOrdersHdrRepository.UpdateAsync(salesOrderEntity);
                if (await _uow.SaveChangeAsync() > 0)
                    return true;
                else
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Failed);
            }
            catch (Exception ex)
            {
                if (ex is BusinessException businessException)
                    throw;
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_Posting);
            }
        }

        private SP_StoreItemDto GetStoreItem(long itemId, int branchId, int readyStore, int readySubStore)
        {
            List<int> itemTypes = new List<int>() { 1, 2, 3, 4, 7 };
            var storeItemDto = _itemsStoresRepository.GetAll(s => s.FItemId == itemId && s.FQuantity > 0 && s.FBranchId == branchId && s.FStoreId == readyStore && s.FSubStoreId == readySubStore)
                .Include(s => s.FItem).Where(s => !(s.FItem.FDeleted ?? false) && itemTypes.Contains(s.FItem.Fitemtype ?? 0)).AsNoTracking().ToList()
                .Select(s => new SP_StoreItemDto() { 
                    FId = s.FItem.FId,
                    FName = s.FItem.FName,
                    FNameA = s.FItem.FNameA,
                    FPackagePrice = s.FItem.FPackagePrice,
                    FService = s.FItem.FService,
                    Funit = s.FItem.Funit,
                    Sales = s.FItem.Sales,
                    fQuantity = s.FQuantity.HasValue ? (double)s.FQuantity : 0,
                    ItemPoints = s.FItem.FHighPoint ?? 0
                }).FirstOrDefault();

            return storeItemDto;
        }
       
        public async Task<bool> Delete(int FInvId)
        {
            try
            {
                var salesOrdersHdr = await _salesOrdersHdrRepository.GetAsync(t => t.FInvId == FInvId);
                if (salesOrdersHdr == null)
                    return false;
                if (salesOrdersHdr.FTransed)
                    return false;
                salesOrdersHdr.FDeleted = true;
                await _salesOrdersHdrRepository.UpdateAsync(salesOrdersHdr);
                var isDeleted = await _uow.SaveChangeAsync();
                return isDeleted > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<List<SP_TransReturnDto>> ShowReturnOrderReady(int invId)
        {
            var returnedReadyItems = await _sPSalesManagementRepository.GetTransReturnDTL_SelectBySalesInvoiceNo(invId);
            return returnedReadyItems;

        }

        public async Task<string> ReturnOrderReady(ReturndSalesOrderHdrDto returndSalesOrderHdrDto, int CashInvoiceType , UserInfoDTO userInfo)
        {

            try
            {
                var salesOrderEntity = await _salesOrdersHdrRepository.GetIncludesAsync(s => s.FInvId == returndSalesOrderHdrDto.InvId && s.FTransed, inc => inc.TblSalesOrderDtlgls);
                if (salesOrderEntity == null)
                    throw new Exception( "Salse oder not Exist Or not  Posted ");

                var userbranchstoresetting = await _sPMainSystemRepository.GetBranchStoreSettingByBranchID((int)userInfo.BranchId);
                int readyStore = 0, readySubstore = 0;
                string readyStoreAccount = "0";
                double CostValue = 0;

                switch (CashInvoiceType)
                {
                    case 2: // فاتوره نقديه اكسسوار 
                        readyStore = userbranchstoresetting.ReadyStoreID;
                        readySubstore = userbranchstoresetting.ReadySubStoreID;
                        readyStoreAccount = userbranchstoresetting.ReadyStoreAccount;

                        break;
                    case 6:// فاتوره نقديه قماش 
                        readyStore = userbranchstoresetting.RawStoreID;
                        readySubstore = userbranchstoresetting.RawSubStoreID;
                        readyStoreAccount = userbranchstoresetting.ReadyStoreAccount;

                        break;
                    default: throw new Exception("Plz  insert CashInvoiceType");

                }
                // items which exist in the chosen store 
                var itemstores = await _sPSalesManagementRepository.GetStoreItems(userInfo.BranchId.GetValueOrDefault(), readyStore, readySubstore);
                // full items
                var items = new List<TblItem>();
                //foreach (var item in itemstores)
                //{
                //    items.Add(_itemRepository.Get(i => i.FId == item.FId));
                //}
                items.AddRange(_itemRepository.GetList(i => itemstores.Select(x=>x.FId).Contains( i.FId)));

                var objReadyRevenue = _subAccountSystemRepository.Get(a => a.FId == 0 && a.FSubId == 4);
                var objReadyCost = _subAccountSystemRepository.Get(a => a.FId == 0 && a.FSubId == 5);
                var objReadyReturn = _subAccountSystemRepository.Get(a => a.FId == 0 && a.FSubId == 6);
                var objFabricsRevenue = _subAccountSystemRepository.Get(a => a.FId == 0 && a.FSubId == 7);
                var objFabricsCost = _subAccountSystemRepository.Get(a => a.FId == 0 && a.FSubId == 8);
                var objFabricsReturn = _subAccountSystemRepository.Get(a => a.FId == 0 && a.FSubId == 9);
                if (objReadyRevenue.FAccountNo > 0 && objReadyCost.FAccountNo > 0 && objReadyReturn.FAccountNo > 0 && objFabricsRevenue.FAccountNo > 0 && objFabricsCost.FAccountNo > 0 && objFabricsReturn.FAccountNo > 0)
                {
                    string Notes = "";
                    var TotalQuantity = returndSalesOrderHdrDto.returndSalesOrderDtlDtos.Sum(i => i.Quantity);
                    var TotalReturnedQuantity = returndSalesOrderHdrDto.returndSalesOrderDtlDtos.Sum(i => i.RetuningQuantity); ;
                    if (TotalReturnedQuantity == 0)
                    {
                        throw new Exception("Please Insert Returned Quantity ");

                    }
                    var MaxHdrID = _transReturnHDRRepository.GetAll().Sum(i => i.FId) + 1;
                    var MaxSerial = _transReturnHDRRepository.GetAll().Sum(i => i.Serial) + 1;
                    var tblTransReturnHDR = new TblTransReturnHdr()
                    {
                        FId = MaxHdrID,
                        Serial = MaxSerial,
                        BranchId = (int)userInfo.BranchId.GetValueOrDefault(),// curr user branch
                        StoreIn = readyStore,
                        SubStoreIn = readySubstore,
                        ReturnTypeId = 27,
                        TransDate = returndSalesOrderHdrDto.Date,
                        CashId = userbranchstoresetting.CashID,
                        CustomerId = salesOrderEntity.FCustomerId,
                        Description = returndSalesOrderHdrDto.Description,
                        SalesInvoiceNo = returndSalesOrderHdrDto.InvId,
                        UserId = (int)userInfo.Userid,//curr user id
                        Posted = true
                    };
                    // check the existance of the item in providing store and check for available quantitiy
                    float TotalReturnCost = 0;
                    foreach (var item in returndSalesOrderHdrDto.returndSalesOrderDtlDtos)
                    {
                        var itemInStore = items.FirstOrDefault(i => i.FId == item.ItemCode);
                        if (itemInStore != null)
                        {

                            var itemInSalseDtlEntity = salesOrderEntity.TblSalesOrderDtlgls.First(i => i.InvoiceOrder == item.InvoiceOrder);
                            var ItemCost = itemInSalseDtlEntity.CostRate / itemInSalseDtlEntity.FQuantity;
                            if (item.RetuningQuantity > 0)
                            {
                                if (item.RetuningQuantity <= item.Quantity - item.ReturnedQuantity)
                                {
                                    tblTransReturnHDR.TblTransReturnDtls.Add(new TblTransReturnDtl
                                    {
                                        TransId = MaxHdrID,
                                        ItemId = item.ItemCode,
                                        UnitId = itemInSalseDtlEntity.FUnitId,
                                        FeatureId = 0,
                                        Quantity = item.Quantity,
                                        Price = (float)item.price,
                                        CostRate = ItemCost
                                    });
                                    salesOrderEntity.TblSalesOrderDtlgls.First(i => i.InvoiceOrder == item.InvoiceOrder).ManualQuantity += item.RetuningQuantity;
                                    _sPInventoryManagementRepository.UpdateItemStore("UpdateItemStore {0},{1},{2},{3},{4},{5}", new object[] {
                                        item.ItemCode,
                                        readyStore,
                                        readySubstore,
                                        userInfo.BranchId.GetValueOrDefault(),// curr branch 
                                        0,
                                        item.RetuningQuantity });

                                    TotalReturnCost += item.ReturnedQuantity * ItemCost;
                                }
                                else
                                {
                                    throw new Exception( "The Returned Quantity Not Valid For Item No : " + item.ItemCode);
                                }
                            }

                        }
                        else
                        {
                            throw new Exception("Item : " + item.ItemCode + " does not has enough balance");
                        }


                    }
                    await _transReturnHDRRepository.AddAsync(tblTransReturnHDR);
                    Notes = "Return Sales Invoice No :" + MaxHdrID + " For Cash Invoice No : " + returndSalesOrderHdrDto.InvId;
                    int JournalHdrMaxID = _journalHdrRepository.GetAll().Max(j => j.FId) + 1;
                    long serialMaxID = _journalHdrRepository.GetAll().Max(j => j.Serial) + 1;
                    //tblJournalHdr
                    var tblJournalHdr = new TblJournalHdr()
                    {
                        FId = JournalHdrMaxID,
                        TransactionTypeId = 12,
                        Serial = serialMaxID,
                        FEntryId = MaxHdrID.ToString(),
                        FEntryDate = DateTime.Now.Date,
                        FJournalType = 1,
                        FCompId = 1,
                        FBranchId = (int)userInfo.BranchId,//currbranch
                        FAccSystem = 1,
                        FNotes = Notes,
                        FSaverMan = (int)userInfo.Kadiid, //currentUser.kadiid
                        Manual = false,

                    };
                    float CustomerValue = 0;
                    float SalesValue = 0;
                    float VatValue = 0;
                    float DiscountValue = 0;
                    var TotalReturnValue = returndSalesOrderHdrDto.returndSalesOrderDtlDtos.Sum(i => (decimal)i.ReturnedQuantity * i.price);
                    if (salesOrderEntity.FDiscVal == 0)
                    {
                        CustomerValue = (float)TotalReturnValue;
                        SalesValue = (float)TotalReturnValue * 100 / (100 + salesOrderEntity.FTax);
                        VatValue = (float)TotalReturnValue * salesOrderEntity.FTax / (100 + salesOrderEntity.FTax);
                        CostValue = TotalReturnCost;
                    }
                    else if (salesOrderEntity.FDiscVal > 0)
                    {
                        var ItemDiscount = salesOrderEntity.FDiscVal / TotalQuantity;
                        SalesValue = (float)TotalReturnValue * 100 / (100 + salesOrderEntity.FTax);
                        DiscountValue = ItemDiscount * TotalReturnedQuantity;
                        VatValue = (SalesValue - DiscountValue) * salesOrderEntity.FTax / 100;
                        CustomerValue = SalesValue - DiscountValue + VatValue;
                        CostValue = TotalReturnCost;
                    }
                    if (salesOrderEntity.FDiscVal == 0)
                    {


                        if (CashInvoiceType == 2)
                        {
                            //tblJournalDtl (Ready Sales Return Account)
                            tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                            {
                                FId = 1,
                                FJournalId = JournalHdrMaxID,
                                FAccountId = _subAccountSystemRepository.Get(sub => sub.FId == 0 && sub.FSubId == 6).FAccountNo,
                                FSubAcc = "",
                                FDocId = Notes,
                                FDocDate = returndSalesOrderHdrDto.Date,
                                FDeptLoc = (decimal)SalesValue,
                                FCrdtLoc = 0,
                                FDeptFrgn = 0,
                                FCrdtFrgn = 0,
                                FCurrencyId = 1,//(Select fCurCode FROM tblCurrency  Where fcurstatus = 1)
                                Cc = 0,
                                Cc2 = 0,
                                FRate = 1,
                                Documented = true

                            });

                        }
                        else if (CashInvoiceType == 6)
                        {
                            //tblJournalDtl (Fabric Sales Return Account)
                            tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                            {
                                FId = 1,
                                FJournalId = JournalHdrMaxID,
                                FAccountId = _subAccountSystemRepository.Get(sub => sub.FId == 0 && sub.FSubId == 9).FAccountNo,
                                FSubAcc = "",
                                FDocId = Notes,
                                FDocDate = returndSalesOrderHdrDto.Date,
                                FDeptLoc = (decimal)SalesValue,
                                FCrdtLoc = 0,
                                FDeptFrgn = 0,
                                FCrdtFrgn = 0,
                                FCurrencyId = 1,//(Select fCurCode FROM tblCurrency  Where fcurstatus = 1)
                                Cc = 0,
                                Cc2 = 0,
                                FRate = 1,
                                Documented = true

                            });

                        }

                        //tblJournalDtl (Sales VAT Account)
                        tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                        {
                            FId = 2,
                            FJournalId = JournalHdrMaxID,
                            FAccountId = userbranchstoresetting.VATAccountID,
                            FSubAcc = "",
                            FDocId = Notes,
                            FDocDate = returndSalesOrderHdrDto.Date,
                            FDeptLoc = (decimal)VatValue,
                            FCrdtLoc = 0,
                            FDeptFrgn = 0,
                            FCrdtFrgn = 0,
                            FCurrencyId = 1,//(Select fCurCode FROM tblCurrency  Where fcurstatus = 1)
                            Cc = 0,
                            Cc2 = 0,
                            FRate = 1,
                            Documented = true

                        });
                        //tblJournalDtl (CashBox Account)
                        tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                        {
                            FId = 3,
                            FJournalId = JournalHdrMaxID,
                            FAccountId = Convert.ToInt64(userbranchstoresetting.PayAccount),
                            FSubAcc = "",
                            FDocId = Notes,
                            FDocDate = returndSalesOrderHdrDto.Date,
                            FDeptLoc = 0,
                            FCrdtLoc = (decimal)CustomerValue,
                            FDeptFrgn = 0,
                            FCrdtFrgn = 0,
                            FCurrencyId = 1,//(Select fCurCode FROM tblCurrency  Where fcurstatus = 1)
                            Cc = 0,
                            Cc2 = 0,
                            FRate = 1,
                            Documented = true

                        });
                        //tblJournalDtl (Store Account)
                        tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                        {
                            FId = 4,
                            FJournalId = JournalHdrMaxID,
                            FAccountId = Convert.ToInt64(readyStoreAccount),
                            FSubAcc = "",
                            FDocId = Notes,
                            FDocDate = returndSalesOrderHdrDto.Date,
                            FDeptLoc = (decimal)CostValue,
                            FCrdtLoc = 0,
                            FDeptFrgn = 0,
                            FCrdtFrgn = 0,
                            FCurrencyId = 1,//(Select fCurCode FROM tblCurrency  Where fcurstatus = 1)
                            Cc = 0,
                            Cc2 = 0,
                            FRate = 1,
                            Documented = true

                        });


                        if (CashInvoiceType == 2)
                        {
                            //tblJournalDtl (Ready Sales Cost Account)
                            tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                            {
                                FId = 5,
                                FJournalId = JournalHdrMaxID,
                                FAccountId = _subAccountSystemRepository.Get(sub => sub.FId == 0 && sub.FSubId == 5).FAccountNo,
                                FSubAcc = "",
                                FDocId = Notes,
                                FDocDate = returndSalesOrderHdrDto.Date,
                                FDeptLoc = 0,
                                FCrdtLoc = (decimal)CostValue,
                                FDeptFrgn = 0,
                                FCrdtFrgn = 0,
                                FCurrencyId = 1,//(Select fCurCode FROM tblCurrency  Where fcurstatus = 1)
                                Cc = 0,
                                Cc2 = 0,
                                FRate = 1,
                                Documented = true

                            });

                        }
                        else if (CashInvoiceType == 6)
                        {
                            //tblJournalDtl (Fabric Sales Cost Account)
                            tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                            {
                                FId = 5,
                                FJournalId = JournalHdrMaxID,
                                FAccountId = _subAccountSystemRepository.Get(sub => sub.FId == 0 && sub.FSubId == 8).FAccountNo,
                                FSubAcc = "",
                                FDocId = Notes,
                                FDocDate = returndSalesOrderHdrDto.Date,
                                FDeptLoc = 0,
                                FCrdtLoc = (decimal)CostValue,
                                FDeptFrgn = 0,
                                FCrdtFrgn = 0,
                                FCurrencyId = 1,//(Select fCurCode FROM tblCurrency  Where fcurstatus = 1)
                                Cc = 0,
                                Cc2 = 0,
                                FRate = 1,
                                Documented = true

                            });
                        }

                    }
                    else if (salesOrderEntity.FDiscVal > 0)
                    {
                        if (CashInvoiceType == 2)
                        {
                            //tblJournalDtl (Ready Sales Return Account)
                            tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                            {
                                FId = 1,
                                FJournalId = JournalHdrMaxID,
                                FAccountId = _subAccountSystemRepository.Get(sub => sub.FId == 0 && sub.FSubId == 6).FAccountNo,
                                FSubAcc = "",
                                FDocId = Notes,
                                FDocDate = returndSalesOrderHdrDto.Date,
                                FDeptLoc = (decimal)SalesValue,
                                FCrdtLoc = 0,
                                FDeptFrgn = 0,
                                FCrdtFrgn = 0,
                                FCurrencyId = 1,//(Select fCurCode FROM tblCurrency  Where fcurstatus = 1)
                                Cc = 0,
                                Cc2 = 0,
                                FRate = 1,
                                Documented = true

                            });

                        }
                        else if (CashInvoiceType == 6)
                        {
                            //tblJournalDtl (Fabric Sales Return Account)
                            tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                            {
                                FId = 1,
                                FJournalId = JournalHdrMaxID,
                                FAccountId = _subAccountSystemRepository.Get(sub => sub.FId == 0 && sub.FSubId == 9).FAccountNo,
                                FSubAcc = "",
                                FDocId = Notes,
                                FDocDate = returndSalesOrderHdrDto.Date,
                                FDeptLoc = (decimal)SalesValue,
                                FCrdtLoc = 0,
                                FDeptFrgn = 0,
                                FCrdtFrgn = 0,
                                FCurrencyId = 1,//(Select fCurCode FROM tblCurrency  Where fcurstatus = 1)
                                Cc = 0,
                                Cc2 = 0,
                                FRate = 1,
                                Documented = true

                            });

                        }

                        //tblJournalDtl (Sales VAT Account)
                        tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                        {
                            FId = 2,
                            FJournalId = JournalHdrMaxID,
                            FAccountId = userbranchstoresetting.VATAccountID,
                            FSubAcc = "",
                            FDocId = Notes,
                            FDocDate = returndSalesOrderHdrDto.Date,
                            FDeptLoc = (decimal)VatValue,
                            FCrdtLoc = 0,
                            FDeptFrgn = 0,
                            FCrdtFrgn = 0,
                            FCurrencyId = 1,//(Select fCurCode FROM tblCurrency  Where fcurstatus = 1)
                            Cc = 0,
                            Cc2 = 0,
                            FRate = 1,
                            Documented = true

                        });
                        //tblJournalDtl (CashBox Account)
                        tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                        {
                            FId = 3,
                            FJournalId = JournalHdrMaxID,
                            FAccountId = Convert.ToInt64(userbranchstoresetting.PayAccount),
                            FSubAcc = "",
                            FDocId = Notes,
                            FDocDate = returndSalesOrderHdrDto.Date,
                            FDeptLoc = 0,
                            FCrdtLoc = (decimal)CustomerValue,
                            FDeptFrgn = 0,
                            FCrdtFrgn = 0,
                            FCurrencyId = 1,//(Select fCurCode FROM tblCurrency  Where fcurstatus = 1)
                            Cc = 0,
                            Cc2 = 0,
                            FRate = 1,
                            Documented = true

                        });

                        //tblJournalDtl (Discount Account) * the only diff in if else if 
                        tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                        {
                            FId = 4,
                            FJournalId = JournalHdrMaxID,
                            FAccountId = userbranchstoresetting.DiscountAccountID,
                            FSubAcc = "",
                            FDocId = Notes,
                            FDocDate = returndSalesOrderHdrDto.Date,
                            FDeptLoc = 0,
                            FCrdtLoc = (decimal)DiscountValue,
                            FDeptFrgn = 0,
                            FCrdtFrgn = 0,
                            FCurrencyId = 1,//(Select fCurCode FROM tblCurrency  Where fcurstatus = 1)
                            Cc = 0,
                            Cc2 = 0,
                            FRate = 1,
                            Documented = true

                        });
                        //tblJournalDtl (Store Account) *
                        tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                        {
                            FId = 5,
                            FJournalId = JournalHdrMaxID,
                            FAccountId = Convert.ToInt64(readyStoreAccount),
                            FSubAcc = "",
                            FDocId = Notes,
                            FDocDate = returndSalesOrderHdrDto.Date,
                            FDeptLoc = (decimal)CostValue,
                            FCrdtLoc = 0,
                            FDeptFrgn = 0,
                            FCrdtFrgn = 0,
                            FCurrencyId = 1,//(Select fCurCode FROM tblCurrency  Where fcurstatus = 1)
                            Cc = 0,
                            Cc2 = 0,
                            FRate = 1,
                            Documented = true

                        });


                        if (CashInvoiceType == 2)
                        {
                            //tblJournalDtl (Ready Sales Cost Account)
                            tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                            {
                                FId = 6,
                                FJournalId = JournalHdrMaxID,
                                FAccountId = _subAccountSystemRepository.Get(sub => sub.FId == 0 && sub.FSubId == 5).FAccountNo,
                                FSubAcc = "",
                                FDocId = Notes,
                                FDocDate = returndSalesOrderHdrDto.Date,
                                FDeptLoc = 0,
                                FCrdtLoc = (decimal)CostValue,
                                FDeptFrgn = 0,
                                FCrdtFrgn = 0,
                                FCurrencyId = 1,//(Select fCurCode FROM tblCurrency  Where fcurstatus = 1)
                                Cc = 0,
                                Cc2 = 0,
                                FRate = 1,
                                Documented = true

                            });

                        }
                        else if (CashInvoiceType == 6)
                        {
                            //tblJournalDtl (Fabric Sales Cost Account)
                            tblJournalHdr.TblJournalDtls.Add(new TblJournalDtl
                            {
                                FId = 6,
                                FJournalId = JournalHdrMaxID,
                                FAccountId = _subAccountSystemRepository.Get(sub => sub.FId == 0 && sub.FSubId == 8).FAccountNo,
                                FSubAcc = "",
                                FDocId = Notes,
                                FDocDate = returndSalesOrderHdrDto.Date,
                                FDeptLoc = 0,
                                FCrdtLoc = (decimal)CostValue,
                                FDeptFrgn = 0,
                                FCrdtFrgn = 0,
                                FCurrencyId = 1,//(Select fCurCode FROM tblCurrency  Where fcurstatus = 1)
                                Cc = 0,
                                Cc2 = 0,
                                FRate = 1,
                                Documented = true

                            });
                        }

                    }

                    await _journalHdrRepository.AddAsync(tblJournalHdr);



                    // tblCashTrans
                    var cashtranmaxid = _cashTransRepository.GetAll().Max(c => c.FId) + 1;
                    var cashtranserialmax = _cashTransRepository.GetAll().Max(c => c.Serial) + 1;
                    string CashNotes = "Cash Repayment For Return Cash Invoice No :" + returndSalesOrderHdrDto.InvId.ToString();
                    var TblCashTranEntity = new TblCashTran()
                    {
                        FId = cashtranmaxid,
                        Serial = cashtranserialmax,
                        Receiver = _customerRepository.Get(c => c.FId == salesOrderEntity.FCustomerId).FName,
                        FBranchId = 1,
                        FCashId = userbranchstoresetting.CashID,
                        FCurId = 1,
                        FValue = (decimal)CustomerValue,
                        FRate = 1,
                        FLocalValue = (decimal)CustomerValue,
                        FDate = DateTime.Now,
                        FNote = CashNotes,
                        FType = 2,
                        Gl = true,
                        Cc = false,
                        Acc1 = Convert.ToInt64(userbranchstoresetting.PayAccount),
                        Acc2 = Convert.ToInt64(userbranchstoresetting.CustomerAccountID),
                        GlType = 1,
                        CostCenterId = 0,
                        SubType = 1,
                        CustId = salesOrderEntity.FCustomerId,
                        AuditDate = DateTime.Now,
                        FBillNo = returndSalesOrderHdrDto.InvId.ToString(),

                    };
                    await _cashTransRepository.AddAsync(TblCashTranEntity);
                    var TblcashEntity = _cashRepository.Get(x => x.FId == userbranchstoresetting.CashID);
                    TblcashEntity.FCurBlnc -= CustomerValue;
                    await _cashRepository.UpdateAsync(TblcashEntity);
                    // ArApPrePaid
                    int PrePaidMaxID = _arApPrePaidRepository.GetAll().Max(c => c.Id) + 1;
                    var arApPrePaid = new ArApPrePaid()
                    {
                        Id = PrePaidMaxID,
                        FDate = DateTime.Now,
                        CustId = salesOrderEntity.FCustomerId,
                        Val = CustomerValue,
                        FCurCode = 1,
                        Type = 2,
                        Posted = true,
                        Notes = CashNotes,
                        PayType = 2,
                        CurBranchId = userbranchstoresetting.fBranchID,
                        CashId = userbranchstoresetting.CashID,
                        Rate = 1,
                        SalesManId = (int)userInfo.Userid,//curr user 
                        FDueDate = DateTime.Now,
                        ManSalesOrderReady = returndSalesOrderHdrDto.InvId,
                        AuditDate = DateTime.Now,

                    };
                    await _arApPrePaidRepository.AddAsync(arApPrePaid);

                    await _salesOrdersHdrRepository.UpdateAsync(salesOrderEntity);
                    if (await _uow.SaveChangeAsync() > 0)
                    {
                        var tblCashTrans = await _cashTransRepository.GetAllAsync(c => c.FId == cashtranmaxid);
                        tblCashTrans.ToList().ForEach(i => { i.JournalId = JournalHdrMaxID; });
                        await _cashTransRepository.UpdateRangeAsync(tblCashTrans);

                        var ArApPrePaid = await _arApPrePaidRepository.GetAllAsync(a => a.Id == PrePaidMaxID);
                        ArApPrePaid.ToList().ForEach(i => { i.JournalId = JournalHdrMaxID; });
                        await _arApPrePaidRepository.UpdateRangeAsync(ArApPrePaid);
                        if (await _uow.SaveChangeAsync() > 0)
                           return "";

                    }
                    throw new Exception("Error Occured");

                }
                else
                {
                    throw new Exception("Please Check the System Accounts Settings!"); ;

                }
            }
            catch (System.Exception ex)
            {
                return ex.Message;

            }


        }
    }
}
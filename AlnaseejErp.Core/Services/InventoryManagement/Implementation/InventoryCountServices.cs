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
using AlnaseejErp.Domain.DTOs.InventoryManagement.Count;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.DTOs.OfferMangment;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Services.InventoryManagement
{
    public class InventoryCountServices : IInventoryCountServices
    {
        private readonly IInventoryHdrRepository _inventoryHdrrepository;
        private readonly IInventoryDtlRepository _inventoryDtlrepository;
        private readonly IJournalHdrRepository _journalHdrRepository;
        private readonly IJournalDtlRepository _journalDtlRepository;
        private readonly IItemsStoresRepository _itemsStoresRepository;
        private readonly IItemRepository _itemRepository;
        private readonly ISPInventoryRepository _sPInventoryRepository;
        private readonly ISubAccountSystemRepository _subAccountSystemRepository;
        private readonly ICurrencyRepository _currencyRepository;
        private readonly ILocationRepository _locationRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly IBranchesRepository _branchesRepository;
        private readonly IMeasurementUnitRepository _measurementUnitRepository;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public InventoryCountServices(IInventoryHdrRepository inventoryHdrrepository
            , IInventoryDtlRepository inventoryDtlrepository
            , IJournalHdrRepository journalHdrRepository
            , IJournalDtlRepository journalDtlRepository
            , IItemsStoresRepository itemsStoresRepository
            , IItemRepository itemRepository
            , ISPInventoryRepository sPInventoryRepository
            , ISubAccountSystemRepository subAccountSystemRepository
            , ICurrencyRepository currencyRepository
            , ILocationRepository locationRepository
            , IStoreRepository storeRepository
            , IBranchesRepository branchesRepository
            , IMeasurementUnitRepository measurementUnitRepository
            , IMapper mapper, IUnitOfWork uow)
        {
            _inventoryHdrrepository = inventoryHdrrepository;
            _inventoryDtlrepository = inventoryDtlrepository;
            _journalHdrRepository = journalHdrRepository;
            _journalDtlRepository = journalDtlRepository;
            _itemsStoresRepository = itemsStoresRepository;
            _itemRepository = itemRepository;
            _sPInventoryRepository = sPInventoryRepository;
            _subAccountSystemRepository = subAccountSystemRepository;
            _currencyRepository = currencyRepository;
            _locationRepository = locationRepository;
            _storeRepository = storeRepository;
            _branchesRepository = branchesRepository;
            _measurementUnitRepository = measurementUnitRepository;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<PaginationObject<InventoryHdrDto>> SearchInventoryHdr(InventorySearchDto inventorySearchDto, int pageNum, int pageSize)
        {
            try
            {
                int top = (pageNum) * pageSize;
                int Skip = (pageNum - 1) * pageSize;
                var inventoryHdrs = await _sPInventoryRepository.SearchInventoryCount(
                    inventorySearchDto.FId,
                    inventorySearchDto.BranchId,
                    inventorySearchDto.FStoreIn,
                    null,
                    inventorySearchDto.FDesc,
                    inventorySearchDto.FPosted,
                    inventorySearchDto.FNotPosted,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    top
                   );

                var result = _mapper.Map<ICollection<InventoryHdrDto>>(inventoryHdrs);

                var branches = _branchesRepository.GetAll().AsNoTracking().ToList()
                    .Where(i => result.Any(x => x.BranchId == i.FId));
                var stores = _storeRepository.GetAll().AsNoTracking().ToList()
                    .Where(i => result.Any(x => x.StoreId == i.FId));
                var subStores = _locationRepository.GetAll().AsNoTracking().ToList()
                    .Where(i => result.Any(x => x.SubStoreId == i.FSubStoreCode));

                result.ToList().ForEach(item =>
                {
                    item.Branchname = branches.First(x => x.FId == item.BranchId).FName;
                    item.Storename = stores.First(x => x.FId == item.StoreId).FName;
                    item.SubStoreName = subStores.First(x => x.FSubStoreCode == item.SubStoreId).FSubStoreName; ;
                });

                var res = inventoryHdrs.OrderByDescending(a => a.InvId).AsQueryable().ProjectTo<InventoryHdrDto>(_mapper.ConfigurationProvider);

                return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);

            }
            catch (Exception Ex)
            {

                return null;
            }
        }

        public async Task<InventoryHdrDto> GetInventoryHdrById(int inventoryId, int language)
        {
            try
            {
                var inventoryHdr = _inventoryHdrrepository.GetAll(i => i.InvId == inventoryId)
                    .Include(i => i.TblInventoryDtls).ThenInclude(i => i.Item).FirstOrDefault();

                if (inventoryHdr == null)
                    return null;

                var branch = await _branchesRepository.GetAsync(b => b.FId == inventoryHdr.BranchId);
                var store = await _storeRepository.GetAsync(b => b.FId == inventoryHdr.StoreId);
                var subStore = await _locationRepository.GetAsync(b => b.FSubStoreCode == inventoryHdr.SubStoreId); ;
                var inventoryHdrDto = _mapper.Map<InventoryHdrDto>(inventoryHdr);
                if (inventoryHdrDto != null)
                {
                    inventoryHdrDto.Branchname = branch != null ? language == (int)Shared.Enum.Language.Ar ? branch.FNameA : branch.FName : "";
                    inventoryHdrDto.Storename = store != null ? language == (int)Shared.Enum.Language.Ar ? store.FNameA : store.FName : "";
                    inventoryHdrDto.SubStoreName = subStore != null ? language == (int)Shared.Enum.Language.Ar ? subStore.FSubStoreNameA : subStore.FSubStoreName : "";
                }

                TblSlsUnit unit = null;
                foreach (var item in inventoryHdrDto.InventoryDtlDtos)
                {
                    unit = _measurementUnitRepository.Get(u => u.FId == item.UnitId);
                    item.UnitNameA = item.UnitId == 0 ? "متر" : unit != null ?  unit.FNameA : "";
                    item.UnitName = item.UnitId == 0 ? "meter" : unit != null ? unit.FName : "";
                }

                return inventoryHdrDto;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        // entry for count an inventory
        public async Task<InventoryHdrDto> ShowInventoryCount(int branchId, int storeId, int subStoreId)
        {
            try
            {
                var result = await _sPInventoryRepository.ShowInventoryCount(branchId, storeId, subStoreId);
                InventoryHdrDto inventoryHdrDto = new InventoryHdrDto();
                //hdr
                inventoryHdrDto.BranchId = branchId;
                inventoryHdrDto.StoreId = storeId;
                inventoryHdrDto.SubStoreId = subStoreId;
                inventoryHdrDto.TransDate = DateTime.Now;
                inventoryHdrDto.Description = "here  is the describtion";
                inventoryHdrDto.StoreValue = 0;
                inventoryHdrDto.ActualValue = 0;
                inventoryHdrDto.VarianceValue = 0;
                inventoryHdrDto.Posted = false;
                inventoryHdrDto.Branchname = _branchesRepository.Get(b => b.FId == inventoryHdrDto.BranchId).FName;
                inventoryHdrDto.Storename = _storeRepository.Get(b => b.FId == inventoryHdrDto.StoreId).FName; ;
                inventoryHdrDto.SubStoreName = _locationRepository.Get(b => b.FSubStoreCode == inventoryHdrDto.SubStoreId).FSubStoreName; ;

                //dtls
                inventoryHdrDto.InventoryDtlDtos = _mapper.Map<List<InventoryDtlDto>>(result);
                if (result != null)
                    foreach (var item in inventoryHdrDto.InventoryDtlDtos)
                    {
                        item.UnitNameA = item.UnitId == 0 ? "متر" : _measurementUnitRepository.Get(u => u.FId == item.UnitId).FNameA;
                        item.UnitName = item.UnitId == 0 ? "meter" : _measurementUnitRepository.Get(u => u.FId == item.UnitId).FNameA;
                        item.ItemNameA = _itemRepository.Get(i => i.FId == item.ItemID).FNameA;
                        item.ItemName = _itemRepository.Get(i => i.FId == item.ItemID).FName;
                    }

                return inventoryHdrDto;
            }
            catch (Exception Ex)
            {
                return null;
            }
        }

        public async Task<InventoryHdrDto> AddInventoryHdr(InventoryHdrUpdatDto inventoryHdrDto)
        {
            try
            {
                var inventoryHdr = _mapper.Map<TblInventoryHdr>(inventoryHdrDto);
                inventoryHdr.TblInventoryDtls = _mapper.Map<ICollection<TblInventoryDtl>>(inventoryHdrDto.InventoryDtlDtos);
                inventoryHdr.VarianceValue = inventoryHdr.ActualValue - inventoryHdr.StoreValue;
                int maxInvId = _inventoryHdrrepository.GetAll().Max(i => i.InvId) + 1;
                inventoryHdr.InvId = maxInvId;

                await _inventoryHdrrepository.AddAsync(inventoryHdr);
                var result = await _uow.SaveChangeAsync();
                var entityresult = _mapper.Map<InventoryHdrDto>(inventoryHdr);
                if (entityresult.InventoryDtlDtos != null)
                    foreach (var item in entityresult.InventoryDtlDtos)
                    {
                        item.UnitNameA = item.UnitId == 0 ? "متر" : _measurementUnitRepository.Get(u => u.FId == item.UnitId).FNameA;
                        item.UnitName = item.UnitId == 0 ? "meter" : _measurementUnitRepository.Get(u => u.FId == item.UnitId).FNameA;
                        item.ItemNameA = _itemRepository.Get(i => i.FId == item.ItemID).FNameA;
                        item.ItemName = _itemRepository.Get(i => i.FId == item.ItemID).FName;
                    }
                return result > 0 ? entityresult : null;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<bool> UpdateInventoryHdr(InventoryHdrUpdatDto inventoryHdrDto)
        {

            try
            {
                var inventoryHdr = await _inventoryHdrrepository.GetIncludesAsync(i => i.InvId == inventoryHdrDto.InvId, includ => includ.TblInventoryDtls);
                if (inventoryHdr == null)
                    return false;
                inventoryHdr = _mapper.Map(inventoryHdrDto, inventoryHdr);
                inventoryHdr.VarianceValue = inventoryHdr.ActualValue - inventoryHdr.StoreValue;
                await _inventoryHdrrepository.UpdateAsync(inventoryHdr);
                return await _uow.SaveChangeAsync() > 0;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<bool> DeleteInventoryHdr(int inventoryHdrId)
        {
            var inventoryHdrEntity = await _inventoryHdrrepository.GetAsync(i => i.InvId == inventoryHdrId);
            if (inventoryHdrEntity == null)
                return false;
            _inventoryHdrrepository.Remove(inventoryHdrEntity);
            return await _uow.SaveChangeAsync() > 0;
        }

        public async Task<bool> PostInventoryHdr(InventoryHdrUpdatDto inventoryHdrDto, UserInfoDTO userInfoDto)
        {
            try
            {
                var inventoryHdrEntity = await _inventoryHdrrepository.GetIncludesAsync(i => i.InvId == inventoryHdrDto.InvId, i => i.TblInventoryDtls);
                if (inventoryHdrEntity == null)
                    return false;
                inventoryHdrEntity.Posted = true;
                inventoryHdrEntity.PostedBy = userInfoDto.Userid;
                inventoryHdrEntity.PostedDate = inventoryHdrDto.TransDate;
                var journalHdr = await _journalHdrRepository.GetAllAsync();
                int JournalHdrMaxID = journalHdr.Count() == 0 ? 1 : journalHdr.Max(j => j.FId) + 1;
                inventoryHdrEntity.JournalId = JournalHdrMaxID;

                // Update tblItemsStores
                var itemstores = await _itemsStoresRepository.GetAll(i => i.FBranchId == inventoryHdrEntity.BranchId
                   && i.FStoreId == inventoryHdrEntity.StoreId
                   && i.FSubStoreId == inventoryHdrEntity.SubStoreId).ToListAsync();

                foreach (var item in inventoryHdrEntity.TblInventoryDtls)
                {
                    itemstores.First(x => x.FItemId == item.ItemId).FQuantity = item.ActualQuantity;
                }
                await _itemsStoresRepository.UpdateRangeAsync(itemstores);
                //tblJournalHdr
                var maxjournal = journalHdr.Where(j => j.TransactionTypeId == 14).ToList();
                long SerialMax = maxjournal.Count == 0 ? 1 : maxjournal.Max(j => j.Serial) + 1;
                TblJournalHdr insrtjournal = new TblJournalHdr()
                {

                    FId = JournalHdrMaxID,
                    TransactionTypeId = 14,
                    Serial = SerialMax,
                    FEntryId = inventoryHdrDto.InvId.ToString(),
                    FEntryDate = DateTime.Now,
                    FJournalType = 1,//here is a miss
                    FCompId = 1,
                    FBranchId = userInfoDto.BranchId.Value,//banch of curr user
                    FAccSystem = 1,
                    FNotes = $"Inventory Adjustment No {inventoryHdrEntity.InvId}",
                    FSaverMan = userInfoDto.Userid,//curr user id 1
                    Manual = false

                };

                //TblJournalHdr insrtjournal = new TblJournalHdr();
                // Inventory Count Plus
                if (inventoryHdrDto.ActualValue > inventoryHdrDto.StoreValue)
                {
                    //tblJournalDtl (Store)
                    insrtjournal.TblJournalDtls.Add(new TblJournalDtl()
                    {
                        FId = 1,
                        FJournalId = JournalHdrMaxID,
                        FAccountId = Convert.ToInt64(_storeRepository.Get(s => s.FId == inventoryHdrDto.StoreId).UserCode),
                        FSubAcc = "",
                        FDocId = $"Inventory Adjustment No {inventoryHdrEntity.InvId}",
                        FDocDate = DateTime.Now,
                        FDeptLoc = (decimal)inventoryHdrDto.VarianceValue,
                        FCrdtLoc = 0,
                        FDeptFrgn = 0,
                        FCrdtFrgn = 0,
                        FCurrencyId = _currencyRepository.Get(c => c.FCurCode == 1).FCurCode,
                        Cc = 0,
                        Cc2 = 0,
                        FRate = 1,
                        Documented = true

                    });
                    //tblJournalDtl (Inventory Count Plus)
                    insrtjournal.TblJournalDtls.Add(new TblJournalDtl()
                    {
                        FId = 2,
                        FJournalId = JournalHdrMaxID,
                        FAccountId = _subAccountSystemRepository.Get(a => a.FId == 0 && a.FSubId == 14).FAccountNo,
                        FSubAcc = "",
                        FDocId = $"Inventory Adjustment No {inventoryHdrEntity.InvId}",
                        FDocDate = DateTime.Now,
                        FDeptLoc = 0,
                        FCrdtLoc = (decimal)inventoryHdrDto.VarianceValue,
                        FDeptFrgn = 0,
                        FCrdtFrgn = 0,
                        FCurrencyId = _currencyRepository.Get(c => c.FCurCode == 1).FCurCode,
                        Cc = 0,
                        Cc2 = 0,
                        FRate = 1,
                        Documented = true

                    });
                }
                // Inventory Count Shortage
                else if (inventoryHdrDto.ActualValue < inventoryHdrDto.StoreValue)
                {
                    //tblJournalDtl (Store)
                    insrtjournal.TblJournalDtls.Add(new TblJournalDtl()
                    {
                        FId = 1,
                        FJournalId = JournalHdrMaxID,
                        FAccountId = _subAccountSystemRepository.Get(a => a.FId == 0 && a.FSubId == 13).FAccountNo,
                        FSubAcc = "",
                        FDocId = $"Inventory Adjustment No {inventoryHdrEntity.InvId}",
                        FDocDate = DateTime.Now,
                        FDeptLoc = (decimal)inventoryHdrDto.VarianceValue,
                        FCrdtLoc = 0,
                        FDeptFrgn = 0,
                        FCrdtFrgn = 0,
                        FCurrencyId = _currencyRepository.Get(c => c.FCurCode == 1).FCurCode,
                        Cc = 0,
                        Cc2 = 0,
                        FRate = 1,
                        Documented = true

                    });
                    //tblJournalDtl (Inventory Count Plus)
                    insrtjournal.TblJournalDtls.Add(new TblJournalDtl()
                    {
                        FId = 2,
                        FJournalId = JournalHdrMaxID,
                        FAccountId = Convert.ToInt64(_storeRepository.Get(s => s.FId == inventoryHdrDto.StoreId).UserCode),
                        FSubAcc = "",
                        FDocId = $"Inventory Adjustment No {inventoryHdrEntity.InvId}",
                        FDocDate = DateTime.Now,
                        FDeptLoc = 0,
                        FCrdtLoc = (decimal)inventoryHdrDto.VarianceValue,
                        FDeptFrgn = 0,
                        FCrdtFrgn = 0,
                        FCurrencyId = _currencyRepository.Get(c => c.FCurCode == 1).FCurCode,
                        Cc = 0,
                        Cc2 = 0,
                        FRate = 1,
                        Documented = true

                    });
                }

                await _inventoryHdrrepository.UpdateAsync(inventoryHdrEntity);
                await _journalHdrRepository.AddAsync(insrtjournal);
                // await _journalDtlRepository.AddRangeAsync(insrtjournal.TblJournalDtls.ToList());
                return await _uow.SaveChangeAsync() > 0;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
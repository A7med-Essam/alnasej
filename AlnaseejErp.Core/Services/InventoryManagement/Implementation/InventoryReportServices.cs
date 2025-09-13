using AlnaseejErp.Core.Services.InventoryManagement.Abstraction;
using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.DTOs.InventoryReport;
using AlnaseejErp.Domain.DTOs.SP.GroupItemsReport;
using AlnaseejErp.Domain.DTOs.SP.InventoryReports;
using AlnaseejErp.Domain.DTOs.SP.ItemBalanceReport;
using AlnaseejErp.Domain.DTOs.SP.ItemMovementCardReport;
using AlnaseejErp.Domain.DTOs.SP.StockItemBalanceReport;
using AlnaseejErp.Shared.DTOs;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.InventoryManagement.Implementation
{
    public class InventoryReportServices : IInventoryReportServices
    {
        private readonly ISPInventoryManagementRepository _sPInventoryManagementRepository;
        private readonly IItemRepository _itemRepository;
        private readonly IMapper _mapper;
        public InventoryReportServices(ISPInventoryManagementRepository sPInventoryManagementRepository,
            IItemRepository itemRepository,
            IMapper mapper  )
        {
            _sPInventoryManagementRepository = sPInventoryManagementRepository;
            _itemRepository = itemRepository;
            _mapper = mapper;
        }

        public PaginationObject<Sp_GroupItemsReportDto> GetGroupItemsReport(int groupID, int pageNum, int pageSize)
        {
            var list = _sPInventoryManagementRepository.GetGroupItemsReport(groupID, pageNum, pageSize);
            var res = list.OrderByDescending(a => a.ItemNameAR).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);

        }

        public PaginationObject<Sp_ItemBalanceReportDto> GetItemBalanceReport(long itemID, int pageNum, int pageSize)
        {
            var list = _sPInventoryManagementRepository.GetItemsBalanceReport(itemID, pageNum, pageSize);
            var res = list.OrderByDescending(a => a.ItemID).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);

            //return _sPInventoryManagementRepository.GetItemsBalanceReport(itemID, pageNum, pageSize);
        }

        public PaginationObject<Sp_StockItemBalanceReportDto> GetStockItemsBalanceReport(long branchID, long storeID, long subStoreID, int pageNum, int pageSize)
        {
            var list = _sPInventoryManagementRepository.GetStockItemsBalanceReport(branchID, storeID, subStoreID, pageNum, pageSize);
            var res = list.OrderByDescending(a => a.ItemID).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);

        }

        public PaginationObject<Sp_StockItemBalanceAndCostReportDto> GetStockItemsBalanceAndCostReport(long branchID, long storeID, long subStoreID, int pageNum, int pageSize)
        {
            var list = _sPInventoryManagementRepository.GetStockItemsBalanceAndCostReport(branchID, storeID, subStoreID, pageNum, pageSize);
            var res = list.OrderByDescending(a => a.ItemID).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);

        }
        public PaginationObject<Sp_ItemBalanceReportDto> GetGroupItemsBalanceReport(long GroupID, int pageNum, int pageSize)
        {
            var list = _sPInventoryManagementRepository.GetGroupItemsBalanceReport(GroupID, pageNum, pageSize);
                var res = list.OrderByDescending(a => a.ItemID).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);
        }

        public PaginationObject<Sp_ItemsReorderPointReportDto> GetItemsReorderPointReport(int supplierID, int branchID, int storeID, int subStoreID, int pageNum, int pageSize)
        {
            var list = _sPInventoryManagementRepository.GetItemsReorderPointReport(supplierID, branchID, storeID, subStoreID, pageNum, pageSize);
            var res = list.OrderByDescending(a => a.ItemID).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);
        }

        public PaginationObject<Sp_ItemMovementCardReportDto> GetItemsMovementCardReport(long itemID, DateTime dateFrom, DateTime dateTo, int pageNum, int pageSize)
        {
            var list = _sPInventoryManagementRepository.GetItemsMovementCardReport(itemID, dateFrom, dateTo, pageNum, pageSize);
            var res = list.OrderByDescending(a => a.ItemID).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);
        }

        public PaginationObject<SP_ItemCostRateReportDto> ItemCostRateReport(long itemId, int pageNum, int pageSize)
        {
            var list = _sPInventoryManagementRepository.GetItemCostRateReport(itemId, pageNum, pageSize);
            var res = list.OrderByDescending(a => a.ItemID).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);

        }

        public PaginationObject<Sp_SupplierItemMovementReportDto> GetSupplierItemMovementReport(int supplierID, int branchID, int storeID, int subStoreID, DateTime dateFrom, DateTime dateTo, int pageNum, int pagSize)
        {
            var list = _sPInventoryManagementRepository.GetSupplierItemMovementReport(supplierID, branchID, storeID, subStoreID, dateFrom, dateTo, pageNum, pagSize);
            var res = list.OrderByDescending(a => a.ItemID).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pagSize);

        }

        public PaginationObject<SP_ItemsPurchasePriceRepportDto> GetItemsPurchasePriceReport(long itemID, int pageNum, int pageSize)
        {
            var list = _sPInventoryManagementRepository.GetItemsPurchasePriceReport(itemID, pageNum, pageSize);
            var res = list.OrderByDescending(a => a.ItemID).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);
        }

        public PaginationObject<SP_ItemsSafetyPointReportDto> GetItemsSafetyPointReport(int branchID, int storeID, int subStoreID, int pageNum, int pageSize)
        {
            var list = _sPInventoryManagementRepository.GetItemsSafetyPointReport(branchID, storeID, subStoreID, pageNum, pageSize);
            var res = list.OrderByDescending(a => a.ItemID).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);
        }

        public  PaginationObject<SearchItemsReportDto> SearchItemsReport(string itemID, string arabicName, string englishName, int pageNum, int pageSize)
        {
            var result =  _itemRepository.GetAll(i => i.FId. ToString().Contains(itemID)
             || i.FName.Contains(englishName) || i.FNameA.Contains(arabicName)).OrderByDescending(x=>x.FId)
             .ProjectTo<SearchItemsReportDto>(_mapper.ConfigurationProvider);

            return Shared.Helpers.PaginationHelper.Create(result, pageNum, pageSize);

        }

        public PaginationObject<Sp_StockItemMovementReportReportDto> GetStockItemMovementReport(int branchID, int storeID, long subStoreID, DateTime fromDate, DateTime toDate, int pageNum, int pageSize)
        {
            var list = _sPInventoryManagementRepository.GetStockItemMovementReport(branchID, storeID, subStoreID, fromDate, toDate, pageNum, pageSize);
            var res = list.OrderByDescending(a => a.ItemID).AsQueryable();
            return Shared.Helpers.PaginationHelper.Create(res, pageNum, pageSize);
        }
    }
}

using AlnaseejErp.Domain.DTOs.InventoryManagement;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.GroupItemsReport;
using AlnaseejErp.Domain.DTOs.SP.InventoryReports;
using AlnaseejErp.Domain.DTOs.SP.ItemBalanceReport;
using AlnaseejErp.Domain.DTOs.SP.ItemMovementCardReport;
using AlnaseejErp.Domain.DTOs.SP.StockItemBalanceReport;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.Abstraction.InventoryManagement
{
    public interface ISPInventoryManagementRepository
    {
        bool SaveTransInHdr(string SqlString);
        bool UpdateItemStore(string SqlString, object[] parameters);
        IEnumerable<Sp_GroupItemsReportDto> GetGroupItemsReport(int groupID, int pageNum, int pageSize);
        PaginationObject<SP_TransInHdrDto> TransInHDR_SearchAll(InventorySearchDto transInSearchDto, int pageNum, int pageSize);
        IEnumerable<Sp_ItemBalanceReportDto> GetItemsBalanceReport(long ItemID, int pageNum, int pageSize);
        IEnumerable<Sp_StockItemBalanceReportDto> GetStockItemsBalanceReport(long BranchID, long StoreID, long SubStoreID, int pageNum, int pageSize);
        IEnumerable<Sp_StockItemBalanceAndCostReportDto> GetStockItemsBalanceAndCostReport(long BranchID, long StoreID, long SubStoreID, int pageNum, int pageSize);
        IEnumerable<Sp_ItemBalanceReportDto> GetGroupItemsBalanceReport(long GroupID, int pageNum, int pageSize);
        // PaginationObject<Sp_ItemBalanceReportDto> GetItemsBalanceReport(long itemID, int pageNum, int pageSize);
        // PaginationObject<Sp_StockItemBalanceReportDto> GetStockItemsBalanceReport(long branchID, long storeID, long subStoreID, int pageNum, int pageSize);
        // PaginationObject<Sp_StockItemBalanceAndCostReportDto> GetStockItemsBalanceAndCostReport(long branchID, long storeID, long subStoreID, int pageNum, int pageSize);
        IEnumerable<Sp_ItemsReorderPointReportDto> GetItemsReorderPointReport(int supplierID, int branchID, int storeID, int subStoreID, int pageNum, int pageSize);
        IEnumerable<Sp_ItemMovementCardReportDto> GetItemsMovementCardReport(long itemID, DateTime dateFrom, DateTime dateTo, int pageNum, int pageSize);
        IEnumerable<SP_ItemCostRateReportDto> GetItemCostRateReport(long itemId, int pageNum, int pageSize);
        IEnumerable<Sp_SupplierItemMovementReportDto> GetSupplierItemMovementReport(int supplierID, int branchID, int storeID, int subStoreID, DateTime dateFrom, DateTime dateTo, int pageNum, int pagSize);
        IEnumerable<SP_ItemsPurchasePriceRepportDto> GetItemsPurchasePriceReport(long itemID, int pageNum, int pageSize);
        IEnumerable<SP_ItemsSafetyPointReportDto> GetItemsSafetyPointReport(int branchID, int storeID, int subStoreID, int pageNum, int pageSize);
        IEnumerable<Sp_StockItemMovementReportReportDto> GetStockItemMovementReport(int branchID, int storeID, long subStoreID, DateTime fromDate, DateTime toDate, int pageNum, int pageSize);
    }
}

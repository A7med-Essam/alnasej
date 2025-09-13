using AlnaseejErp.Domain.DTOs.InventoryReport;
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

namespace AlnaseejErp.Core.Services.InventoryManagement.Abstraction
{
    public interface IInventoryReportServices
    {
        PaginationObject<Sp_GroupItemsReportDto> GetGroupItemsReport(int groupID, int pageNum, int pageSize);
        PaginationObject<Sp_ItemBalanceReportDto> GetItemBalanceReport(long itemID, int pageNum, int pageSize);
        PaginationObject<Sp_StockItemBalanceReportDto> GetStockItemsBalanceReport(long branchID, long storeID, long subStoreID, int pageNum, int pageSize);
        PaginationObject<Sp_StockItemBalanceAndCostReportDto> GetStockItemsBalanceAndCostReport(long branchID, long storeID, long subStoreID, int pageNum, int pageSize);
        PaginationObject<Sp_ItemBalanceReportDto> GetGroupItemsBalanceReport(long GroupID, int pageNum, int pageSize);
        PaginationObject<Sp_ItemsReorderPointReportDto> GetItemsReorderPointReport(int supplierID, int branchID, int storeID, int subStoreID, int pageNum, int pageSize);
        PaginationObject<Sp_ItemMovementCardReportDto> GetItemsMovementCardReport(long itemID, DateTime dateFrom, DateTime dateTo, int pageNum, int pageSize);
        PaginationObject<SP_ItemCostRateReportDto> ItemCostRateReport(long itemId,  int pageNum, int pagSize);
        PaginationObject<Sp_SupplierItemMovementReportDto> GetSupplierItemMovementReport(int supplierID, int branchID, int storeID, int subStoreID, DateTime dateFrom, DateTime dateTo, int pageNum, int pagSize);
        PaginationObject<SP_ItemsPurchasePriceRepportDto> GetItemsPurchasePriceReport(long itemID, int pageNum, int pageSize);
        PaginationObject<SP_ItemsSafetyPointReportDto> GetItemsSafetyPointReport(int branchID, int storeID, int subStoreID, int pageNum, int pageSize);
        PaginationObject<SearchItemsReportDto> SearchItemsReport(string itemID, string arabicName, string englishName, int pageNum, int pageSize);
        PaginationObject<Sp_StockItemMovementReportReportDto> GetStockItemMovementReport(int branchID, int storeID, long subStoreID, DateTime fromDate, DateTime toDate, int pageNum, int pagSize);
    }
}


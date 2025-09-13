using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.Abstraction.InventoryManagement;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.InventoryManagement;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.GroupItemsReport;
using AlnaseejErp.Domain.DTOs.SP.InventoryReports;
using AlnaseejErp.Domain.DTOs.SP.ItemBalanceReport;
using AlnaseejErp.Domain.DTOs.SP.ItemMovementCardReport;
using AlnaseejErp.Domain.DTOs.SP.StockItemBalanceReport;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AlnaseejErp.Core.Repositories.InventoryManagement
{
    public class SPInventoryManagementRepository : ISPInventoryManagementRepository
    {
        private readonly ERP_TestContext _context;
        public SPInventoryManagementRepository(ERP_TestContext context)
        {
            _context = context;
        }

        public bool SaveTransInHdr(string SqlString)
        {
            try
            {

                var result = _context.Database.ExecuteSqlRaw(SqlString);
                return result > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool UpdateItemStore(string SqlString, object[] parameters)
        {
            try
            {
                var result = _context.Database.ExecuteSqlRaw(SqlString, parameters);
                return result > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public IEnumerable<Sp_GroupItemsReportDto> GetGroupItemsReport(int GroupID, int pageNum, int pageSize)
        {
            try
            {
                object[] parameters = { GroupID };

                var storedName = "[dbo].[SP_tblItems_SelectByGroupID] {0}";
                var groupItemsList = _context.Sp_GroupItemsReportDtos
                                .FromSqlRaw<Sp_GroupItemsReportDto>(storedName, parameters);

                return groupItemsList.ToList();
                //return new PaginationObject<Sp_GroupItemsReportDto>(groupItemsList, groupItemsList.Count(), pageNum + 1, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public PaginationObject<SP_TransInHdrDto> TransInHDR_SearchAll(InventorySearchDto transInSearchDto, int pageNum, int pageSize)
        {
            try
            {
                int top = pageNum * pageSize;
                int Skip = (pageNum - 1) * pageSize;
                object[] parameters = {
                    transInSearchDto.type,
                    transInSearchDto.BranchId,
                    transInSearchDto.FStoreIn,
                    transInSearchDto.FDate,
                    transInSearchDto.FDesc,
                    transInSearchDto.FId,
                    transInSearchDto.FNotPosted,
                    transInSearchDto.FPosted,
                    top

                };
              var  storedName = "[dbo].[SP_tblTransInHDR_SelectAll]  @fType={0} , @BranchID={1} , @fStoreIN ={2} , @fDate={3} , @fDesc ={4} , @fID={5} , @NotfPosted={6} , @fPosted={7},@TopX={8} ";
               

                var TransInHdrList = _context.SP_TransInHdrDtos
                                .FromSqlRaw<SP_TransInHdrDto>(storedName, parameters);

                return Shared.Helpers.PaginationHelper.Create(TransInHdrList.ToList().AsQueryable(), pageNum, pageSize);
            }
            catch (Exception ex)
            {
                    return null;
            }
        }

        public IEnumerable<Sp_ItemBalanceReportDto> GetItemsBalanceReport(long ItemID, int pageNum, int pageSize)
        {
            try      
            {
                object[] parameters = { ItemID };

                var storedName = "[dbo].[SP_ItemBalance] {0}";
                var itemBalance = _context.Sp_ItemBalanceReportDtos
                                .FromSqlRaw<Sp_ItemBalanceReportDto>(storedName, parameters).ToList();
                return itemBalance;
                //return new PaginationObject<Sp_ItemBalanceReportDto>(itemBalance, itemBalance.Count(), pageNum + 1, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public IEnumerable<Sp_StockItemBalanceReportDto> GetStockItemsBalanceReport(long BranchID, long StoreID, long SubStoreID, int pageNum, int pageSize)
        {
            try
            {
                object[] parameters = { BranchID, StoreID, SubStoreID };

                var storedName = "[dbo].[SP_StockItemBalance] {0},{1},{2}";
                var stockItemBalance = _context.Sp_StockItemBalanceReportDtos
                                .FromSqlRaw<Sp_StockItemBalanceReportDto>(storedName, parameters).ToList();
                return  stockItemBalance;   
                //return new PaginationObject<Sp_StockItemBalanceReportDto>(stockItemBalance, stockItemBalance.Count(), pageNum + 1, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public IEnumerable<Sp_StockItemBalanceAndCostReportDto> GetStockItemsBalanceAndCostReport(long BranchID, long StoreID, long SubStoreID, int pageNum, int pageSize)
        {
            try
            {
                object[] parameters = { BranchID, StoreID, SubStoreID };

                var storedName = "[dbo].[SP_StockItemBalanceWithCost] {0},{1},{2}";
                var stockItemBalanceAndCost = _context.Sp_StockItemBalanceAndCostReportDtos
                                .FromSqlRaw<Sp_StockItemBalanceAndCostReportDto>(storedName, parameters).ToList();
                return stockItemBalanceAndCost;
                }
            catch (Exception ex)
            {
                return null;
            }
        }

        public IEnumerable<Sp_ItemBalanceReportDto> GetGroupItemsBalanceReport(long GroupID,int pageNum, int pageSize)
        {
            try
            {
                object[] parameters = { GroupID};

                var storedName = "[dbo].[SP_GroupItemsBalance] @GroupID={0}";
                var Result = _context.Sp_ItemBalanceReportDtos
                                .FromSqlRaw<Sp_ItemBalanceReportDto>(storedName, parameters).ToList();
                return Result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public IEnumerable<Sp_ItemsReorderPointReportDto> GetItemsReorderPointReport(int SupplierID, int BranchID, int StoreID, int SubStoreID, int pageNum, int pageSize)
        {
            try
            {
                object[] parameters = { SupplierID, BranchID, StoreID, SubStoreID };

                var storedName = "[dbo].[SP_StockItemBalance_ReorderPoint] {0},{1},{2},{3}";
                var itemsReorderPoint = _context.Sp_ItemsReorderPointReportDtos
                                .FromSqlRaw<Sp_ItemsReorderPointReportDto>(storedName, parameters).ToList();
                return itemsReorderPoint;
                //return new PaginationObject<Sp_ItemsReorderPointReportDto>(itemsReorderPoint, itemsReorderPoint.Count(), pageNum + 1, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public IEnumerable<Sp_ItemMovementCardReportDto> GetItemsMovementCardReport(long itemID, DateTime dateFrom, DateTime dateTo, int pageNum, int pageSize)
        {
            try
            {
                object[] parameters = { itemID, dateFrom, dateTo };

                var storedName = "[dbo].[SP_tblItems_ItemMovementCard] {0},{1},{2}";
                var itemMovementCard = _context.Sp_ItemMovementCardReportDtos
                                .FromSqlRaw<Sp_ItemMovementCardReportDto>(storedName, parameters).ToList();
                return itemMovementCard;
            }
            catch (Exception ex)
            {
                return new List<Sp_ItemMovementCardReportDto>();
            }
        }

        public IEnumerable<SP_ItemCostRateReportDto> GetItemCostRateReport(long itemId, int pageNum, int pageSize)
        {
            try
            {
                object[] parameters = { itemId};

                var storedName = "[dbo].[SP_ItemsCostRate] {0}";
                var result = _context.SP_ItemCostRateDtos
                                .FromSqlRaw<SP_ItemCostRateReportDto>(storedName, parameters).ToList();
                return result;
                //return new PaginationObject<SP_ItemCostRateReportDto>(result, result.Count(), pageNum , pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public IEnumerable<Sp_SupplierItemMovementReportDto> GetSupplierItemMovementReport(int supplierID, int branchID, int storeID, int subStoreID, DateTime dateFrom, DateTime dateTo, int pageNum, int pagSize)
        {
            try
            {
                object[] parameters = { supplierID, storeID, subStoreID, dateFrom, dateTo};

                var storedName = "[dbo].[SP_tblItems_SupplierItemMovements] {0} ,{1} ,{2} ,{3} ,{4} ";
                var result = _context.Sp_SupplierItemMovementReportDtos
                                .FromSqlRaw<Sp_SupplierItemMovementReportDto>(storedName, parameters).ToList();
                return result;
                //return new PaginationObject<Sp_SupplierItemMovementReportDto>(result, result.Count(), pageNum + 1, pagSize);
            }
            catch (Exception ex)
            {
                return null;
            }
            }

        public IEnumerable<SP_ItemsPurchasePriceRepportDto> GetItemsPurchasePriceReport(long itemID, int pageNum, int pageSize)
        {
            try
            {
                object[] parameters = { itemID };

                var storedName = "[dbo].[SP_ItemsPurchasePrice] {0} ";
                var result = _context.SP_ItemsPurchasePriceRepportDtos
                                .FromSqlRaw<SP_ItemsPurchasePriceRepportDto>(storedName, parameters).ToList();
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public IEnumerable<SP_ItemsSafetyPointReportDto> GetItemsSafetyPointReport(int branchID, int storeID, int subStoreID, int pageNum, int pageSize)
        {
            try
            {
                object[] parameters = { branchID,  storeID,  subStoreID };

                var storedName = "[dbo].[SP_StockItemBalance_SafetyPoint] {0},{1},{2} ";
                var result = _context.SP_ItemsSafetyPointReportDtos
                                .FromSqlRaw<SP_ItemsSafetyPointReportDto>(storedName, parameters).ToList();
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public IEnumerable<Sp_StockItemMovementReportReportDto> GetStockItemMovementReport(int branchID, int storeID, long subStoreID, DateTime fromDate, DateTime toDate, int pageNum, int pageSize)
        {
            try
            {
                object[] parameters = { storeID, subStoreID, fromDate,toDate };

                var storedName = "[dbo].[SP_tblItems_StockItemMovementsReady] {0},{1},{2},{3} ";
                var result = _context.Sp_StockItemMovementReportReportDtos
                                .FromSqlRaw<Sp_StockItemMovementReportReportDto>(storedName, parameters).ToList();
                return result ;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}

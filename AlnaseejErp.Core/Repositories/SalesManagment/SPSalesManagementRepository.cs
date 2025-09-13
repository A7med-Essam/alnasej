using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder.VoucherReceipt;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Repositories.SalesManagment
{
    public class SPSalesManagementRepository : ISPSalesManagementRepository
    {
        private readonly ERP_TestContext _context;
        public SPSalesManagementRepository(ERP_TestContext context)
        {
            _context = context;
        }

        public async Task<List<SP_StoreItemDto>> GetStoreItems(int branchID, int storeID, int SubStoreID)
        {

            try
            {
                object[] parameters = { branchID, storeID, SubStoreID };

                var StoredName = "[dbo].[SP_tblItems_SelectStoreItems] {0},{1},{2}";

                var items = _context.Set<SP_StoreItemDto>().FromSqlRaw(StoredName, parameters).AsEnumerable().ToList();
                return items;
            }
            catch (Exception ex)
            {

                return null;
            }

        }

        public async Task<List<SP_TransReturnDto>> GetTransReturnDTL_SelectBySalesInvoiceNo(int invID)
        {

            try
            {
                object[] parameters = { invID };

                var StoredName = "[SP_tblTransReturnDTL_SelectBySalesInvoiceNo] {0}";

                var tTransReturnDtls = _context.Set<SP_TransReturnDto>().FromSqlRaw(StoredName, parameters).AsEnumerable().ToList();
                return tTransReturnDtls;
            }
            catch (Exception ex)
            {

                return null;
            }

        }

        public async Task<List<ManItemProperty>> SelectAllManItemProperty(SP_SearchManItemProrertyDto sP_SearchManItemProrertyDto)
        {

            try
            {
                object[] parameters = {sP_SearchManItemProrertyDto.SizeTypeID,
                    sP_SearchManItemProrertyDto.IsDeleted,
                };

                var StoredName = "[SP_manItemProperty_SelectAll] @SizeTypeID={0},@IsDeleted={1}";

                var Result = _context.Set<ManItemProperty>().FromSqlRaw(StoredName, parameters).AsEnumerable().ToList();
                return Result;
            }
            catch (Exception ex)
            {

                return null;
            }

        }

        public SP_GetOrderHdrDto Getorderhdr(int salseOrderID , string storeFinishBranchID )
        {
            try
            {
                object[] parameters = {salseOrderID,
                   storeFinishBranchID
                };

                var StoredName = "SP_GetOrderHdr_BySalesOrderNo {0},{1}";
                 var Result = _context.SP_GetOrderHdrDto.FromSqlRaw(StoredName, parameters).ToList().FirstOrDefault();
                 return Result;
            }
            catch (Exception ex)
            {

                return null;
            }
        }

        public PaginationObject<SP_SearchSalesOrdersDto> SearchSalesOrders(SalesOrderSearchDto salesOrderSearchDto, int pageNum, int pageSize)
        {
            int skip = (pageNum - 1) * pageSize;
            try
            {
                object[] parameters = {
                    salesOrderSearchDto.FBranchID,
                    salesOrderSearchDto.FUserID,
                    salesOrderSearchDto.SalesOrderNo,
                    salesOrderSearchDto.ManualSalesOrderNo,
                    salesOrderSearchDto.CustomerID,
                    salesOrderSearchDto.CustomerName,
                    salesOrderSearchDto.CustomerMobile,
                    salesOrderSearchDto.FDate
                };

                var storedName = "[dbo].[SP_SearchSalesOrders] {0},{1},{2},{3},{4},{5},{6},{7}";
                var salesOrderList = _context.SP_SearchSalesOrdersDtos
                                .FromSqlRaw<SP_SearchSalesOrdersDto>(storedName, parameters);
           
                return Shared.Helpers.PaginationHelper.Create(salesOrderList.AsEnumerable().ToList().AsQueryable(), pageNum, pageSize);
            }
            catch (Exception)
            {
                throw;
            }

        }

        public bool CreateCashReceipt(CashReceiptDto cashReceipt)
        {
            try
            {
                object[] parameters = { 
                    cashReceipt.FDate,
                    cashReceipt.AuditDate,
                    cashReceipt.CustomerID,
                    cashReceipt.Value,
                    cashReceipt.FNote,
                    cashReceipt.BranchID,
                    cashReceipt.CashID,
                    cashReceipt.KadiID,
                    cashReceipt.FID,
                    cashReceipt.CashType,
                    cashReceipt.PayAccount,
                    cashReceipt.CustomerAccountID,
                    cashReceipt.CashReceiptText,
                    cashReceipt.SalesOrderText,
                    cashReceipt.UserID
                };

                var StoredName = "[dbo].[SP_CreateCashReceipt] {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14}";

                int rowsAffected = _context.Database.ExecuteSqlRaw(StoredName, parameters);
                return rowsAffected >  0;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public bool CreateVoucherReceipt(VoucherReceiptDto voucherReceiptDto)
        {
            try
            {
                object[] parameters = {
                    voucherReceiptDto.BranchID,
                    voucherReceiptDto.CashID,
                    voucherReceiptDto.Value,
                    voucherReceiptDto.FDate,
                    voucherReceiptDto.FNote,
                    voucherReceiptDto.FID,
                    voucherReceiptDto.CustomerID,
                    voucherReceiptDto.CashType,
                    voucherReceiptDto.AuditDate
                };

                var StoredName = "[dbo].[SP_CreateVoucherReceipt] {0},{1},{2},{3},{4},{5},{6},{7},{8}";

                int rowsAffected = _context.Database.ExecuteSqlRaw(StoredName, parameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool DeleteSalesOrder(long SalesOrderId, int BranchId, int CashId, string Note, string PayAccount, long CustomerAccountID, int UserID, string CashReceiptText, string SalesOrderText)
        {
            try
            {
                object[] parameters = {
                    SalesOrderId,
                    BranchId,
                    CashId,
                    Note,
                    PayAccount,
                    CustomerAccountID,
                    UserID,
                    CashReceiptText,
                    SalesOrderText
                };

                string storedProcedure = "[dbo].[SP_DeleteSalesOrder] {0},{1},{2},{3},{4},{5},{6},{7},{8}";
                int affectedRowsNo = _context.Database.ExecuteSqlRaw(storedProcedure, parameters);
                return affectedRowsNo > 0;
            }
            catch (Exception ex)
            {
                return false;
            }

        }
    }
}

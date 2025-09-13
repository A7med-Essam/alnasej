using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder.VoucherReceipt;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.Abstraction.SalesManagment
{
    public interface ISPSalesManagementRepository
    {
        Task<List<SP_StoreItemDto>> GetStoreItems(int branchID, int storeID, int SubStoreID);
        Task<List<SP_TransReturnDto>> GetTransReturnDTL_SelectBySalesInvoiceNo(int InvID);
        Task<List<ManItemProperty>> SelectAllManItemProperty(SP_SearchManItemProrertyDto sP_SearchManItemProrertyDto);
         SP_GetOrderHdrDto Getorderhdr(int salseOrderID, string storeFinishBranchID);
        PaginationObject<SP_SearchSalesOrdersDto> SearchSalesOrders(SalesOrderSearchDto salesOrderSearchDto, int pageNum, int pageSize);
        bool CreateCashReceipt(CashReceiptDto cashReceipt);
        bool CreateVoucherReceipt(VoucherReceiptDto voucherReceiptDto);
        bool DeleteSalesOrder(long SalesOrderId, int BranchId, int CashId, string Note, string PayAccount, long CustomerAccountID, int UserID, string CashReceiptText, string SalesOrderText);
    }
}

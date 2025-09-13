using AlnaseejErp.Domain.DTOs.ProductionManagement;
using AlnaseejErp.Domain.DTOs.SalesManagment.CashTrans;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder.VoucherReceipt;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.SalesManagment.Abstraction
{
    public interface ISalesOrderServices
    {
        PaginationObject<SP_SearchSalesOrdersDto> SearchSalesOrders(SalesOrderSearchDto salesOrderSearchDto, int pageNum, int pageSize);
        SalesOrderDto GetById(int transOutHdrID);    
        Task<int> PostSalesOrder(long salesOdredID, UserInfoDTO userInfo);
        Task<List<CashTransDto>> GetSalesOrderCashTrans(int fID);
        Task<SalesOrderDto> Create(int branchID, int userID, SalesOrderDto salesOrderDto);
        List<TransOutManListItemDto> GetCustomerSizes(int customerId);
        Task<SalesOrderCostDto> CalculateItemsCost(SalesOrderCostDto salesOrderCost);
        Task<SalesOrderDto> CopySalesOrder(int transOutHdrID, int branchID, int userID);
        Task<bool> CreateCashReceipt(PostCashReceiptDto model, CashReceiptDto receivableDto, double userPrePaid, int language);
        IEnumerable<ReturnDtlDto> GetReturns(int salesOrderID);
        Task<string> PostReturns(ReturnDto returnobj, UserInfoDTO userInfo);
        IEnumerable<ReturnViewDto> GetReturnView(int salesOrderID);
        Task<string> DeliveredToCustomer(DeliverToCustomerDto dto, UserInfoDTO userInfo);
        Task<bool> CreateVoucherReceipt(PostVoucherReceiptDto voucherReceiptDto, VoucherReceiptDto newVoucherReceipt, double userPrePaid, int language);
        Task<bool> Delete(int language, long salesOrderId, int branchId, int userId);
        void Update(SalesOrderDto salesOrderDto);
        Task<bool> Invoice(UserInfoDTO userData);
    }
}

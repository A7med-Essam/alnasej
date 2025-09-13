using AlnaseejErp.Domain.DTOs.SalesManagment.SealseOrederRady;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.SalesManagment.Abstraction
{
    public interface ISalesordersReadyServices
    {
        Task<List<CommonSimpleDTO>> GetItemListOfValues(int CashInvoiceType);
        Task<SP_StoreItemDto> GetItemByID(int CashInvoiceType, long itemID);
        Task<SalesOrderHdrDto> Save(SalesOrderHdrUpdateDto salesOrderHdrUpdateDto, UserInfoDTO userInfo);
        Task<PaginationObject<SalesOrderHdrSearchReturnDto>> SalesOrderHdrSearh(int? invID, string customerName, string customerMobile, DateTime? date, int pageNum, int pageSize);
        SalesOrderHdrDto GetSalesOrderReadyByID(int invID);
        Task<bool> Update(SalesOrderHdrUpdateDto salesOrderHdrUpdateDto, int CashInvoiceType);
        Task<bool> Post(PostSalesOrderDto postSalesOrderDto, int branchId);
        Task<bool> Delete(int FInvId);
        Task<List<SP_TransReturnDto>> ShowReturnOrderReady(int invID);
        Task<string> ReturnOrderReady(ReturndSalesOrderHdrDto returndSalesOrderHdrDto, int CashInvoiceType, UserInfoDTO userInfo);
    }
}
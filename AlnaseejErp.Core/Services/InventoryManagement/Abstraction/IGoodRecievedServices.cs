using AlnaseejErp.Domain.DTOs.InventoryManagement;
using AlnaseejErp.Domain.DTOs.InventoryManagement.Count;
using AlnaseejErp.Domain.DTOs.InventoryManagement.GoodReceived;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.SP;

namespace AlnaseejErp.Core.Services.InventoryManagement.Abstraction
{
    public interface IGoodReceivedServices
    {
        Task<PaginationObject<GoodRecieveHdrDto>> SearchTransferHdr(InventorySearchDto inventorySearchDto, int Type, int pageNum, int pageSize);
        Task<GoodRecieveHdrDto> GetTransferHdrById(int id,bool posted);
        Task<GoodRecieveHdrDto> AddTransferHdr(GoodRecieveHdrUpdateDto transferHdrDto,UserInfoDTO userInfoDTO);
        Task<bool> UpdateTransferHdr(GoodRecieveHdrUpdateDto transferHdrDto);
        Task<bool> DeleteTransferHdr(int id);
        Task<bool> PostTransferHdr(GoodRecieveHdrUpdateDto transferHdrDto);
        List<SearchTransferOrderDto> SearchTransferOrders(SearchTransferOrderParamsDto searchTransferOrderDto, int branchId);
    }
}

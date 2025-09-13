using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.ProductManagement.Abstraction
{
    public interface IItemServices
    {
        Task<PaginationObject<TblItemDto>> GetAllItems(int pageNum, int pagSize);
        Task<PaginationObject<TblItemDto>> GetAllItemsFilterd(ItemSearchDto itemSearchDto,int pageNum, int pagSize);
        Task<PaginationObject<TblItemDto>> GetItemsByGroupID(long GroupID, int pageNum, int pageSize);
        Task<TblItemDto> GetItemById(long itmeID);
        Task<bool> CreateItem(TblItemDto itemDto);
        Task<bool> UpdateItem(TblItemDto itemDto);
        Task<bool> DeleteItem(long ItemId);
        IEnumerable<CommonSimpleDTO> Search(string txt);
    }
}

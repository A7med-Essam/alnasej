using AlnaseejErp.Domain.DTOs.InventoryManagement;
using AlnaseejErp.Domain.DTOs.InventoryManagement.Count;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.InventoryManagement.Abstraction
{
    public interface IInventoryCountServices
    {
        //  Task<bool> SaveInventoryCount(InventoryCountDto inventoryCountDto);
        Task<PaginationObject<InventoryHdrDto>> SearchInventoryHdr(InventorySearchDto inventorySearchDto, int pageNum, int pageSize);
        Task<InventoryHdrDto> GetInventoryHdrById(int inventoryId, int language);
        Task<InventoryHdrDto> ShowInventoryCount(int branchId, int storeId, int subStoreId);
        Task<InventoryHdrDto> AddInventoryHdr(InventoryHdrUpdatDto inventoryHdrDto);
        Task<bool> UpdateInventoryHdr(InventoryHdrUpdatDto inventoryHdrDto);
        Task<bool> DeleteInventoryHdr(int inventoryHdrId);
        Task<bool> PostInventoryHdr(InventoryHdrUpdatDto inventoryHdrDto,UserInfoDTO userInfoDto);
    }
}
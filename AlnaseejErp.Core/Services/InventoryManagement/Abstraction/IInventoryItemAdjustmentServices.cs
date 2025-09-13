using AlnaseejErp.Domain.DTOs.InventoryManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.InventoryManagement.Abstraction
{
    public interface IInventoryItemAdjustmentServices
    {
        Task<bool> SaveInventoryItemAdjustment(InventoryItemAdjustmentDto inventoryItemAdjustmentDto);
        Task<InventoryItemAdjustmentDto> SearchInventoryItem(int branchId, int storeId, int subStoreId, long ItemId);


    }
}

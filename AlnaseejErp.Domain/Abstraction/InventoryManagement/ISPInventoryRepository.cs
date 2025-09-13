using AlnaseejErp.Domain.DTOs.InventoryManagement.Count;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.InventoryCount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.Abstraction.InventoryManagement
{
    public interface ISPInventoryRepository
    {
        Task<List<Sp_ShowInventoryCountDto>> ShowInventoryCount(int branchId, int storeID, int subStoreId);
        Task<List<SP_InventoryHdrDto>> SearchInventoryCount(params object[] paramters);
        Task<List<SP_TransferHdrDto>> SearchTransferHdr(string stored,params object[] paramters);
        Task<SP_TransferHdrDto> GetTransferHdrById(params object[] paramters);


    }
}

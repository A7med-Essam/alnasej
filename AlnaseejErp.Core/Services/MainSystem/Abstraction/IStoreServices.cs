using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.Services.MainSystem.Abstraction
{
   public  interface IStoreServices
    {
        Task<PaginationObject<SP_GetTblStoresDto>> GetAllStores(int pageId, int take);
        Task<bool> CreateStore(StoreDto departmentDto);
        Task<bool> UpdateStore(StoreDto departmentDto);
        Task<bool> DeleteStore(int id);
        Task<StoreDto> GetStoreById(int id);
    }
}

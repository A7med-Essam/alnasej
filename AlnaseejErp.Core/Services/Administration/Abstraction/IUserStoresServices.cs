using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.Administration;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.Services.Administration.Abstraction
{
 public   interface IUserStoresServices
 {
        Task<PaginationObject<Sp_UserStoresDto>>  GetUserStoresByUserId(int id, int pageNum = 1, int pageSize = 10);
     Task<bool> UpdateUserStores(List<UserStoreDto> userStoresDtos);

 }
}

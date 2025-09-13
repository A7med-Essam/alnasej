using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.MainSystem.Abstraction
{
    public interface IUserItemGroupServices
    {
        Task<PaginationObject<UserItemGroupDto>> GetAllUserItemGroups(int pageNum, int pagSize);
        Task<UserItemGroupDto> GetUserItemGroupById(int uIGID);
        Task<bool> CreateUserItemGroup(UserItemGroupDto userItemGroupDto);
        Task<bool> UpdateUserItemGroup(UserItemGroupDto userItemGroupDto);
        Task<bool> DeleteUserItemGroup(int uIGID);
    }
}

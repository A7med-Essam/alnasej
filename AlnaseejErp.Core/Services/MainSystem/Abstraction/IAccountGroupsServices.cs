using AlnaseejErp.Domain.DTOs.MainSystem.AccountGroups;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.MainSystem.Abstraction
{
    public interface IAccountGroupsServices
    {
        Task<PaginationObject<AccountGroupsDto>> GetAllAccountGroups(int pageNum, int pagSize);
        Task<AccountGroupsDto> GetAccountGroupById(int Id);
        Task<bool> CreateAccountGroup(AccountGroupsDto cityDto);
        Task<bool> UpdateAccountGroup(AccountGroupsDto cityDto);
        Task<bool> DeleteAccountGroup(int Id);
    }
}

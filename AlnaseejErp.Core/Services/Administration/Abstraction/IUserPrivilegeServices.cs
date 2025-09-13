using AlnaseejErp.Domain.DTOs.Administration.UserPrivileges;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlnaseejErp.Core.Services.Administration.Abstraction
{
    public interface IUserPrivilegeServices
    {
        PaginationObject<Sp_UserPrivilegeDto> GetByUserId(int UserID, int pageId, int take);
        Task<bool> UpdateUserPrivilege(List<UserPrivilegeDto> userPrivilegeDtos);
        Sp_UserPrivilegePageDto GetByPageID(int UserID, int pageId);
    }
}

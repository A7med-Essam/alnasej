using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.Administration.UserGroups;
using AlnaseejErp.Shared.DTOs;

namespace AlnaseejErp.Core.Services.Administration.Abstraction
{
    public interface IUserGroupsServices
    {
        Task<bool> CreateGroup(TblGrouphdrDto groupDto);
        Task<bool> UpdateGroup(TblGrouphdrDto groupDto);
        Task<bool> DeleteGroup(int  id);

        Task<TblGrouphdrDto> GetById(long groupId);
        Task<PaginationObject<TblGrouphdrDto>> GetAll(int pageNum , int pageSize );
    }
}

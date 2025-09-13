using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.Administration;

namespace AlnaseejErp.Core.Services.Administration.Abstraction
{
    public interface IPermissionHeadServices
    {
        Task<List<PermissionHeadDto>> GetPermissionHead(int groupId);
        Task<bool> AddGroupPermissios(List<GroupPermissionDto> groupPermissionDtos);
    }
}

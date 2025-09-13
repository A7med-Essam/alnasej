using AlnaseejErp.Shared.BaseController;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.DTOs.Administration;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;

namespace AlnaseejErp.API.Controllers.Administration
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PermissionHeadController : AlnaseejErpController
    {
        private readonly IPermissionHeadServices _permissionHeadServices;

        public PermissionHeadController(IPermissionHeadServices permissionHeadServices)
        {
            _permissionHeadServices = permissionHeadServices;
        }
        [HttpGet("GetPermissionHead")]
        [ProducesResponseType(typeof(GenericResponse<List<PermissionHeadDto>>), 200)]
        public async Task<IActionResult> GetPermissionHead()
        {
            var result = await _permissionHeadServices.GetPermissionHead(GetUserData().Groupid.Value);
            return Success(result);
        }

        [HttpPost("AddGroupPermissios")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> AddGroupPermissios(List<GroupPermissionDto> groupPermissionDtos)
        {
            var result = await _permissionHeadServices.AddGroupPermissios(groupPermissionDtos);
            return Success(result);
        }
    }
}

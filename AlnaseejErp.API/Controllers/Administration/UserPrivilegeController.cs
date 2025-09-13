using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.DTOs.Administration.UserPrivileges;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;

namespace AlnaseejErp.API.Controllers.Administration
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class UserPrivilegeController : AlnaseejErpController
    {
        private readonly IUserPrivilegeServices _userPrivilegeServices;

        public UserPrivilegeController(IUserPrivilegeServices userPrivilegeServices)
        {
            _userPrivilegeServices = userPrivilegeServices;
        }

        [HttpGet("GetByUserId")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_UserPrivilegeDto>>), 200)]
        public IActionResult GetByUserId(int UserID, int pageNum = 1, int pageSize = 10)
        {
            var result = _userPrivilegeServices.GetByUserId(UserID, pageNum,pageSize);
            return Success(result);
        }


        [HttpGet("GetByPageID")]
        [ProducesResponseType(typeof(GenericResponse<Sp_UserPrivilegePageDto>), 200)]
        public IActionResult GetByPageID( int pageID )
        {
            var result = _userPrivilegeServices.GetByPageID(GetUserId(), pageID);
            return Success(result);
        }

        [HttpPost("UpdateUserPrivilege")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Create([FromBody]List<UserPrivilegeDto> userPrivilegeDtos)
        {
            var result = await _userPrivilegeServices.UpdateUserPrivilege(userPrivilegeDtos);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success();
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.DTOs.Administration.UserGroups;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;

namespace AlnaseejErp.API.Controllers.Administration
{
    [Route("api/Administration/[controller]")]
    [ApiController]
    [Authorize]

    public class UserGroupsController : AlnaseejErpController
    {
        private readonly IUserGroupsServices  _userGroupsServices;

        public UserGroupsController(IUserGroupsServices userGroupsServices)
        {
            _userGroupsServices = userGroupsServices;
        }
        
        [HttpPost("Create")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Create([FromBody] TblGrouphdrDto groupDto)
        {
            var result = await _userGroupsServices.CreateGroup(groupDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpPost("Update")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Update([FromBody] TblGrouphdrDto groupDto)
        {
            var result = await _userGroupsServices.UpdateGroup(groupDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpGet("GetById")]
        [ProducesResponseType(typeof(GenericResponse<TblGrouphdrDto>), 200)]
        public async Task<IActionResult> GetById(long groupId)
        {
            var result = await _userGroupsServices.GetById(groupId);
            return Success(result);
        }
        [HttpGet("GetAll")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<TblGrouphdrDto>>), 200)]
        public async Task<IActionResult> GetAll(int pageNum = 1, int pageSize = 10)
        {
            var result = await _userGroupsServices.GetAll( pageNum ,pageSize );
            return Success(result);
        }
        
        [HttpPost("Delete")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Delete( int id)
        {
            var result = await _userGroupsServices.DeleteGroup(id);
            return  Success(result);
        }

    }
}

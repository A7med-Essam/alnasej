using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.DTOs.MainSystem;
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

namespace AlnaseejErp.API.Controllers.MainSystem
{
    [Route("api/MainSystem/[controller]")]
    [ApiController]
    [Authorize]

    public class UserItemGroupController : AlnaseejErpController
    {
        private readonly IUserItemGroupServices _userItemGroupServices;
        public UserItemGroupController(IUserItemGroupServices userItemGroupServices)
        {
            _userItemGroupServices = userItemGroupServices;
        }

        [HttpGet("GetAllUserItemGroups")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<UserItemGroupDto>>), 200)]
        public async Task<IActionResult> GetAllCities(int pageNum = 1, int pageSize = 10)
        {
            var result = await _userItemGroupServices.GetAllUserItemGroups(pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetUserItemGroupById")]
        [ProducesResponseType(typeof(GenericResponse<UserItemGroupDto>), 200)]
        public async Task<IActionResult> GetUserItemGroupById(int uIGID)
        {
            var result = await _userItemGroupServices.GetUserItemGroupById(uIGID);
            return Success(result);
        }

        [HttpPost("CreateUserItemGroup")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateUserItemGroup([FromBody] UserItemGroupDto userItemGroupDto)
        {
            var result = await _userItemGroupServices.CreateUserItemGroup(userItemGroupDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);

            return Success(result);
        }

        [HttpPost("UpdateUserItemGroup")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateUserItemGroup([FromBody] UserItemGroupDto  userItemGroupDto)
        {
            var result = await _userItemGroupServices.UpdateUserItemGroup(userItemGroupDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);

            return Success(result);

        }
        
        [HttpGet("DeleteUserItemGroup")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteUserItemGroup(int uIGID)
        {
            var result = await _userItemGroupServices.DeleteUserItemGroup(uIGID);
            return Success(result);
        }
    }
}

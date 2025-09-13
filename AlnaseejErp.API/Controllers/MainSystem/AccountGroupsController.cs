using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.DTOs.MainSystem.AccountGroups;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace AlnaseejErp.API.Controllers.MainSystem
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AccountGroupsController : AlnaseejErpController
    {
        private readonly IAccountGroupsServices _accountGroupsServices;
        public AccountGroupsController(IAccountGroupsServices accountGroupsServices)
        {
            _accountGroupsServices = accountGroupsServices;
        }

        [HttpGet("GetAllAccountGroups")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<AccountGroupsDto>>), 200)]
        public async Task<IActionResult> GetAllCities(int pageNum = 1, int pagSize = 10)
        {
            var result = await _accountGroupsServices.GetAllAccountGroups(pageNum, pagSize);
            return Success(result);
        }

        [HttpPost("CreateAccountGroup")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateAccountGroup([FromBody] AccountGroupsDto accGroupDto)
        {
            if (ModelState.IsValid)
            {
                var result = await _accountGroupsServices.CreateAccountGroup(accGroupDto);
                if (!result)
                    return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
                return Success(result);
            }
            else
            {
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            }
        }

        [HttpPost("UpdateAccountGroup")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateAccountGroup([FromBody] AccountGroupsDto accGroupDto)
        {
            if (ModelState.IsValid)
            {
                var result = await _accountGroupsServices.UpdateAccountGroup(accGroupDto);
                if (!result)
                    return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
                return Success(result);
            }
            else
            {
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            }
        }

        [HttpGet("GetAccountGroupById")]
        [ProducesResponseType(typeof(GenericResponse<AccountGroupsDto>), 200)]
        public async Task<IActionResult> GetAccountGroupById(int Id)
        {
            var result = await _accountGroupsServices.GetAccountGroupById(Id);
            return Success(result);
        }

        [HttpGet("DeleteAccountGroup")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<bool>>), 200)]
        public async Task<IActionResult> DeleteCity(int Id)
        {
            var result = await _accountGroupsServices.DeleteAccountGroup(Id);
            return Success(result);
        }
    }
}

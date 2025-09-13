using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.DTOs.Administration.UserBankAccounts;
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
    public class UserBankAccountController : AlnaseejErpController
    {
        private readonly IUserBankAccountServices _userBankAccountServices;

        public UserBankAccountController(IUserBankAccountServices userBankAccountServices)
        {
            _userBankAccountServices = userBankAccountServices;
        }

        [HttpGet("GetAll")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<UserBankAccountDto>>), 200)]
        public async Task<IActionResult> GetAll(int pageNum =1, int pageSize =10)
        {
            var result = await _userBankAccountServices.GetAll( pageNum,  pageSize);
            return Success(result);
        }

        [HttpGet("GetUserBankAccountByUserId")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<UserBankAccountDto>>), 200)]
        public async Task<IActionResult> GetByUserId(int userID , int pageNum =1, int pageSize =10)
        {
            var result = await _userBankAccountServices.GetByUserId(userID ,pageNum,pageSize);
            return Success(result);
        }

        [HttpPost("Create")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Create([FromBody] List<UserBankAccountDto> userBankAccountCollection)
        {
            var result = await _userBankAccountServices.SaveUserBankAccount(userBankAccountCollection);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);

            return Success();
        }
    }
}
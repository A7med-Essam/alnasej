using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.DTOs.Administration.UserCashes;
using AlnaseejErp.Domain.DTOs.Administration.UserCashFields;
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
    public class UserCashController : AlnaseejErpController
    {
        private readonly IUserCashServices _userCashServices;

        public UserCashController(IUserCashServices userCashServices)
        {
            _userCashServices = userCashServices;
        }

        [HttpGet("GetAllUserCash")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<UserCashDto>>), 200)]
        public async Task<IActionResult> GetAllUserCash(int pageNum=1, int pageSize=10)
        {
            var result = await _userCashServices.GetAllUserCash( pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetUserCashByUserId")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_UserCashDto>>), 200)]
        public IActionResult GetUserCashByUserId(int UserID , int pageNum = 1, int pageSize = 10)
        {
            var result = _userCashServices.GetUserCashByUserId(UserID ,  pageNum , pageSize);
            return Success(result);
        }

        [HttpPost("SaveUserCash")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Create([FromBody]List<UserCashDto> userCashCollection)
        {
            var result = await _userCashServices.SaveUserCash(userCashCollection);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);

            return Success();
        }
    }
}

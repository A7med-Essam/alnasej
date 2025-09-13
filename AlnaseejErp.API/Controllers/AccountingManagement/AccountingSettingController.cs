using AlnaseejErp.Core.Services.AccountingManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace AlnaseejErp.API.Controllers.AccountingManagement
{
    [Route("api/AccountingManagement/[controller]")]
    [Authorize]
    public class AccountingSettingController: AlnaseejErpController
    {
        readonly IAccountingSettingService _accountingSettingService;

        public AccountingSettingController(IAccountingSettingService accountingSettingService)
        {
            _accountingSettingService = accountingSettingService;
        }



        [HttpGet("get")]
        [ProducesResponseType(typeof(GenericResponse<AccountingSettingDto>), 200)]

        public async Task<IActionResult> Get(int Id)
        {
            var result = await _accountingSettingService.GetGLSettings(Id);

            return Success(result);
        }

        [HttpPut("Update")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Update([FromQuery] AccountingSettingDto costCenterDto)
        {
            var result = await _accountingSettingService.Update(costCenterDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
    }
}

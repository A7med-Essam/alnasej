using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Shared.BaseController;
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
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class CompanySettingController : AlnaseejErpController
    {
        private readonly ICompanySettingServices _companySettingServices;

        public CompanySettingController(ICompanySettingServices companySettingServices)
        {
            _companySettingServices = companySettingServices;
        }

        [HttpPost("CreateCompanySetting")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateCountry([FromBody] CompanySettingDto companySettingDto)
        {
            var result = await _companySettingServices.CreateCompanySetting(companySettingDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.DTOs.Administration.UserGroups;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;

namespace AlnaseejErp.API.Controllers.MainSystem
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class CompanyController : AlnaseejErpController
    {
        private readonly ICompanyServices _companyServices;

        public CompanyController( ICompanyServices companyServices)
        {
            _companyServices = companyServices;
        }

        [HttpPost("Save")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> SaveCompany([FromBody] CompanyDto companyDto)
        {
            var result = await _companyServices.Save(companyDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
        [HttpGet("Get")]
        [ProducesResponseType(typeof(GenericResponse<CompanyDto>), 200)]
        public async Task<IActionResult> Get()
        {
            var result = await _companyServices.Get();
            return Success(result);
        }


    }
}

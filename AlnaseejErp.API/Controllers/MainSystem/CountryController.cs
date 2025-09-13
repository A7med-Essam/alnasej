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

    public class CountryController : AlnaseejErpController
    {
        private readonly ICountryServices _countryServices;

        public CountryController( ICountryServices countryServices)
        {
            _countryServices = countryServices;
        }

        [HttpPost("CreateCountry")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateCountry([FromBody] CountryDto countryDto)
        {
            var result = await _countryServices.CreateCountry(countryDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpPost("UpdateCountry")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateCountry([FromBody] CountryDto countryDto)
        {
            var result = await _countryServices.UpdateCountry(countryDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpGet("GetCountryById")]
        [ProducesResponseType(typeof(GenericResponse<CountryDto>), 200)]
        public async Task<IActionResult> GetCountryById(int  id)
        {
            var result = await _countryServices.GetById(id);
            return Success(result);
        }

        [HttpGet("GetAllCountries")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<CountryDto>>), 200)]
        public async Task<IActionResult> GetAllCountries(int pageNum=1, int pageSize=10)
        {
            var result = await _countryServices.GetAll(pageNum, pageSize);
            return Success(result);
        }
        [HttpPost("DeleteCountry")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteCountry(int id)
        {
            var result = await _countryServices.DeleteCountry(id);
            return Success(result);
        }
    }
}

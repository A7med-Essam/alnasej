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

    public class CityController : AlnaseejErpController
    {
        private readonly ICityServices _cityServices;
        public CityController(ICityServices cityServices)
        {
            _cityServices = cityServices;
        }

        [HttpGet("GetAllCities")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<CityDto>>), 200)]
        public async Task<IActionResult> GetAllCities(int pageNum = 1, int pageSize = 10)
        {
            var result = await _cityServices.GetAllCities(pageNum, pageSize);
            return Success(result);
        }

        [HttpPost("CreateCity")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateCity([FromBody] CityDto cityDto)
        {
            if (ModelState.IsValid)
            {
                var result = await _cityServices.CreateCity(cityDto);
                if (!result)
                    return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
                return Success(result);
            }
            else
            {
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            }
        }

        [HttpPost("UpdateCity")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateCity([FromBody] CityDto cityDto)
        {
            if (ModelState.IsValid)
            {
                var result = await _cityServices.UpdateCity(cityDto);
                if (!result)
                    return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
                return Success(result);
            }
            else
            {
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            }
        }

        [HttpGet("GetCityById")]
        [ProducesResponseType(typeof(GenericResponse<CountryDto>), 200)]
        public async Task<IActionResult> GetCityById(int cityId)
        {
            var result = await _cityServices.GetCityById(cityId);
            return Success(result);
        }

        [HttpGet("DeleteCity")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<bool>>), 200)]
        public async Task<IActionResult> DeleteCity(int cityId)
        {
            var result = await _cityServices.DeleteCity(cityId);
            return Success(result);
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.DTOs.Administration;
using AlnaseejErp.Domain.DTOs.Administration.UserGroups;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;

namespace AlnaseejErp.API.Controllers.Administration
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class ModelPriceSettingController : AlnaseejErpController
    {
        private readonly IModelPriceSettingServices _modelPriceSettingServices;

        public ModelPriceSettingController(IModelPriceSettingServices modelPriceSettingServices)
        {
            _modelPriceSettingServices = modelPriceSettingServices;
        }


        [HttpPost("UpdateModelPriceSetting")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateModelPriceSetting([FromBody] ModelPriceSettingDto modelPriceSettingDto)
        {
            var result = await _modelPriceSettingServices.UpdateModelPriceSetting(modelPriceSettingDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpGet("GetModelPriceSettingById")]
        [ProducesResponseType(typeof(GenericResponse<ModelPriceSettingDto>), 200)]
        public async Task<IActionResult> GetModelPriceSettingById(int id)
        {
            var result = await _modelPriceSettingServices.GetById(id);
            return Success(result);
        }

        [HttpGet("GetAllModelPriceSetting")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<ModelPriceSettingDto>>), 200)]
        public async Task<IActionResult> GetAllModelPriceSetting(int pageNum = 1, int pageSize = 10)
        {
            var result = await _modelPriceSettingServices.GetAllModelPriceSetting( pageNum , pageSize );
            return Success(result);
        }
    }
}

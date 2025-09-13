using AlnaseejErp.Core.Services.ProductManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.ProductManagement;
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

namespace AlnaseejErp.API.Controllers.ProductManagement
{
    [Route("api/ProductManagement/[controller]")]
    [ApiController]
    [Authorize]

    public class MeasurementUnitController : AlnaseejErpController
    {
        private readonly IMeasurementUnitServices _measurementUnitServices;

        public MeasurementUnitController(IMeasurementUnitServices measurementUnitServices)
        {
            _measurementUnitServices = measurementUnitServices;
        }

        [HttpGet("GetAllMeasurementUnits")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<TblSlsUnitDto>>), 200)]
        public async Task<IActionResult> GetAllMeasurementUnits(int pageNum, int pageSize)
        {
            var result = await _measurementUnitServices.GetAllMeasurementUnits(pageNum,pageSize);
            return Success(result);
        }

        [HttpGet("GetMeasurementUnitById")]
        [ProducesResponseType(typeof(GenericResponse<TblSlsUnitDto>), 200)]
        public async Task<IActionResult> GetMeasurementUnitById(int measurementUnitID)
        {
            var result = await _measurementUnitServices.GetMeasurementUnitById(measurementUnitID);
            return Success(result);
        }

        [HttpPost("CreateMeasurementUnit")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateMeasurementUnit([FromBody] TblSlsUnitDto measurementUnitDto)
        {
            var result = await _measurementUnitServices.CreateMeasurementUnit(measurementUnitDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpPost("UpdateMeasurementUnit")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateMeasurementUnit([FromBody] TblSlsUnitDto measurementUnitDto)
        {
            var result = await _measurementUnitServices.UpdateMeasurementUnit(measurementUnitDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpGet("DeleteMeasurementUnit")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteMeasurementUnit(int measurementUnitID)
        {
            var result = await _measurementUnitServices.DeleteMeasurementUnit(measurementUnitID);
            if (!result)
                return Error((int)ErrorMessages.Error_Deleting_Data, (int)HttpStatusCode.BadRequest);
            return Success();
        }
    }
}

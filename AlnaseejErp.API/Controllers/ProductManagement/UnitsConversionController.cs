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

    public class UnitsConversionController : AlnaseejErpController
    {
        private readonly IUnitsConversionServices _unitsConversionServiceses;

        public UnitsConversionController(IUnitsConversionServices unitsConversionServices)
        {
            _unitsConversionServiceses  = unitsConversionServices;
        }

        [HttpGet("GetAllunitsConversions")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<TblUnitsConversionDto>>), 200)]
        public async Task<IActionResult> GetAllunitsConversions(int pageNum = 1, int pageSize = 10)
        {
            var result = await _unitsConversionServiceses.GetAllIUnitsConversions(pageNum, pageSize);
            return Success(result);
        }
        
        [HttpGet("GetunitsConversionById")]
        [ProducesResponseType(typeof(GenericResponse<TblUnitsConversionDto>), 200)]
        public async Task<IActionResult> GetunitsConversionById(int ItmeID)
        {
            var result = await _unitsConversionServiceses.GetUnitsConversionById(ItmeID);
            return Success(result);
        }

        [HttpPost("CreateunitsConversion")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateunitsConversion([FromBody] TblUnitsConversionDto unitsConversionDto)
        {
            var result = await _unitsConversionServiceses.CreateUnitsConversion(unitsConversionDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpPost("UpdateunitsConversion")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateunitsConversion([FromBody] TblUnitsConversionDto unitsConversionDto)
        {
            var result = await _unitsConversionServiceses.UpdateUnitsConversion(unitsConversionDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpGet("DeleteunitsConversion")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteunitsConversion(int unitsConversionID)
        {
            var result = await _unitsConversionServiceses.DeleteUnitsConversion(unitsConversionID);
            if (!result)
                return Error((int)ErrorMessages.Error_Deleting_Data, (int)HttpStatusCode.BadRequest);
            return Success();
        }
    }
}

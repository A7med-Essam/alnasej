using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.DTOs.MainSystem;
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

namespace AlnaseejErp.API.Controllers.MainSystem
{
    [Route("api/MainSystem/[controller]")]
    [ApiController]
    [Authorize]

    public class SectionController : AlnaseejErpController
    {
        private readonly ISectionServices _sectionServices;

        public SectionController(ISectionServices SectionServices)
        {
            _sectionServices = SectionServices;
        }

        [HttpGet("GetAllSections")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SectionDto>>), 200)]
        public async Task<IActionResult> GetAllSections(int pageNum = 1, int pageSize = 10)
        {
            var result = await _sectionServices.GetAllSections(pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetSectionById")]
        [ProducesResponseType(typeof(GenericResponse<SectionDto>), 200)]
        public async Task<IActionResult> GetSectionById(int sectionID)
        {
            var result = await _sectionServices.GetSectionById(sectionID);
            return Success(result);
        }

        [HttpPost("CreateSection")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateSection([FromBody] SectionDto sectionDto)
        {
            var result = await _sectionServices.CreateSection(sectionDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpPost("UpdateSection")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateSection([FromBody] SectionDto sectionDto)
        {
            var result = await _sectionServices.UpdateSection(sectionDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpPost("DeleteSection")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteSection(int sectionID)
        {
            var result = await _sectionServices.DeleteSection(sectionID);
            if (!result)
                return Error((int)ErrorMessages.Error_Deleting_Data, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
    }
}

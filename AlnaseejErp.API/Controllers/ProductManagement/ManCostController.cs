using AlnaseejErp.Core.Services.ProductManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace AlnaseejErp.API.Controllers.ProductManagement
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManCostController : AlnaseejErpController
    {
        private readonly IManCostServices _manCostServiceses;

        public ManCostController(IManCostServices manCostServices)
        {
            _manCostServiceses  = manCostServices;
        }

        [HttpGet("GetAll")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<ManCostDto>>), 200)]
        public async Task<IActionResult> GetAll(int pageNum = 1, int pageSize = 10)
        {
            var result = await _manCostServiceses.GetAll(pageNum, pageSize);
            return Success(result);
        }
        
        [HttpGet("GetById")]
        [ProducesResponseType(typeof(GenericResponse<ManCostDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _manCostServiceses.GetById(id);
            return Success(result);
        }

        [HttpPost("Create")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Create([FromBody] ManCostCreateDto dto)
        {
            var result = await _manCostServiceses.Create(dto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpPost("Update")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Update([FromBody] ManCostCreateDto Dto)
        {
            var result = await _manCostServiceses.Update(Dto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpGet("Delete")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _manCostServiceses.Delete(id);
            if (!result)
                return Error((int)ErrorMessages.Error_Deleting_Data, (int)HttpStatusCode.BadRequest);
            return Success();
        }
    }
}

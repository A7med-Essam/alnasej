using AlnaseejErp.Core.Services.AccountingManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.RequestAndResponse;

using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace AlnaseejErp.API.Controllers.AccountingManagement
{
    [Route("api/AccountingManagement/[controller]")]
    public class CurrencyController: AlnaseejErpController
    {
        private readonly ICurrencyServices _objService;
        public CurrencyController(ICurrencyServices objservice)
        {
            _objService = objservice;
        }

        [HttpPost("Create")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Create([FromQuery] CurrencyDto objDto)
        {
            var result = await _objService.Insert(objDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
        [HttpPut("Update")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Update([FromQuery] CurrencyDto objDto)
        {
            var result = await _objService.Update(objDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
        [HttpDelete("Delete")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Delete(int id)
        {
            var result = await _objService.Delete(id);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpGet("GetAll")]
        [ProducesResponseType(typeof(GenericResponse<CurrencyDto>), 200)]

        public async Task<IActionResult> GetcostCenterTree(int pageNum = 1, int pagSize = 10)
        {
            var result = await _objService.Getlist(pageNum, pagSize);

            return Success(result);
        }
        [HttpGet("GetOne")]
        [ProducesResponseType(typeof(GenericResponse<CurrencyDto>), 200)]

        public async Task<IActionResult> GetOne(int Id)
        {
            var result = await _objService.SelectByPK(Id);

            return Success(result);
        }
    }
}

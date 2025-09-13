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
    public class JournalTypeController: AlnaseejErpController
    {
        private readonly ITblJournalTypeService _objService;
        public JournalTypeController(ITblJournalTypeService objService)
        {
            _objService = objService;
        }

        [HttpPost("Create")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Create([FromQuery] TblJournalTypeDto objDto)
        {
            var result = await _objService.Insert(objDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
        [HttpPut("Update")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Update([FromQuery] TblJournalTypeDto objDto)
        {
            var result = await _objService.Update(objDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
        [HttpDelete("Delete")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Delete(long id)
        {
            var result = await _objService.Delete(id);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
      
        [HttpGet("GetAll")]
        [ProducesResponseType(typeof(GenericResponse<TblJournalTypeDto>), 200)]

        public async Task<IActionResult> GetcostCenterTree(int pageNum = 1, int pagSize = 10)
        {
            var result = await _objService.Getlist(pageNum,pagSize);

            return Success(result);
        }
        [HttpGet("GetOne")]
        [ProducesResponseType(typeof(GenericResponse<TblJournalTypeDto>), 200)]

        public async Task<IActionResult> GetOne(long Id)
        {
            var result = await _objService.SelectByPK(Id);

            return Success(result);
        }
    }
}

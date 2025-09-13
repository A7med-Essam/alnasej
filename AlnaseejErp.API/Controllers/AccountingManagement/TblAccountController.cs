using AlnaseejErp.Core.Services.AccountingManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace AlnaseejErp.API.Controllers.AccountingManagement
{
    [Route("api/AccountingManagement/[controller]")]
    [Authorize]
    public class TblAccountController : AlnaseejErpController
    {
        private readonly ITblAccountServices _tblAccountServices;

        public TblAccountController(ITblAccountServices tblAccountServices)
        {
            _tblAccountServices = tblAccountServices;

        }




        [HttpPost("Create")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Create([FromQuery] TblAccountDto tblAccountDto)
        {
            var result = await _tblAccountServices.Insert(tblAccountDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
        [HttpPut("Update")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Update([FromQuery] TblAccountDto tblAccountDto)
        {
            var result = await _tblAccountServices.Update(tblAccountDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
        [HttpDelete("Delete")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Delete(long id)
        {
            var result = await _tblAccountServices.Delete(id);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
        [HttpGet("GetNewId")]
        [ProducesResponseType(typeof(GenericResponse<long>), 200)]

        public async Task<IActionResult> GetNewId(long parentId, int digits)
        {
            var result = await _tblAccountServices.GetIdByParentId(parentId, digits);

            return Success(result);
        }
        [HttpGet("GetTblAccountTree")]
        [ProducesResponseType(typeof(GenericResponse<CommonTreeDataDto>), 200)]

        public async Task<IActionResult> GetTblAccountTree()
        {
            var result = await _tblAccountServices.SelecTblAccountTree(Language);

            return Success(result);
        }
        [HttpGet("GetOne")]
        [ProducesResponseType(typeof(GenericResponse<TblAccountDto>), 200)]

        public async Task<IActionResult> GetOne(long Id)
        {
            var result = await _tblAccountServices.SelectByPK(Id);

            return Success(result);
        }
    }
}

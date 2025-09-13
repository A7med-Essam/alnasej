using AlnaseejErp.Core.Services.AccountingManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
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
    public class TblSubAccSystemController: AlnaseejErpController
    {
        private readonly ITblSubAccSystemService _tblSubAccSystemService;
        public TblSubAccSystemController(ITblSubAccSystemService tblSubAccSystemService)
        {
            _tblSubAccSystemService = tblSubAccSystemService;
        }



        [HttpGet("GetList")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<TblSubAccSystemDto>>), 200)]

        public async Task<IActionResult> GetList(int accSystemId, int pageNum, int pagSize)
        {
            var result = await _tblSubAccSystemService.Getlist(accSystemId,pageNum,pagSize);
           
            return Success(result);
        }


        [HttpPut("UpdateList")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<TblSubAccSystemDto>>), 200)]

        public async Task<IActionResult> UpdateList(int accSystemId, int jurnalTypeId, List<TblSubAccSystemDto> objlist)
        {
            var result = await _tblSubAccSystemService.UpdateList(accSystemId, jurnalTypeId,objlist);
            if (!result)
            {
                if (!result)
                    return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            }
            return Success(result);
        }
    }
}

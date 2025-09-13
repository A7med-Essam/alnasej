using AlnaseejErp.Core.Services.AccountingManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Threading.Tasks;

namespace AlnaseejErp.API.Controllers.AccountingManagement
{
    [Route("api/AccountingManagement/[controller]")]
    [Authorize]
    public class TblCashController : AlnaseejErpController
    {
        private readonly ITblCashService _tblCashService;
        public TblCashController(ITblCashService tblCashService)
        {
            _tblCashService = tblCashService;
        }


        [HttpGet("GetAll")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<TblCashDto>>), 200)]
        public async Task<IActionResult> GetAll(int pageNum = 1, int pagSize = 10)
        {

            var result = await _tblCashService.GetAll(pageNum, pagSize);
            return Success(result);
        }

        [HttpPost("Create")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Create([FromBody] TblCashDto obj)
        {
            var result = await _tblCashService.Insert(obj);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
        [HttpPut("Update")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Update([FromBody] TblCashDto obj)
        {
            var result = await _tblCashService.Update(obj);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
        [HttpDelete("Delete")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Delete(int id)
        {
            var result = await _tblCashService.Delete(id);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
    }
}

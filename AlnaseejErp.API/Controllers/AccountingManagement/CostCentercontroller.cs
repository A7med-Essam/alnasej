using AlnaseejErp.Core.Services.AccountingManagement;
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
    public class CostCentercontroller: AlnaseejErpController
    {
        private readonly ICostCenterServices _costCenterServices;

        public CostCentercontroller(ICostCenterServices costCenterServices)
        {
            _costCenterServices = costCenterServices;

        }


        [HttpPost("Create")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Create([FromQuery] CostCenterDto costCenterDto)
        {
            var result = await _costCenterServices.Insert(costCenterDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
        [HttpPut("Update")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Update([FromQuery] CostCenterDto costCenterDto)
        {
            var result = await _costCenterServices.Update(costCenterDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
        [HttpPost("Delete")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Delete( long id)
        {
            var result = await _costCenterServices.Delete(id);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
        [HttpGet("GetNewId")]
        [ProducesResponseType(typeof(GenericResponse<long>), 200)]

        public async Task<IActionResult> GetNewId(long parentId,int digits)
        {
            var result = await _costCenterServices.GetIdByParentId(parentId,digits);
           
            return Success(result);
        }
        [HttpGet("GetcostCenterTree")]
        [ProducesResponseType(typeof(GenericResponse<CostCenterTreeDto>), 200)]

        public async Task<IActionResult> GetcostCenterTree()
        {
            var result = await _costCenterServices.SelectCostCenterTree(Language);

            return Success(result);
        }
        [HttpGet("GetOne")]
        [ProducesResponseType(typeof(GenericResponse<CostCenterTreeDto>), 200)]

        public async Task<IActionResult> GetOne(long Id)
        {
            var result = await _costCenterServices.SelectByPK(Id);

            return Success(result);
        }
    }
}

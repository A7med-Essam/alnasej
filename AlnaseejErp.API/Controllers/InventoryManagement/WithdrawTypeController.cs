using AlnaseejErp.Core.Services.InventoryManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.InventoryManagement.WithdrawTypes;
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

namespace AlnaseejErp.API.Controllers.InventoryManagement
{
    [Route("api/InventoryManagement/[controller]")]
    [ApiController]
    [Authorize]

    public class WithdrawTypeController : AlnaseejErpController
    {
        private readonly IWithdrawTypeServices _withdrawTypeServices;
        public WithdrawTypeController(IWithdrawTypeServices withdrawTypeServices)
        {
            _withdrawTypeServices = withdrawTypeServices;
        }

        [HttpGet("GetAllWithdrawTypes")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<WithdrawTypeDto>>), 200)]
        public async Task<IActionResult> GetAllWithdrawTypes(int pageNum = 1, int pageSize = 10)
        {
            var result = await _withdrawTypeServices.GetAllWithdrawTypes(pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetWithdrawTypeById")]
        [ProducesResponseType(typeof(GenericResponse<WithdrawTypeDto>), 200)]
        public async Task<IActionResult> GetWithdrawTypeById(int withdrawTypeID)
        {
            var result = await _withdrawTypeServices.GetWithdrawTypeById(withdrawTypeID);
            return Success(result);
        }

        [HttpPost("CreateWithdrawType")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateWithdrawType([FromBody] WithdrawTypeDto withdrawTypeDto)
        {
            if (ModelState.IsValid)
            {
                var result = await _withdrawTypeServices.CreateWithdrawType(withdrawTypeDto);
                if (!result)
                    return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);

                return Success(result);
            }
            else
            {
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            }
        }

        [HttpPost("UpdateWithdrawType")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateWithdrawType([FromBody] WithdrawTypeDto withdrawTypeDto)
        {
            if (ModelState.IsValid)
            {
                var result = await _withdrawTypeServices.UpdateWithdrawType(withdrawTypeDto);
                if (!result)
                    return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);

                return Success(result);
            }
            else
            {
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            }
        }

        [HttpPost("DeleteWithdrawType")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<bool>>), 200)]
        public async Task<IActionResult> DeleteWithdrawType(int withdrawTypeID)
        {
            var result = await _withdrawTypeServices.DeleteWithdrawType(withdrawTypeID);
            return Success(result);
        }
    }
}

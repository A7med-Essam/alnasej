using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.MainSystem.States;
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
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class StateController : AlnaseejErpController
    {
        private readonly IStateServices _stateServices;

        public StateController(IStateServices stateServices)
        {
            _stateServices = stateServices;
        }

        [HttpGet("GetAllStates")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<StateModelDto>>), 200)]
        public async Task<IActionResult> GetAllStates(int pageNum = 1, int pageSize = 10)
        {
            var result = await _stateServices.GetAllStates(pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetStateById")]
        [ProducesResponseType(typeof(GenericResponse<StateDto>), 200)]
        public async Task<IActionResult> GetStateById(int StateID)
        {
            var result = await _stateServices.GetStateById(StateID);
            return Success(result);
        }

        [HttpPost("CreateState")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateState([FromBody] StateDto stateDto)
        {
            var result = await _stateServices.CreateState(stateDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpPost("UpdateState")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateState([FromBody] StateDto stateDto)
        {
            var result = await _stateServices.UpdateState(stateDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpGet("DeleteState")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteState(int StateID)
        {
            var result = await _stateServices.DeleteState(StateID);
            if (!result)
                return Error((int)ErrorMessages.Error_Deleting_Data, (int)HttpStatusCode.BadRequest);
            return Success();
        }
    }
}

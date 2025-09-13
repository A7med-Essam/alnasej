using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.DTOs.Administration.UserGroups;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;

namespace AlnaseejErp.API.Controllers.MainSystem
{
    [Route("api/MainSystem/[controller]")]
    [ApiController]
    [Authorize]

    public class BrancheController : AlnaseejErpController
    {
        private readonly IBranchesServices _branchesServices;

        public BrancheController(IBranchesServices branchesServices)
        {
            _branchesServices = branchesServices;
        }

        [HttpPost("CreateBranche")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Create([FromBody] BranchesDto branchesDto)
        {
            var result = await _branchesServices.Create(branchesDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpPost("UpdateBranche")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Update([FromBody] BranchesDto branchesDto)
        {
            var result = await _branchesServices.Update(branchesDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpGet("GetBrancheById")]
        [ProducesResponseType(typeof(GenericResponse<BranchesDto>), 200)]
        public async Task<IActionResult> GetById(int  id)
        {
            var result = await _branchesServices.GetById(id);
            return Success(result);
        }

        [HttpGet("GetAllBranches")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<BranchesDto>>), 200)]
        public async Task<IActionResult> GetAll(int pageNum=1, int pageSize=10)
        {
            var result = await _branchesServices.GetAll(pageNum, pageSize);
            return Success(result);
        }
        [HttpPost("DeleteBranche")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<bool>>), 200)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _branchesServices.Delete(id);
            return Success(result);
        }
    }
}

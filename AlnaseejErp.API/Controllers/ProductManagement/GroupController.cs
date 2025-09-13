using AlnaseejErp.Core.Services.ProductManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Domain.DTOs.ProductManagement.Group;
using AlnaseejErp.Shared.BaseController;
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

namespace AlnaseejErp.API.Controllers.ProductManagement
{
    [Route("api/ProductManagement/[controller]")]
    [ApiController]
    [Authorize]

    public class GroupController : AlnaseejErpController
    {
        private readonly IGroupServices _groupServices;

        public GroupController(IGroupServices groupServices)
        {
            _groupServices = groupServices;
        }

        [HttpGet("ChartOfProducts")]
        [ProducesResponseType(typeof(GenericResponse<List<TblGroupTreeDto>>), 200)]
        public async Task<IActionResult> GetChartOfProducts()
        {
            var result = await _groupServices.GetChartOfProducts();
            return Success(result);
        }

        [HttpGet("GetGroupById")]
        [ProducesResponseType(typeof(GenericResponse<TblGroupDto>), 200)]
        public async Task<IActionResult> GetGroupById(int groupID)
        {
            var result = await _groupServices.GetGroupById(groupID);
            return Success(result);
        }

        [HttpPost("CreateGroup")]
        [ProducesResponseType(typeof(GenericResponse<TblGroupDto>), 200)]
        public async Task<IActionResult> CreateGroup([FromBody] PostGroupDto groupDto)
        {
            var result = await _groupServices.CreateGroup(groupDto);
            return Success(result);
        }

        [HttpPost("UpdateGroup")]
        [ProducesResponseType(typeof(GenericResponse<TblGroupDto>), 200)]
        public async Task<IActionResult> UpdateGroup([FromBody] PostGroupDto groupDto)
        {
            var result = await _groupServices.UpdateGroup(groupDto);
            return Success(result);
        }

        [HttpGet("DeleteGroup")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteGroup(int groupID)
        {
            var result = await _groupServices.DeleteGroup(groupID);
            if (!result)
                return Error((int)ErrorMessages.Error_Deleting_Data, (int)HttpStatusCode.BadRequest);
            return Success();
        }
    }
}

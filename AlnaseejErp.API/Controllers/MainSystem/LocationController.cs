using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.RequestAndResponse;
using AlnaseejErp.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;

namespace AlnaseejErp.API.Controllers.MainSystem
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class LocationController : AlnaseejErpController
    {
        private readonly ILocationServices _locationServices;

        public LocationController( ILocationServices locationServices)
        {
            _locationServices = locationServices;
        }

        [HttpPost("Create")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Create([FromBody] TblSubStoreDto tblSubStoreDto,int WareHouseId)
        {
            var result = await _locationServices.Create(tblSubStoreDto,WareHouseId);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpPost("Update")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Update([FromBody] TblSubStoreDto tblSubStoreDto)
        {
            var result = await _locationServices.Update(tblSubStoreDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpGet("GetById")]
        [ProducesResponseType(typeof(GenericResponse<TblSubStoreDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _locationServices.GetById(id);
            return Success(result);
        }

        [HttpGet("GetAll")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<TblSubStoreDto>>), 200)]
        public async Task<IActionResult> GetAll(int pageNum = 1, int pageSize = 10)
        {
            var result = await _locationServices.GetAll(pageNum, pageSize);
            return Success(result);
        }

        [HttpPost("DeleteLocation")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<bool>>), 200)]
        public async Task<IActionResult> DeleteLocation(int id)
        {
            var result = await _locationServices.Delete(id);
            return Success(result);
        }
    }
}

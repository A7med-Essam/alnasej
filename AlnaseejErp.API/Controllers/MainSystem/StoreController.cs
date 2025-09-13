using AlnaseejErp.Shared.BaseController;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;

namespace AlnaseejErp.API.Controllers.MainSystem
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class StoreController : AlnaseejErpController
    {
        private readonly IStoreServices _storeServices;

        public StoreController(IStoreServices storeServices)
        {
            _storeServices = storeServices;
        }

        [HttpGet("GetAllStores")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_GetTblStoresDto>>), 200)]
        public async Task<IActionResult> GetAllStores(int pageNum = 1, int pageSize = 10)
        {
            var result = await _storeServices.GetAllStores(pageNum, pageSize);
            return Success(result);
        }

        [HttpPost("CreateStore")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateStore([FromBody] StoreDto storeDto)
        {
            var result = await _storeServices.CreateStore(storeDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpPost("UpdateStore")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateStore([FromBody] StoreDto storeDto)
        {
            var result = await _storeServices.UpdateStore(storeDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpGet("GetStoreById")]
        [ProducesResponseType(typeof(GenericResponse<StoreDto>), 200)]
        public async Task<IActionResult> GetStoreById(int id)
        {
            var result = await _storeServices.GetStoreById(id);
            return Success(result);
        }


        [HttpPost("DeleteStore")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteStore(int id)
        {
            var result = await _storeServices.DeleteStore(id);
            return Success(result);
        }
    }
}

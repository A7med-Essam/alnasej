using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.RequestAndResponse;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Core.Services.InventoryManagement;
using AlnaseejErp.Core.Services.InventoryManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.InventoryManagement;
using System.Net;
using AlnaseejErp.Domain.DTOs.InventoryManagement.Count;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;

namespace AlnaseejErp.API.Controllers.InventoryManagement
{
    [Route("api/InventoryManagement/[controller]")]
    [Authorize]

    public class InventoryCountController : AlnaseejErpController
    {
        private readonly IInventoryCountServices _inventoryCountServices;
        public InventoryCountController(IInventoryCountServices inventoryCountServices)
        {
            _inventoryCountServices = inventoryCountServices;
        }

        [HttpGet("SearchInventoryCount")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<InventoryHdrDto>>), 200)]
        public async Task<IActionResult> SearchInventoryHdr([FromQuery] InventorySearchDto inventorySearchDto, int pageNum = 1, int pageSize = 10)
        {
            var result = await _inventoryCountServices.SearchInventoryHdr(inventorySearchDto, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetInventoryCountByInvId")]
        [ProducesResponseType(typeof(GenericResponse<InventoryHdrDto>), 200)]
        public async Task<IActionResult> GetInventoryHdrById(int invId)
        {
            int language = 0;
            var result = await _inventoryCountServices.GetInventoryHdrById(invId, language);
            return Success(result);
        }

        [HttpGet("ShowInventoryCount")]
        [ProducesResponseType(typeof(GenericResponse<InventoryHdrDto>), 200)]
        public async Task<IActionResult> ShowInventoryCount(int branchId, int storeId, int subStoreId)
        {
            var result = await _inventoryCountServices.ShowInventoryCount(branchId, storeId, subStoreId);
            return Success(result);
        }

        [HttpPost("CreateInventoryCount")]
        [ProducesResponseType(typeof(GenericResponse<InventoryHdrDto>), 200)]
        public async Task<IActionResult> CreateInventoryCount([FromBody] InventoryHdrUpdatDto inventoryHdrDto)
        {
            if (!ModelState.IsValid)
                return Error((int)ErrorMessages.Invalid_Data, (int)HttpStatusCode.BadRequest);
            var result = await _inventoryCountServices.AddInventoryHdr(inventoryHdrDto);
            return Success(result);
        }

        [HttpPost("UpdateInventoryCount")]
        [ProducesResponseType(typeof(GenericResponse<InventoryHdrDto>), 200)]
        public async Task<IActionResult> UpdateInventoryCount([FromBody] InventoryHdrUpdatDto inventoryHdrDto)
        {
            if (!ModelState.IsValid)
                return Error((int)ErrorMessages.Invalid_Data, (int)HttpStatusCode.BadRequest);

            var result = await _inventoryCountServices.UpdateInventoryHdr(inventoryHdrDto);
            return Success(result);
        }

        [HttpPost("PostInventoryCount")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> PostInventoryCount([FromBody] InventoryHdrUpdatDto inventoryHdrDto)
        {
            try
            {
                var result = await _inventoryCountServices.PostInventoryHdr(inventoryHdrDto, GetUserData());
                return Success(result);
            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_Posting);
            }
        }

        [HttpPost("DeleteInventoryCount")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteInventoryCount([FromQuery] int inventoryContId)
        {
            var result = await _inventoryCountServices.DeleteInventoryHdr(inventoryContId);
            return Success(result);
        }
    }
}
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
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;

namespace AlnaseejErp.API.Controllers.InventoryManagement
{
    [Route("api/InventoryManagement/[controller]")]
    [Authorize]

    public class InventoryItemAdjustmentController : AlnaseejErpController
    {
        private readonly IInventoryItemAdjustmentServices _inventoryItemAdjustmentServices;
        public InventoryItemAdjustmentController(IInventoryItemAdjustmentServices inventoryItemAdjustmentServices)
        {
            _inventoryItemAdjustmentServices = inventoryItemAdjustmentServices;
        }
        [HttpPost("SaveInventoryItemAdjustment")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> SaveInventoryItemAdjustment([FromBody] InventoryItemAdjustmentDto inventoryItemAdjustmentDto)
        {
                var result = await _inventoryItemAdjustmentServices.SaveInventoryItemAdjustment(inventoryItemAdjustmentDto);
                return Success(result);
        }
        [HttpGet("SearchInventoryItemAdjustment")]
        [ProducesResponseType(typeof(GenericResponse<InventoryItemAdjustmentDto>), 200)]
        public async Task<IActionResult> InventoryItemAdjustmentSearch(int branchId, int storeId, int subStoreId, long ItemId)
        {
            try
            {
                var result = await _inventoryItemAdjustmentServices.SearchInventoryItem(branchId, storeId, subStoreId, ItemId);
                return Success(result);
            }
            catch (Exception ex)
            {
                if(ex is BusinessException businessException)
                {
                    //TODO : Log exception
                    return Error(businessException,StatusCodes.Status400BadRequest);
                }
                throw;
            }
           
        }
    }
}

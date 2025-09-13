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
using AlnaseejErp.Domain.DTOs.InventoryManagement.GoodReceived;
using AlnaseejErp.Domain.DTOs.SP;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;

namespace AlnaseejErp.API.Controllers.InventoryManagement
{
    [Route("api/InventoryManagement/[controller]")]
    [Authorize]

    public class GoodReceivedController : AlnaseejErpController
    {
        private readonly IGoodReceivedServices _goodReceivedServices;
        public GoodReceivedController(IGoodReceivedServices goodReceivedServices)
        {
            _goodReceivedServices = goodReceivedServices;
        }

        [HttpGet("SearchGoodRecieved")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<GoodRecieveHdrDto>>), 200)]
        public async Task<IActionResult> SearchGoodRecieved([FromQuery] InventorySearchDto inventorySearchDto, bool? Recieved = null, int pageNum = 1, int pageSize = 10)
        {
            if (!ModelState.IsValid)
                return Error((int)ErrorMessages.Invalid_Data, (int)HttpStatusCode.BadRequest);
            //where curr branch
            //Type=64 revieved and  63 for not recieved 
            int Type = 0;
            if (Recieved == true)
                Type = 64;
            else if (Recieved == false)
                Type = 63;
            var result = await _goodReceivedServices.SearchTransferHdr(inventorySearchDto, Type, pageNum, pageSize);
            return Success(result);
        }

        //[HttpGet("SearchTransferOrderAction")]
        //[ProducesResponseType(typeof(GenericResponse<PaginationObject<GoodRecieveHdrDto>>), 200)]
        //public async Task<IActionResult> SearchTransferOrderAction([FromQuery] InventorySearchDto inventorySearchDto, int pageNum = 1, int pageSize = 10)
        //{

        //    //where curr branch and status=2
        //    var result = await _goodReceivedServices.SearchTransferHdr(inventorySearchDto,2, pageNum, pageSize);
        //    return Success(result);
        //}
        [HttpGet("GetTransferById")]
        [ProducesResponseType(typeof(GenericResponse<GoodRecieveHdrDto>), 200)]
        public async Task<IActionResult> GetTransferById(int transferId)
        {
            try
            {
                var result = await _goodReceivedServices.GetTransferHdrById(transferId, posted: true);
                return Success(result);
            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                //Todo Log Error 
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_While_Getting_Data);
            }

        }
        [HttpPost("CreateTransfer")]
        [ProducesResponseType(typeof(GenericResponse<GoodRecieveHdrDto>), 200)]
        public async Task<IActionResult> CreateTransfer([FromBody] GoodRecieveHdrUpdateDto inventoryHdrDto)
        {
            var result = await _goodReceivedServices.AddTransferHdr(inventoryHdrDto ,GetUserData() );
            return Success(result);
        }

        [HttpPost("UpdateTransfer")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateTransfer([FromBody] GoodRecieveHdrUpdateDto transferHdrDto)
        {
            if (!ModelState.IsValid)
                return Error((int)ErrorMessages.Invalid_Data, (int)HttpStatusCode.BadRequest);
            var result = await _goodReceivedServices.UpdateTransferHdr(transferHdrDto);
            return Success(result);
        }
        [HttpPost("postTransfer")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> postTransfer([FromBody] GoodRecieveHdrUpdateDto transferHdrDto)
        {
            if (!ModelState.IsValid)
                return Error((int)ErrorMessages.Invalid_Data, (int)HttpStatusCode.BadRequest);
            var result = await _goodReceivedServices.PostTransferHdr(transferHdrDto);
            return Success(result);
        }

        [HttpGet("SearchTransferOrders")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public IActionResult SearchTransferOrders([FromQuery] SearchTransferOrderParamsDto searchTransferOrderDto)
        {
            int branchId = GetUserData().BranchId.HasValue ? GetUserData().BranchId.Value : 0;
            var result = _goodReceivedServices.SearchTransferOrders(searchTransferOrderDto, branchId);
            return Success(result);
        }

        [HttpPost("DeleteTransfer")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteTransfer(int trnansferId)
        {
            var result = await _goodReceivedServices.DeleteTransferHdr(trnansferId);
            return Success(result);
        }
    }
}

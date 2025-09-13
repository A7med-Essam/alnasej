using AlnaseejErp.Core.Services.InventoryManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.InventoryManagement.GoodReceived;
using AlnaseejErp.Domain.DTOs.InventoryManagement.GoodTransfer;
using AlnaseejErp.Domain.DTOs.InventoryManagement.Transfer;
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
using AlnaseejErp.Shared.Helpers;

namespace AlnaseejErp.API.Controllers.InventoryManagement
{
    [Route("api/InventoryManagement/[controller]")]
    [ApiController]
    [Authorize]
    public class GoodTransferController : AlnaseejErpController
    {
        private readonly ITransferServices _transferServices;
        public GoodTransferController(ITransferServices transferServices)
        {
            _transferServices = transferServices;
        }

        [HttpGet("SearchGoodTransfer")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<TransferHdrDto>>), 200)]
        public async Task<IActionResult> SearchGoodTransfer([FromQuery] SearchGoodTransferDto searchGoodTransferDto, int pageNum = 1, int pageSize = 10)
        {
            var result = await _transferServices.SearchGoodTransfers(searchGoodTransferDto, pageNum, pageSize);
            return Success(result);
        }

        [HttpPost("CreateGoodTransfer")]
        [ProducesResponseType(typeof(GenericResponse<TransferHdrDto>), 200)]
        public async Task<IActionResult> CreateGoodTransfer([FromBody] GoodTransferDto goodTransferDto)
        {
            if (goodTransferDto == null || !ModelState.IsValid)
                return Error((int)ErrorMessages.Invalid_Data, (int)HttpStatusCode.BadRequest);

            goodTransferDto.FUserId = GetUserId();
            var result = await _transferServices.CreateGoodTransfer(goodTransferDto);
            return Success(result);
        }

        [HttpPost("UpdateGoodTransfer")]
        [ProducesResponseType(typeof(GenericResponse<TransferHdrDto>), 200)]
        public async Task<IActionResult> UpdateGoodTransfer([FromBody] GoodTransferDto goodTransferDto)
        {
            if (goodTransferDto == null || !ModelState.IsValid)
                return Error((int)ErrorMessages.Invalid_Data, (int)HttpStatusCode.BadRequest);

            goodTransferDto.FUserId = GetUserId();
            var result = await _transferServices.UpdateGoodTransfer(goodTransferDto);
            return Success(result);
        }

        [HttpPost("PostGoodTransfer")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> PostGoodTransfer(int fID)
        {
            try
            {
                if (fID <= 0)
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Invalid_Data);

                int language = 0;
                int userId = GetUserId();
                int branchId = GetUserData().BranchId.HasValue ? GetUserData().BranchId.Value : 0;
                var result = await _transferServices.PostGoodTransfer(fID, userId, branchId, language);
                return Success(result);
            }
            catch (Exception ex)
            {
                if (ex is ApplicationException)
                    throw;
                else
                    return Error(Int32.Parse(ex.Message), StatusCodes.Status400BadRequest);
            }
        }

        [HttpPost("DeleteGoodTransfer")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteGoodTransfer([FromBody] int transferHrdID)
        {
            var result = await _transferServices.Delete(transferHrdID);
            return Success(result);
        }

        [HttpGet("GetGoodTransferById")]
        [ProducesResponseType(typeof(GenericResponse<TransferHdrDto>), 200)]
        public async Task<IActionResult> GetGoodTransferById(int transferHrdID)
        {
            var result = await _transferServices.GetById(transferHrdID);
            return Success(result);
        }

        [HttpGet("PrintGoodTransfer")]
        [ProducesResponseType(typeof(GenericResponse<TransferHdrDto>), 200)]
        public async Task<IActionResult> PrintGoodTransfer(int transferHrdID)
        {
            int language = 0;
            var result = await _transferServices.PrintGoodTransfer(transferHrdID, language);
            return Success(result);
        }
    }
}
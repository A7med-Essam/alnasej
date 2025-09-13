using AlnaseejErp.Core.Services.InventoryManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.InventoryManagement.GoodReceived;
using AlnaseejErp.Domain.DTOs.InventoryManagement.GoodTransfer;
using AlnaseejErp.Domain.DTOs.InventoryManagement.WithdrawRawMaterial;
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
    public class WithdrawRawMaterialController : AlnaseejErpController
    {
        private readonly ITransferServices _transferServices;
        public WithdrawRawMaterialController(ITransferServices transferServices)
        {
            _transferServices = transferServices;
        }

        [HttpGet("SearchWithdrawRawMaterial")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<TransferHdrDto>>), 200)]
        public async Task<IActionResult> SearchWithdrawRawmaterials([FromQuery] SearchWithdrawRawMaterialsDto searchWithdrawRawMaterialsDto, int pageNum = 1, int pageSize = 10)
        {
            try
            {
                var result = await _transferServices.SearchWithdrawRawMaterials(searchWithdrawRawMaterialsDto, pageNum, pageSize);
                return Success(result);
            }
            catch (Exception)
            {

                throw;
            }
          
        }

        [HttpPost("CreateWithdrawRawMaterial")]
        [ProducesResponseType(typeof(GenericResponse<TransferHdrDto>), 200)]
        public async Task<IActionResult> CreateWithdrawRawMaterial([FromBody] WithdrawRawMaterialDto withdrawRawMaterialDto)
        {
            if (withdrawRawMaterialDto == null || !ModelState.IsValid)
                return Error((int)ErrorMessages.Invalid_Data, (int)HttpStatusCode.BadRequest);

            int userId = GetUserId();
            var result = await _transferServices.CreateWithdrawRawMaterial(withdrawRawMaterialDto, userId);
            return Success(result);
        }

        [HttpPost("UpdateWithdrawRawMaterial")]
        [ProducesResponseType(typeof(GenericResponse<TransferHdrDto>), 200)]
        public async Task<IActionResult> UpdateWithdrawRawMaterial([FromBody] WithdrawRawMaterialDto withdrawRawMaterialDto)
        {
            try
            {
                if (withdrawRawMaterialDto == null || !ModelState.IsValid)
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Invalid_Data);

                int userId = GetUserId();
                var result = await _transferServices.UpdateWithdrawRawMaterial(withdrawRawMaterialDto, userId);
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

        [HttpPost("PostWithdrawRawMaterial")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> PostWithdrawRawMaterial(int fID)
        {
            try
            {
                if (fID <= 0)
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Invalid_Data);

                int userId = GetUserId();
                int branchId = GetUserData().BranchId.HasValue ? GetUserData().BranchId.Value : 0;
                var result = await _transferServices.PostWithdrawRawMaterial(fID, userId, branchId);
                return Success(result);
            }
            catch(Exception ex)
            {
                if (ex is ApplicationException)
                    throw;
                else
                    return Error(Int32.Parse(ex.Message), StatusCodes.Status400BadRequest);
            }
        }

        [HttpPost("DeleteWithdrawRawMaterial")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteWithdrawRawMaterial([FromBody] int transferHrdID)
        {
            var result = await _transferServices.Delete(transferHrdID);
            return Success(result);
        }

        [HttpGet("GetWithdrawRawMaterial")]
        [ProducesResponseType(typeof(GenericResponse<TransferHdrDto>), 200)]
        public async Task<IActionResult> GetWithdrawRawMaterial(int transferHrdID)
        {
            var result = await _transferServices.GetById(transferHrdID);
            return Success(result);
        }

        [HttpGet("PrintWithdrawMaterial")]
        [ProducesResponseType(typeof(GenericResponse<TransferHdrDto>), 200)]
        public async Task<IActionResult> PrintWithdrawRawMaterial(int transferHrdID)
        {
            int language = 0;
            var result = await _transferServices.PrintWithdrawRawMaterial(transferHrdID, language);
            return Success(result);
        }
    }
}
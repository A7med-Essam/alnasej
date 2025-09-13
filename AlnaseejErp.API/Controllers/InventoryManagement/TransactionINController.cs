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
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.InventoryManagement.TransIN;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;

namespace AlnaseejErp.API.Controllers.InventoryManagement
{
    [Route("api/InventoryManagement/[controller]")]
    // [Authorize]

    public class TransactionINController : AlnaseejErpController
    {
        private readonly ITransINServices _transINServices;
        public TransactionINController(ITransINServices transINServices)
        {
            _transINServices = transINServices;
        }

        [HttpPost("SaveTransactionIN")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> SaveTransactionIN([FromBody] TransINHdrUpdateDto transINDto)
        {
            try
            {

                var result = await _transINServices.SaveTransIN(transINDto);
                return Success(result, (int)SuccessMessages.Msg_Created);
            }
            catch (Exception ex)
            {
                if (ex is BusinessException businessException)
                {
                    return Error(businessException, StatusCodes.Status400BadRequest);
                }
                //TODO : Log Error 
                return Error(StatusCodes.Status500InternalServerError);
            }

        }

        //[HttpPost("AddTransactionInItem")]
        //[ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        //public async Task<IActionResult> AddTransactionInItem([FromBody] TransInDtlUpdateDto transInDtlUpdateDto, int type)
        //{

        //    var result = await _transINServices.AddTransInDtl(transInDtlUpdateDto, type);
        //    return Success(result);
        //}

        [HttpGet("GetConversionRate")]
        [ProducesResponseType(typeof(GenericResponse<ReturnFloatingPointNumberDto>), 200)]
        public async Task<IActionResult> GetConversionRate([FromQuery] int UnitID)
        {
            var result = await _transINServices.GetConversionRate(UnitID);
            return Success(result);
        }

        //[HttpGet("GetTransactionINSummary")]
        //[ProducesResponseType(typeof(GenericResponse<TransINSummaryDto>), 200)]
        //public async Task<IActionResult> GetTotal([FromQuery] int transInId)
        //{
        //    var result = await _transINServices.GetSummary(transInId);
        //    return Success(result);
        //}

        [HttpPost("PostTransactionIN")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> PostTransIn(int transInId)
        {
            try
            {
                var result = await _transINServices.PostTransIn(transInId, GetUserData());
                return Success(result);
            }
            catch (Exception ex)
            {
                if (ex is BusinessException businessException)
                    return Error(businessException, StatusCodes.Status400BadRequest);
                throw;
            }
        }

        [HttpGet("GetTransactionINById")]
        [ProducesResponseType(typeof(GenericResponse<TransINHdrDto>), 200)]
        public async Task<IActionResult> GetTransInById(int TransInId)
        {
            try
            {
                //throw new BusinessException(StatusCodes.Status400BadRequest,ErrorMessages.Erorr_in_prices,47);
                var result = await _transINServices.GetTransInById(TransInId);
                return Success(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet("PrintStockOpeningBalance")]
        [ProducesResponseType(typeof(GenericResponse<TransINHdrDto>), 200)]
        public async Task<IActionResult> PrintStockOpeningBalance(int transactionINId)
        {
            try
            {
                int language = 0;
                var result = await _transINServices.PrintStockOpeningBalance(transactionINId, language);
                return Success(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet("PrintCreditPurchaseInvoice")]
        [ProducesResponseType(typeof(GenericResponse<PrintInvoiceDto>), 200)]
        public async Task<IActionResult> PrintCreditPurchaseInvoice(int transactionINId)
        {
            try
            {
                int language = 0;
                int transInType = (int)TransINTypesEnum.CreditPurchaseInvoice;
                var result = await _transINServices.PrintInvoice(transactionINId, transInType, language);
                return Success(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet("PrintCashPurchaseInvoice")]
        [ProducesResponseType(typeof(GenericResponse<PrintInvoiceDto>), 200)]
        public async Task<IActionResult> PrintCashPurchaseInvoice(int transactionINId)
        {
            try
            {
                int language = 0;
                int transInType = (int)TransINTypesEnum.CashPurchaseInvoice;
                var result = await _transINServices.PrintInvoice(transactionINId, transInType, language);
                return Success(result);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost("UpdateTransactionIN")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateTransactionIN([FromBody] TransINHdrUpdateDto transINDto)
        {
            var result = await _transINServices.UpdateTransIN(transINDto);
            return Success(result);
        }

        [HttpGet("TransactionINSearch")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_TransInHdrDto>>), 200)]
        public async Task<IActionResult> SearchTransactionIN([FromQuery] InventorySearchDto transInSearchDto, int pageNum = 1, int pageSize = 10)
        {
            if (transInSearchDto == null)
                return Error((int)ErrorMessages.Invalid_Data, StatusCodes.Status204NoContent);
            // if(transactionINType==0)
            var result = await _transINServices.SearchTransIn(transInSearchDto, pageNum, pageSize);
            return Success(result);
        }

        [HttpPost("DeleteTransactionIN")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteTransactionIN([FromQuery] int transInId, [FromQuery] int transInType)
        {
            // if(transactionINType==0)
            var result = await _transINServices.DeleteTransIN(transInId, transInType);
            return Success(result);
        }

        [HttpPost("DeleteTransactionINItem")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteTransInItem([FromQuery] int serial)
        {
            var result = await _transINServices.DeleteTransInDtl(serial);
            return Success(result);
        }
    }
}
using AlnaseejErp.Core.Services.SalesManagement.Implementation;
using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Domain.DTOs.SalesManagment.SealseOrederRady;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using AlnaseejErp.Shared.Helpers;
using AlnaseejErp.Shared.Enum;

namespace AlnaseejErp.API.Controllers.SalesManagment
{
    [Route("api/SalesManagment/[controller]")]
    [ApiController]
    [Authorize]
    public class SalesOrdersReadyController : AlnaseejErpController
    {
        private readonly ISalesordersReadyServices _salesordersReadyServices;
        public SalesOrdersReadyController(ISalesordersReadyServices salesordersReadyServices)
        {
            _salesordersReadyServices = salesordersReadyServices;
        }

        [HttpGet("GetInvoiceItemsListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetItemListOfValues([Required] int CashInvoiceType)
        {
            var result = await _salesordersReadyServices.GetItemListOfValues(CashInvoiceType);
            return Success(result);
        }

        [HttpGet("GetInvoiceItemById")]
        [ProducesResponseType(typeof(GenericResponse<SP_StoreItemDto>), 200)]
        public async Task<IActionResult> GetItemByID([Required] int itemID, [Required] int CashInvoiceType)
        {
            var result = await _salesordersReadyServices.GetItemByID(CashInvoiceType, itemID);
            return Success(result);
        }

        [HttpGet("SearchInvoice")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SalesOrderHdrSearchReturnDto>>), 200)]
        public async Task<IActionResult> SearchInvoice(int? invID = null, string customerName = null, string customerMobile = null, DateTime? date = null, int pageNum = 1, int pageSize = 10)
        {
            var result = await _salesordersReadyServices.SalesOrderHdrSearh(invID, customerName, customerMobile, date, pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetSalesOrderReady")]
        [ProducesResponseType(typeof(GenericResponse<SalesOrderHdrDto>), 200)]
        public IActionResult GetSalesOrderReadyByID(int invoiveID)
        {         
            try
            {
                if(invoiveID <= 0)
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Invalid_Data);

                var result = _salesordersReadyServices.GetSalesOrderReadyByID(invoiveID);
                return Success(result);
            }
            catch (Exception ex)
            {
                if (ex is not ApplicationException)
                    throw;
                return Error(Int32.Parse(ex.Message), StatusCodes.Status400BadRequest);
            }
        }

        [HttpPost("SaveInvoice")]
        [ProducesResponseType(typeof(GenericResponse<SalesOrderHdrDto>), 200)]
        public async Task<IActionResult> SaveInvoice([FromBody] SalesOrderHdrUpdateDto salesOrderHdrUpdateDto)
        {
            try
            {
                if(salesOrderHdrUpdateDto == null)
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Invalid_Data);

                var userInfo = GetUserData();
                var result = await _salesordersReadyServices.Save(salesOrderHdrUpdateDto, userInfo);
                return Success(result);
            }
            catch (Exception ex)
            {
                if (ex is not ApplicationException)
                    throw;
                return Error(Int32.Parse(ex.Message), StatusCodes.Status400BadRequest);
            }
        }
        
        [HttpPost("UpdateInvoice")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateInvoice([FromBody] SalesOrderHdrUpdateDto salesOrderHdrUpdateDto, [Required] int CashInvoiceType)
        {
            var result = await _salesordersReadyServices.Update(salesOrderHdrUpdateDto, CashInvoiceType);
            return Success(result);
        }

        [HttpPost("PostInvoice")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Post([FromBody] PostSalesOrderDto postSalesOrderDto)
        {
            try
            {
                int branchId = GetUserData() != null ? GetUserData().BranchId.HasValue ? GetUserData().BranchId.Value : 0 : 0;
                var result = await _salesordersReadyServices.Post(postSalesOrderDto, branchId);
                return Success("Order posted successfully.");
            }
            catch (Exception ex)
            {
                if (ex is BusinessException businessException)
                    return Error(businessException, StatusCodes.Status400BadRequest);
                return Error(StatusCodes.Status400BadRequest);
            }
        }

        [HttpPost("DeleteInvoice")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteInvoice([FromQuery] int invID)
        {
            var result = await _salesordersReadyServices.Delete(invID);
            return Success(result);
        }

        [HttpGet("ShowInvoiceReturnedItems")]
        [ProducesResponseType(typeof(GenericResponse<List<SP_TransReturnDto>>), 200)]
        public async Task<IActionResult> ShowReturnedItems([FromQuery] int invID)
        {
            var result = await _salesordersReadyServices.ShowReturnOrderReady(invID);
            return Success(result);
        }

        [HttpPost("ReturnInvoice")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> ReturnSalsesOrderReady([FromBody] ReturndSalesOrderHdrDto returndSalesOrderHdrDto, [Required] int CashInvoiceType)
        {
            var currUser = GetUserData();
            var result = await _salesordersReadyServices.ReturnOrderReady(returndSalesOrderHdrDto, CashInvoiceType , currUser);
            if(string.IsNullOrEmpty(result))
                return Success("Posted");
            return Error(1, result, result);
        }
    }
}

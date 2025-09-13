using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.ProductionManagement;
using AlnaseejErp.Domain.DTOs.SalesManagment.CashTrans;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder;
using AlnaseejErp.Domain.DTOs.SalesManagment.SalesOrder.VoucherReceipt;
using AlnaseejErp.Domain.DTOs.SP.SalesManagement;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace AlnaseejErp.API.Controllers.SalesManagment
{
    [Authorize]
    [Route("api/SalesManagement/[controller]")]
    [ApiController]
    public class SalesOrderController : AlnaseejErpController
    {
        private readonly ISalesOrderServices _salesOrderServices;
        public SalesOrderController(ISalesOrderServices salesOrderServices)
        {
            _salesOrderServices = salesOrderServices;
        }

        [HttpGet("SearchSalesOrder")]
        [ProducesResponseType(typeof(GenericResponse<List<SP_SearchSalesOrdersDto>>), 200)]
        public IActionResult SearchSalesOrders([FromQuery] SalesOrderSearchDto salesOrderSearchDto, int pageNum = 1, int pageSize = 10)
        {
            try
            {
                salesOrderSearchDto.FBranchID = GetUserData().BranchId.HasValue ? GetUserData().BranchId.Value : 0;
                salesOrderSearchDto.FUserID = GetUserData().Userid;
                var result = _salesOrderServices.SearchSalesOrders(salesOrderSearchDto, pageNum, pageSize);
                return Success(result);
            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                //To do Log Error 
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_NotFound_Order);
            }

        }

        [HttpGet("GetSalesOrderById")]
        [ProducesResponseType(typeof(GenericResponse<SalesOrderDto>), 200)]
        public IActionResult GetById(int transOutHdrID)
        {
            var result = _salesOrderServices.GetById(transOutHdrID);
            return Success(result);
        }

        [HttpPost("CreateSalesOrder")]
        [ProducesResponseType(typeof(GenericResponse<SalesOrderDto>), 200)]
        public async Task<IActionResult> CreateSalesOrder([FromBody] SalesOrderDto salesOrderDto)
        {
            if (!ModelState.IsValid || salesOrderDto == null)
                return BadRequest("Invalid");
            else if (salesOrderDto.AgentID == 0)
                return BadRequest("AgentID field is required.");

            int branchID = GetUserData().BranchId.HasValue ? GetUserData().BranchId.Value : 0;
            int userID = GetUserData().Userid;
            var result = await _salesOrderServices.Create(branchID, userID, salesOrderDto);
            return Success(result);
        }

        [HttpPost("UpdateSalesOrder")]
        [ProducesResponseType(typeof(GenericResponse<string>), 200)]
        public async Task<IActionResult> UpdateSalesOrder([FromBody] SalesOrderDto salesOrderDto)
        {
            if (!ModelState.IsValid || salesOrderDto == null)
                return BadRequest("Invalid");

            _salesOrderServices.Update(salesOrderDto);
            return Success("successfully updated");
        }

        [HttpGet("GetSalesOrderCashTrans")]
        [ProducesResponseType(typeof(GenericResponse<List<CashTransDto>>), 200)]
        public async Task<IActionResult> GetSalesOrderCashTrans(int fID)
        {
            try
            {
                if (fID <= 0)
                    throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Invalid_Data);

                List<CashTransDto> result = await _salesOrderServices.GetSalesOrderCashTrans(fID);
                return Success(result);
            }
            catch (Exception ex)
            {
                throw;

            }
        }

        [HttpPost("PostSalesOrder")]
        [ProducesResponseType(typeof(GenericResponse<IntReturnDto>), 200)]
        public async Task<IActionResult> PostSalesOrder([FromBody] SalesOrderPostDto salesOrderPostDto)
        {
            try
            {
                var currUser = GetUserData();
                var result = await _salesOrderServices.PostSalesOrder(salesOrderPostDto.SalesOrderNo, currUser);
                return Success(null, (int)SuccessMessages.Msg_posted);

            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_Posting);

            }

        }

        [HttpGet("GetCustomerSizes")]
        [ProducesResponseType(typeof(GenericResponse<List<TransOutManListItemDto>>), 200)]
        public IActionResult GetCustomerSizes(int customerId)
        {
            var result = _salesOrderServices.GetCustomerSizes(customerId);
            return Success(result);
        }

        [HttpPost("CalculateItemsCost")]
        [ProducesResponseType(typeof(GenericResponse<SalesOrderCostDto>), 200)]
        public async Task<IActionResult> CalculateItemsCost(SalesOrderCostDto salesOrderCost)
        {
            var result = await _salesOrderServices.CalculateItemsCost(salesOrderCost);
            return Success(result);
        }

        [HttpPost("CopySalesOrder")]
        [ProducesResponseType(typeof(GenericResponse<SalesOrderDto>), 200)]
        public async Task<IActionResult> CopySalesOrder(int transOutHdrID)
        {
            if (transOutHdrID <= 0)
                return BadRequest("Invalid");

            int branchID = GetUserData().BranchId.HasValue ? GetUserData().BranchId.Value : 0;
            int userID = GetUserData().Userid;
            var result = await _salesOrderServices.CopySalesOrder(transOutHdrID, branchID, userID);
            return Success(result);
        }

        [HttpPost("CreateCashReceipt")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateCashReceipt(PostCashReceiptDto cashReceiptDto)
        {
            int language = 0;
            double userPrePaid = GetUserData().Userprepaid.HasValue ? GetUserData().Userprepaid.Value : 0;
            CashReceiptDto newCashReceipt = new CashReceiptDto()
            {
                UserID = GetUserData().Userid,
                BranchID = GetUserData().BranchId.HasValue ? GetUserData().BranchId.Value : 0,
                KadiID = GetUserData().Kadiid.HasValue ? GetUserData().Kadiid.Value : 0,
                CashID = 1,
                PayAccount = "",
                CustomerAccountID = 0
            };

            var result = await _salesOrderServices.CreateCashReceipt(cashReceiptDto, newCashReceipt, userPrePaid, language);
            return Success(result);
        }

        [HttpPost("CreateVoucherReceipt")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateVoucherReceipt(PostVoucherReceiptDto voucherReceiptDto)
        {
            int language = 0;
            double userPrePaid = GetUserData().Userprepaid.HasValue ? GetUserData().Userprepaid.Value : 0;
            VoucherReceiptDto newVoucherReceipt = new VoucherReceiptDto()
            {
                CashID = 1,
                BranchID = GetUserData().BranchId.HasValue ? GetUserData().BranchId.Value : 0
            };
            var result = await _salesOrderServices.CreateVoucherReceipt(voucherReceiptDto, newVoucherReceipt, userPrePaid, language);
            return Success(result);
        }

        [HttpGet("GetReturns")]
        [ProducesResponseType(typeof(GenericResponse<IEnumerable<ReturnDtlDto>>), 200)]
        public IActionResult GetReturns(int salesOrderID)
        {
            var result = _salesOrderServices.GetReturns(salesOrderID);
            return Success(result);
        }

        [HttpGet("GetReturnView")]
        [ProducesResponseType(typeof(GenericResponse<IEnumerable<ReturnViewDto>>), 200)]
        public IActionResult GetReturnView(int salesOrderID)
        {
            var result = _salesOrderServices.GetReturnView(salesOrderID);
            return Success(result);
        }

        [HttpPost("PostReturns")]
        [ProducesResponseType(typeof(GenericResponse<string>), 200)]
        public async Task<IActionResult> PostReturns(ReturnDto returnobj)
        {
            var currUser = GetUserData();

            var result = await _salesOrderServices.PostReturns(returnobj, currUser);
            return Success(result);
        }

        [HttpPut("DeliveredToCustomer")]
        [ProducesResponseType(typeof(GenericResponse<string>), 200)]
        public async Task<IActionResult> DeliveredToCustomer(DeliverToCustomerDto obj)
        {
            var currUser = GetUserData();

            var result = await _salesOrderServices.DeliveredToCustomer(obj, currUser);
            return Success(result);
        }

        [HttpPost("DeleteSalesOrder")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public IActionResult DeleteSalesOrder(long salesOrderId)
        {
            try
            {
                if (salesOrderId <= 0)
                    return BadRequest("Invalid sales order with id " + salesOrderId);

                int language = 0;
                int branchID = GetUserData().BranchId.HasValue ? GetUserData().BranchId.Value : 0;
                int userID = GetUserData().Userid;
                var result = _salesOrderServices.Delete(language, salesOrderId, branchID, userID);
                return Success(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

            [HttpPost("Invoice")]
            [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
            public IActionResult Invoice(long salesOrderId)
            {
                try
                {
                    if (salesOrderId <= 0)
                        return BadRequest("Invalid sales order with id " + salesOrderId);

                    var userData = GetUserData();
                    var result = _salesOrderServices.Invoice(userData);
                    return Success(result);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
}
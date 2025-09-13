using AlnaseejErp.Core.Services.ProductionManagment.Abstraction;
using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using AlnaseejErp.Domain.DTOs.SP;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders;
using System.Net;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Domain.DTOs.SP.ProductionManagement;

namespace AlnaseejErp.API.Controllers.ProductionManagement
{
    [Route("api/ProductionManagement/[controller]")]
    [ApiController]
    public class ReceiveProductionOrdersController : AlnaseejErpController
    {
        private readonly IRecieveProductionOrderServices _recieveProductionOrder;
        private readonly IManOrderReceiveServices _manOrderReceiveServices;
        public ReceiveProductionOrdersController(IRecieveProductionOrderServices recieveProductionOrderServices, IManOrderReceiveServices manOrderReceiveServices)
        {
            _recieveProductionOrder = recieveProductionOrderServices;
            _manOrderReceiveServices = manOrderReceiveServices;
        }

        /// <summary>
        /// /Select by branch to deliver (SP)
        /// </summary>
        /// <param name="BranchId"></param>
        /// <param name="pageNum"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet("GetReceiveProductionOrderByBranchId")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_GetmanOrderHdr_SelectToDeliverDto>>), 200)]
        public IActionResult GetReceiveProductionOrder(int BranchId, int pageNum = 1, int pageSize = 10)
        {
            var result = _recieveProductionOrder.GetReceiveProductionOrder(BranchId, pageNum, pageSize);
            return Success(result);
        }

        /// <summary>
        /// Deliver button
        /// </summary>
        /// <param name="ManorderHdrReceiveDto"></param>
        /// <param name="DeliveryName"></param>
        /// <param name="Checked"></param>
        /// <param name="HdrId"></param>
        /// <returns></returns>	
        [HttpPost("AddReceiveOrderDelivery")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> AddReceiveOrderDelivery([FromBody] ManorderHdrReceiveDto ManorderHdrReceiveDto, string DeliveryName, bool Checked, int HdrId)
        {
            var result = await _manOrderReceiveServices.AddReceiveOrderDelivery(ManorderHdrReceiveDto, DeliveryName, Checked, HdrId);
            if (!result)
                return Error((int)ErrorMessages.Error_AddReceiveOrder, StatusCodes.Status400BadRequest);
            return Success(result);
        }

        /// <summary>
        /// ////////////
        /// update nd print recieve prodctionorder
        /// </summary>
        /// <param name="ManorderHdrReceiveDto"></param>
        /// <param name="HdrId"></param>
        /// <returns></returns>
        [HttpPost("ReceiveOrderWithDeliverName")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateReceiveOrder([FromBody] ManorderHdrUpdateReceiveDto manorderHdrUpdateReceiveDto)
        {
            var result = await _manOrderReceiveServices.ReceiveOrderWithDeliverName(manorderHdrUpdateReceiveDto);
            if (!result)
                return Error((int)ErrorMessages.Error_UpdateReceiveOrder, StatusCodes.Status400BadRequest);
            return Success(result);

		}

		///// <summary>
		///// Deliver button
		///// </summary>
		///// <param name="ManorderHdrReceiveDto"></param>
		///// <param name="DeliveryName"></param>
		///// <param name="Checked"></param>
		///// <param name="HdrId"></param>
		///// <returns></returns>

        //[HttpPost("AddReceiveOrderDelivery")]
        //      [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        //      public async Task<IActionResult> AddReceiveOrderDelivery([FromBody] ManorderHdrReceiveCreateDto ManorderHdrReceiveDto )
        //      {
        //          var result = await _manOrderReceiveServices.AddReceiveOrderDelivery(ManorderHdrReceiveDto);
        //          if (!result)
        //             return Error((int)ErrorMessages.Error_AddReceiveOrder, StatusCodes.Status400BadRequest); 
        //          return Success(result);

        //      }
        [HttpGet("GetAllRecieveProductionOrders")]
        [ProducesResponseType(typeof(GenericResponse<ManorderHdrReceiveDto>), 200)]
        public async Task<IActionResult> GetAllmanOrderHdrReceives(int pageNum = 1, int pageSize = 10)
        {
            return Success(await _manOrderReceiveServices.GetAllmanOrderHdrReceive(pageNum, pageSize));
        }

        [HttpGet("GetRecieveOrderByHdrId")]
        [ProducesResponseType(typeof(GenericResponse<ManorderHdrReceiveDto>), 200)]
        public async Task<IActionResult> GetRecieveOrderByHdrId(int DeliveryID)
        {
            var result = await _manOrderReceiveServices.getManOrderRecieveByHdrId(DeliveryID);
            return Success(result);
        }

        [HttpGet("PrintRecieveOrder")]
        [ProducesResponseType(typeof(GenericResponse<PrintManOrderReceiveDto>), 200)]
        public async Task<IActionResult> GetManOrderRecieveByDeliveryId(int deliveryID)
        {
            var branch = GetUserData();
            var currentUserId = GetUserId();
            var result = await _manOrderReceiveServices.GetManOrderRecieveByDeliveryId(deliveryID, currentUserId);
            return Success(result);
        }

        [HttpGet("GetManOrdersRecieve")]
        [ProducesResponseType(typeof(GenericResponse<List<SP_ManOrderRecieveDto>>), 200)]
        public async Task<IActionResult> GetManOrdersRecieve()
        {
            var branchID = GetUserData()?.BranchId;
            var result = await _manOrderReceiveServices.GetManOrdersRecieve(branchID.Value);
            return Success(result);
        }

        [HttpPost("ReceiveOrder")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> ReceiveOrder(int customerID, int manOrderTypeID, int salesOrderID, int receivedID)
        {
            int userID = GetUserId();
            int branchID = GetUserData() != null ? GetUserData().BranchId.Value : 0;
            var result = await _manOrderReceiveServices.ReceiveOrder(userID, branchID, customerID, manOrderTypeID, salesOrderID, receivedID);
            return Success(result);
        }
    }
}
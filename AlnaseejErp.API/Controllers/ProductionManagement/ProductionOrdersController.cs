using AlnaseejErp.Core.Services.ProductionManagment.Abstraction;
using AlnaseejErp.Domain.DTOs.ProductionManagement;
using AlnaseejErp.Domain.DTOs.ProductionManagement.ProductionOrders;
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
using AlnaseejErp.Shared.UnitOfWork;

namespace AlnaseejErp.API.Controllers.ProductionManagement
{
    [Route("api/ProductionManagement/[controller]")]
    [ApiController]
    [Authorize]

    public class ProductionOrdersController : AlnaseejErpController
    {
        private readonly IProductionOrdersServices _productionOrdersServices;
        private readonly IUnitOfWork _unitOfWork;

        public ProductionOrdersController(IProductionOrdersServices productionOrdersServices , IUnitOfWork unitOfWork)
        {
            _productionOrdersServices = productionOrdersServices;
            _unitOfWork = unitOfWork;
        }

        [HttpGet("SearchProductionOrder")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<TransOutHdrDto>>), 200)]
        public async Task<IActionResult> SearchProductionOrder([FromQuery] SearchProductionOrderDto searchProductionOrderDto, int pageNum = 1, int pageSize = 10)
        {
            var result = await _productionOrdersServices.SearchTransOut(searchProductionOrderDto, pageNum, pageSize);
            return Success(result);
        }

        [HttpPost("CreateProductionOrder")]
        [ProducesResponseType(typeof(GenericResponse<TransOutHdrDto>), 200)]
        public async Task<IActionResult> CreateProductionOrder([FromBody] ProductionOrderDto productionOrderDto)
        {
            if (productionOrderDto == null || !ModelState.IsValid)
                return Error((int)ErrorMessages.Invalid_Data, (int)HttpStatusCode.BadRequest);

            var result = await _productionOrdersServices.CreateProductionOrder(productionOrderDto);
            return Success(result);
        }

        [HttpPost("DeleteProductionOrder")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteProductionOrder([FromBody] int productionOrderID)
        {
            var result = await _productionOrdersServices.DeleteProductionOrder(productionOrderID);
            return Success(result);
        }
 
        [HttpGet("GetProductionOrderById")]
        [ProducesResponseType(typeof(GenericResponse<TransOutHdrDto>), 200)]
        public async Task<IActionResult> GetProductionOrderById(int productionOrderID)
        {
            var result = await _productionOrdersServices.GetProductionOrderById(productionOrderID);
            return Success(result);
        }

        [HttpGet("GetProductionOrderRawMaterials")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<ProductionOrderRawMaterialDtlDto>>), 200)]
        public IActionResult GetProductionOrderRawMaterials([FromQuery] ProductionOrderRawMaterialSearchDto seachViewModel, int pageNum = 1, int pageSize = 10)
        {
            try
            {
                var result = _productionOrdersServices.GetProductionOrderRawMaterials(seachViewModel, pageNum, pageSize);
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

        [HttpGet("GetCloseProductionOrders")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<CloseProductionOrderDtlDto>>), 200)]
        public IActionResult GetCloseProductionOrders([FromQuery] CloseProductionOrderSearchDto seachViewModel, int pageNum=1, int pageSize=10)
        {
            var result = _productionOrdersServices.GetCloseProductionOrders(seachViewModel,pageNum , pageSize);
            return Success(result);
        }

        [HttpPut("SaveIssue")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public IActionResult SaveIssue(ProductionOrderSaveRawMaterialDto viewModel)
        {
            var result = _productionOrdersServices.SaveIssue(viewModel);
            return Success(result);
        }

        [HttpPut("CloseProductionOrder")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public IActionResult CloseProductionOrder(List<CloseProductionOrderDto> list)
        {
            var userInfo = GetUserData();
            var result = _productionOrdersServices.CloseProductionOrder(list,userInfo);
            return Success(result);
        }

        [HttpGet("GetCustomMadeBom")]
        [ProducesResponseType(typeof(GenericResponse<IEnumerable<CustomeMadeBomDto>>), 200)]
        public IActionResult GetCustomMadeBom(int productionOperationsTypeID, int salesOrderID)
        {
            var result = _productionOrdersServices.GetCustomMadeBom(productionOperationsTypeID, salesOrderID);
            _unitOfWork.SaveChange();
            return Success(result);
        }

        [HttpGet("GetReadyMadBom")]
        [ProducesResponseType(typeof(GenericResponse<IEnumerable<ReadyMadeBomDto>>), 200)]
        public IActionResult GetReadyMadBom(int productionOperationsTypeID, int salesOrderID)
        {
            var result = _productionOrdersServices.GetReadyMadBom(productionOperationsTypeID, salesOrderID);
            return Success(result);
        }
        [HttpGet("GetProductionOrderWorkers")]
        [ProducesResponseType(typeof(GenericResponse<List<Domain.DTOs.ProductManagement.ProductionOrderWorkerDto>>), 200)]
        public IActionResult GetProductionOrderWorkers(int orderID)
        {
            var result = _productionOrdersServices.GetProductionOrderWorkers(orderID);
            return Success(result);
        }
        [HttpPut("UpdateProductionOrderWorkers")]
        [ProducesResponseType(typeof(GenericResponse<List<Domain.DTOs.ProductManagement.ProductionOrderWorkerDto>>), 200)]
        public IActionResult UpdateProductionOrderWorkers(List<Domain.DTOs.ProductManagement.ProductionWorkerOrderEditDto> workers)
        {
             _productionOrdersServices.UpdateProductionOrderWorkers( workers);
            return Success("Workers Updated Succefullu");
        }
        [HttpGet("GetOrderItemsProductByOrderID")]
        [ProducesResponseType(typeof(GenericResponse<List<Domain.DTOs.SP.SP_OrderItemsProduced_ByOrderIDDTO>>), 200)]
        public IActionResult GetOrderItemsProductByOrderID(int orderID)
        {
            var result = _productionOrdersServices.GetOrderItemsProductByOrderID(orderID);
            return Success(result);
        }
    }
}
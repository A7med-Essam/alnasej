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
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Domain.DTOs.ProductionManagement;
using AlnaseejErp.Shared.Helpers;

namespace AlnaseejErp.API.Controllers.ProductionManagement
{
    [Route("api/ProductionManagement/[controller]")]
    [ApiController]
    // [Authorize]
    public class PrintProductionOrderController : AlnaseejErpController
    {
        private readonly IPrintProductionOrderServices _printProductionOrderServices;
        public PrintProductionOrderController(IPrintProductionOrderServices printProductionOrderServices)
        {
            _printProductionOrderServices = printProductionOrderServices;
        }

        [HttpGet("GetNewProductionOrders")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_GetNewProductionDto>>), 200)]
        public IActionResult GetNewProductionOrders(int pageNum = 1, int pageSize = 10)
        {
            var result = _printProductionOrderServices.GetNewProductionOrders(pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("ChangeSize")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> ChangeSize(int transOutHdrID)
        {
            var result = await _printProductionOrderServices.ChangeSize(transOutHdrID);
            return Success(result);
        }

        [HttpGet("CancelPrint")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CancelPrint(int transOutHdrID)
        {
            var result = await _printProductionOrderServices.CancelPrint(transOutHdrID);
            return Success(result);
        }

        [HttpGet("Print")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Print(int transOutHdrID)
        {
            var result = await _printProductionOrderServices.Print(transOutHdrID);
            return Success(result);
        }

        [HttpGet("ShowSize")]
        [ProducesResponseType(typeof(GenericResponse<ShowSizeDto>), 200)]
        public IActionResult ShowSize(long salesOrderId)
        {
            var result = _printProductionOrderServices.ShowSize(salesOrderId);
            return Success(result);
        }

        [HttpPost("AutoCutting")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> AutoCutting(AutoCuttingModelDto autoCuttingModel)
        {
            try
            {
                var result = await _printProductionOrderServices.ExportProductionOrderXML(autoCuttingModel);
                  return Success(result);
                
            }
            catch (Exception ex)
            {
                if (ex is BusinessException )
                    throw;
                //todo Log Exception
                throw new BusinessException(StatusCodes.Status400BadRequest ,ErrorMessages.Cant_Export_File);
                
            }

        }
    }
}
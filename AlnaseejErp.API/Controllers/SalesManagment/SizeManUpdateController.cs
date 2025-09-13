using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace AlnaseejErp.API.Controllers
{

    [Route("api/SalesManagment/[controller]")]
    [ApiController]
    public class SizeManUpdateController : AlnaseejErpController
    {
        private readonly ISizeManUpdateServices _SizeManServices;
        public SizeManUpdateController(ISizeManUpdateServices SizeManServices)
        {
            _SizeManServices = SizeManServices;

        }

        [HttpGet("GetSalesOrderSizesBySalesOrderId")]
        [ProducesResponseType(typeof(GenericResponse<SizeManUpdateDto>), 200)]
        public async Task<IActionResult> GetSalesOrderSizesBySalesOrderId( [Range(1,long.MaxValue)] long salesOrderId)
        {
            try
            {
                var result = await _SizeManServices.GetSalesOrderSizes(salesOrderId);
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

        [HttpPost("UpdateSalesOrderSizes")]
        [ProducesResponseType(typeof(GenericResponse<SizeManUpdateDto>), 200)]
        public async Task<IActionResult> UpdateSalesOrderSizes(SizeManUpdateDto sizeManUpdateDto)
        {
            try
            {
                var result = await _SizeManServices.UpdateSalesOrderSizes(sizeManUpdateDto);
                return Success(result);
            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                //todo Log Error 
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Invalid_Data);
            }
        }

    }
}

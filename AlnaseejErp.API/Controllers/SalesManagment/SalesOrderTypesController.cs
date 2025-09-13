using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AlnaseejErp.API.Controllers.SalesManagment
{
    [Route("api/SalesManagment/[controller]")]
    [ApiController]
   //[Authorize]
    public class SalesOrderTypesController : AlnaseejErpController
    {
        private readonly ISalesOrderTypesServices _SalesOrderTypesServices;

        public SalesOrderTypesController(ISalesOrderTypesServices SalesOrderTypesServices)
        {
            _SalesOrderTypesServices = SalesOrderTypesServices;
        }


        [HttpGet("GetAllSalesOrderTypes")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SalesOrderTypesDto>>), 200)]
        public async Task<IActionResult> GetAllSalesOrderTypes(int pageNum =1, int pageSize =10)
        {
            var result = await _SalesOrderTypesServices.GetAllSalesOrderType(pageNum , pageSize);
            return Success(result);
        }
        [HttpGet("GetSalesOrderTypeById")]
        [ProducesResponseType(typeof(GenericResponse<SalesOrderTypesDto>), 200)]
        public async Task<IActionResult> GetAllSalesOrderTypeById(int salesOrederId)
        {
            var result = await _SalesOrderTypesServices.GetSalesOrderTypeById(salesOrederId);
            return Success(result);
        }

        [HttpPost("CreateSalesOrderTypes")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateGroupOffer([FromBody] SalesOrderTypesDto salesOrderTypesDto)
        {
            var result = await _SalesOrderTypesServices.CreateSalesOrderTypes(salesOrderTypesDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);

            return Success(result);
        }

        [HttpPost("UpdateSalesOrderTypes")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateGroupOffer([FromBody] SalesOrderTypesDto salesOrderTypesDto)
        {
            var result = await _SalesOrderTypesServices.UpdateSalesOrderTypes(salesOrderTypesDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);

            return Success(result);

        }


    }
}

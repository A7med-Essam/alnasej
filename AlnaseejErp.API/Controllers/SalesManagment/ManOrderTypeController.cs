using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Domain.DTOs.SalesManagment.ManOrderType;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AlnaseejErp.API.Controllers.SalesManagment
{
    [Route("api/SalesManagement/[controller]")]
    [ApiController]
    [Authorize]
    public class ManOrderTypeController : AlnaseejErpController
    {
        private readonly IManOrderTypeServices _manOrderTypeServices;
        public ManOrderTypeController(IManOrderTypeServices manOrderTypeServices)
        {
            _manOrderTypeServices = manOrderTypeServices;
        }

        [HttpGet("GetManOrderTypeById")]
        [ProducesResponseType(typeof(GenericResponse<ManOrderTypeDto>), 200)]
        public async Task<IActionResult> GetManOrderTypeById(int typeID)
        {
            var result = await _manOrderTypeServices.GetManOrderTypeById(typeID);
            return Success(result);
        }

    }
}

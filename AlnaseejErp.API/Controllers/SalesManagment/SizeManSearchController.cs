using AlnaseejErp.Core.Services.SalesManagement.Implementation;
using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace AlnaseejErp.API.Controllers.SalesManagment
{
    [Route("api/SalesManagment/[controller]")]
    [ApiController]
    [Authorize]

    public class SizeManSearchController : AlnaseejErpController
    {

        private readonly ISizeManSearchServices _SizeManSearchServiceses;
        private readonly ISizeManSearchDtlServices _SizeManSearchDTLServiceses;

        public SizeManSearchController(ISizeManSearchServices SizeManSearchServiceses, ISizeManSearchDtlServices SizeManSearchDtlServiceses)
        {
            _SizeManSearchServiceses = SizeManSearchServiceses;
            _SizeManSearchDTLServiceses = SizeManSearchDtlServiceses;
        }

        [HttpGet("GetsearchDataHeaderById")]
        [ProducesResponseType(typeof(GenericResponse<SizeManSearchDto>), 200)]
        public async Task<IActionResult> GetsearchDataHeaderById(int Id)
        {
            var result = await _SizeManSearchServiceses.GetsearchDataHeaderById(Id);
            return Success(result);
        }
        [HttpGet("GetsearchDataDtlById")]
        [ProducesResponseType(typeof(GenericResponse<SizeManSearchDtlDto>), 200)]
        public async Task<IActionResult> GetsearchDataDtlById(int Id)
        {
            var result = await _SizeManSearchDTLServiceses.GetsearchDataDtlById(Id);
            return Success(result);
        }



    }
}

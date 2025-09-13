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
using AlnaseejErp.Shared.Enum;

namespace AlnaseejErp.API.Controllers.SalesManagment
{
    [Route("api/SalesManagment/[controller]")]
    [ApiController]
    [Authorize]

    public class SedaryMeasurementsController : AlnaseejErpController
    {

        private readonly ISedaryMeasurementsServices _sedaryMeasurementsServiceses;

        public SedaryMeasurementsController(ISedaryMeasurementsServices sedaryMeasurementsServiceses)
        {
            _sedaryMeasurementsServiceses = sedaryMeasurementsServiceses;
        }

        [HttpGet("GetAllSedaryMeasurements")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SedaryMeasurementsDto>>), 200)]
        public async Task<IActionResult> GetAllSedaryMeasurements(int pageNum =1, int pageSize=10)
        {
            var result = await _sedaryMeasurementsServiceses.GetAllSedaryMeasurements( pageNum,  pageSize);
            return Success(result);
        }

        [HttpGet("GetSedaryMeasurmentsById")]
        [ProducesResponseType(typeof(GenericResponse<SedaryMeasurementsForUpdateDto>), 200)]
        public async Task<IActionResult> GetSedaryMeasurementsById(int Id)
        {
            var result = await _sedaryMeasurementsServiceses.GetSedaryMeasurementsByID(Id);
            return Success(result);
        }

        [HttpPost("UpdateSedaryMeasurements")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateSedaryMeasurements([FromBody] SedaryMeasurementsForUpdateDto sedaryMeasurementsForUpdateDto)
        {
            var result = await _sedaryMeasurementsServiceses.UpdateSedaryMeasurements(sedaryMeasurementsForUpdateDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);

            return Success(result);

        }




    }
}

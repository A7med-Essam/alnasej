using AlnaseejErp.Core.Services.SalesManagement.Implementation;
using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Threading.Tasks;

namespace AlnaseejErp.API.Controllers.SalesManagment
{
    [Route("api/SalesManagment/[controller]")]
    [ApiController]
    [Authorize]
    public class SerwalMeasurementsController : AlnaseejErpController
    {

        private readonly ISerwalMeasurementsServices _serwalMeasurementsServiceses;

        public SerwalMeasurementsController(ISerwalMeasurementsServices serwalMeasurementsServiceses)
        {
            _serwalMeasurementsServiceses = serwalMeasurementsServiceses;
        }

        [HttpGet("GetAllSerwalMeasurements")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SerwalMeasurementsDto>>), 200)]
        public async Task<IActionResult> GetAllSerwalMeasurements(int pageNum=1, int pageSize =10)
        {
            var result = await _serwalMeasurementsServiceses.GetAllSerwalMeasurements(pageNum , pageSize);
            return Success(result);
        }

        [HttpGet("GetSerwalMeasurmentsById")]
        [ProducesResponseType(typeof(GenericResponse<SerwalMeasurementsForUpdateDto>), 200)]
        public async Task<IActionResult> GetSerwalMeasurmentsById(int Id)
        {
            var result = await _serwalMeasurementsServiceses.GetSerwalByID(Id);
            return Success(result);
        }
        [HttpPost("UpdateSerwalMeasurements")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateSerwalMeasurements([FromBody] SerwalMeasurementsForUpdateDto SerwalMeasurementsForUpdateDto)
        {
            var result = await _serwalMeasurementsServiceses.UpdateSerwalMeasurements(SerwalMeasurementsForUpdateDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);

            return Success(result);

        }
    }
}

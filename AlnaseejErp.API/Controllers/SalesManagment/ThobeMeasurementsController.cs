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
    public class ThobeMeasurementsController : AlnaseejErpController
    {

        private readonly IThobeMeasurementServices _thobeMeasurementServices;

        public ThobeMeasurementsController(IThobeMeasurementServices thobeMeasurementServices)
        {
            _thobeMeasurementServices = thobeMeasurementServices;
        }

        [HttpGet("GetAllThobeMeasurments")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<ThobeMeasurementsDto>>), 200)]
        public async Task<IActionResult> GetAllThobeMeasurements(int pageNum = 1, int pageSize = 10)
        {
            var result = await _thobeMeasurementServices.GetAllThobeMeasurements(pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetThobeMeasurmentsById")]
        [ProducesResponseType(typeof(GenericResponse<ThobeMeasurementsDto>), 200)]
        public async Task<IActionResult> GetThobeMeasurmentsById(int Id)
        {
            var result = await _thobeMeasurementServices.GetThobeByID(Id);
            return Success(result);
        }
        [HttpPost("UpdateThobeMeasurements")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateThobeMeasurements([FromBody] ThobeMeasurementsForUpdateDto ThobeMeasurementsForUpdateDto)
        {
            var result = await _thobeMeasurementServices.UpdateThobeMeasurements(ThobeMeasurementsForUpdateDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);

            return Success(result);

        }


    }
}

using AlnaseejErp.Core.Services.OfferManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.OfferMangment;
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

namespace AlnaseejErp.API.Controllers.OfferManagment
{
    [Route("api/OfferManagment/[controller]")]
    [ApiController]
    [Authorize]

    public class OfferReasonController : AlnaseejErpController
    {
        private readonly IOfferReasonServices _offerReasonServices;
        public OfferReasonController(IOfferReasonServices offerReasonServices)
        {
            _offerReasonServices = offerReasonServices;
        }

        [HttpGet("GetAllOfferReason")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<OfferReasonDto>>), 200)]
        public async Task<IActionResult> GetAllOfferReason(int pageNum = 1, int pageSize = 10)
        {
            var result = await _offerReasonServices.GetAllOfferReason(pageNum, pageSize);
            return Success(result);
        }



        [HttpGet("GetOfferReasonById")]
        [ProducesResponseType(typeof(GenericResponse<OfferReasonDto>), 200)]
        public async Task<IActionResult> GetOfferReasonById(int Id)
        {
            var result = await _offerReasonServices.GetOfferReasonById(Id);
            return Success(result);
        }

        [HttpPost("CreateOfferReason")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateOfferReason([FromBody] OfferReasonDto offerReasonDto)
        {
            var result = await _offerReasonServices.CreateOfferReason(offerReasonDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);

            return Success(result);
        }

        [HttpPost("UpdateOfferReason")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateOfferReason([FromBody] OfferReasonDto offerReasonDto)
        {
            var result = await _offerReasonServices.UpdateOfferReason(offerReasonDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);

            return Success(result);

        }

        [HttpPost("DeleteOfferReason")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteOfferReason(int Id)
        {
            var result = await _offerReasonServices.DeleteOfferReason(Id);
            return Success(result);
        }
    }
}

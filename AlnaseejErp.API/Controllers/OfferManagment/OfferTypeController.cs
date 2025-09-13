using Microsoft.AspNetCore.Mvc;
using System;
using AlnaseejErp.Shared.BaseController;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.OfferManagement.Abstraction;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using AlnaseejErp.Domain.DTOs.OfferManagment;
using AlnaseejErp.Core.Services.OfferManagement.Implementation;
using Microsoft.AspNetCore.Authorization;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AlnaseejErp.API.Controllers.OfferManagment
{
    [Route("api/OfferManagment/[controller]")]
    [ApiController]
    [Authorize]

    public class OfferTypeController : AlnaseejErpController
    {
        private readonly IOfferTypeServices _offerTypeServices;

        public OfferTypeController(IOfferTypeServices offerTypeservices)
        {
            _offerTypeServices = offerTypeservices;
        }
    
       

        [HttpGet("GetAllOfferType")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<OfferTypeDto>>), 200)]
        public async Task<IActionResult> GetAllOfferType(int pageNum, int pageSize)
        {
            var result = await _offerTypeServices.GetAllOfferType(pageNum,pageSize);
            return Success(result);
        }
    }
}

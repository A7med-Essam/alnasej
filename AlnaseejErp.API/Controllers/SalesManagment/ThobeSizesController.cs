using AlnaseejErp.Core.Services.SalesManagment.Abstraction;
using AlnaseejErp.Domain.DTOs.SalesManagment;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;
using System.Threading.Tasks;

namespace AlnaseejErp.API.Controllers.SalesManagment
{
    [Route("api/SalesManagment/[controller]")]
    [ApiController]
    [Authorize]

    public class ThobeSizesController : AlnaseejErpController
    {

        private readonly IThobeSizesServices _thobeSizesServiceses;

        public ThobeSizesController(IThobeSizesServices thobeSizesServiceses)
        {
            _thobeSizesServiceses = thobeSizesServiceses;
        }

        [HttpGet("GetAllThobeSizes")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<ThobeSizeDto>>), 200)]
        public async Task<IActionResult> GetAllThobeSizes(int pageNum = 1, int pageSize=10)
        {
            try
            {
                var result = await _thobeSizesServiceses.GetAllThobeSizes( pageNum,  pageSize);
                return Success(result);
            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                //To do Log Error 
                throw new BusinessException(StatusCodes.Status400BadRequest, ErrorMessages.Error_notRequestedSizeUPdate);
            }
        }

    
    [HttpPost("UpdateThobeSizes")]
    [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
    public async Task<IActionResult> UpdateThobeSizes([FromBody] ThobeSizeDto thobeSizeDto)
    {
        var result = await _thobeSizesServiceses.UpdateThobeSizes(thobeSizeDto);
        if (!result)
            return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);

        return Success(result);

    }




}
}

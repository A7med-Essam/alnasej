using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;
using System.Net;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AlnaseejErp.API.Controllers.Administration
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class EmbroideryPriceSettingsController : AlnaseejErpController
    {
        private readonly IEmbroideryPriceSettingsService _embroideryPriceSettingsService;
        public EmbroideryPriceSettingsController(IEmbroideryPriceSettingsService embroideryPriceSettingsService)
        {
            _embroideryPriceSettingsService = embroideryPriceSettingsService;
        }
        // GET: api/<EmbroideryPriceSettings>
        [HttpGet("GetAllEmbroideryPriceSettings")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<EmbroideryPriceSettingsDto>>), 200)]
        public async Task <IActionResult> GetAllEmbroideryPriceSettings(int pageNum = 1, int pageSize = 10)
        {
            if(pageNum<0)
            {
                return Error((int)ErrorMessages.Invalid_Data, statusCode: (int)HttpStatusCode.BadRequest);
            }
            var result = await _embroideryPriceSettingsService.SelectAll( pageNum , pageSize);
            //return Success(result);
            return Success(result,successMessageId:(int)SuccessMessages.Msg_Success);
        }

        // GET api/<EmbroideryPriceSettings>/5
        [HttpGet("GetEmbroideryPriceSettingsById")]
        [ProducesResponseType(typeof(GenericResponse<EmbroideryPriceSettingsDto>), 200)]
        public async Task<IActionResult> GetEmbroideryPriceSettingsById([FromQuery] int id)
        {
            var result=await _embroideryPriceSettingsService.SelectByPK(id);
            return Success(result);
        }

        // POST api/<EmbroideryPriceSettings>
        [HttpPost("CreateEmbroideryPriceSettings")]
        [ProducesResponseType(typeof(GenericResponse<bool> ), 200)]
        public async Task<IActionResult> CreateEmbroideryPriceSettings([FromBody] EmbroideryPriceSettingsDto embroideryPriceSettingsDto)
        {
            var result= await _embroideryPriceSettingsService.Insert(embroideryPriceSettingsDto);
            return Success(result);
        }

        // PUT api/<EmbroideryPriceSettings>/5
        [HttpPost("UpdateEmbroideryPriceSettings")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateEmbroideryPriceSettings( [FromBody] EmbroideryPriceSettingsDto embroideryPriceSettingsDto)
        {
            var result =await _embroideryPriceSettingsService.Update(embroideryPriceSettingsDto);
            return Success(result);
        }

        // DELETE api/<EmbroideryPriceSettings>/5
        [HttpDelete("DeleteEmbroideryPriceSettings")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteEmbroideryPriceSettings([FromQuery] int id)
        {
            var result = await _embroideryPriceSettingsService.Delete(id);
            return Success(result);
        }
    }
}

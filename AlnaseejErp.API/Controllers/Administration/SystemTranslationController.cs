using System.Net;
using AlnaseejErp.Core.Services.Administration.Abstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AlnaseejErp.Shared.BaseController;
using System.Threading.Tasks;
using AlnaseejErp.Domain.DTOs.Administration.TblPagesFields;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;

namespace AlnaseejErp.API.Controllers.Administration
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class SystemTranslationController : AlnaseejErpController
    {
        private readonly ISystemTranslationServices _systemTranslationServices;
        public SystemTranslationController( ISystemTranslationServices systemTranslationServices)
        {
            _systemTranslationServices = systemTranslationServices;
        }

        [HttpPost("GetSystemTranslation")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_Tblpagesfield_SelectDto>>), 200)]
        public async Task<IActionResult> GetSystemTranslation( [FromBody]TblPagesFieldsDto pagesFieldsDto, int pageNum = 1, int pageSize = 10)
        {
            var result = await  _systemTranslationServices.GetTblPagesField(pagesFieldsDto, pageNum, pageSize);
            return Success(result);
        }
        
        [HttpPost("GetPageTranslation")]
        [ProducesResponseType(typeof(GenericResponse<List<PagesFieldsDto>>), 200)]
        public async Task<IActionResult> GetSystemTranslation([FromBody] List<string> codes)
        {
            var result = await _systemTranslationServices.GetListPagesFieldByLabelNameCode(codes);
            return Success(result);
        }
        
        [HttpGet("GetPagesFieldById")]
        [ProducesResponseType(typeof(GenericResponse<TblPagesFieldsDto>), 200)]
        public async Task<IActionResult> GetPagesFieldById(int id)
        {
            var result = await _systemTranslationServices.GetPagesFieldById(id);
            return Success(result);
        }

        [HttpPost("UpdatePagesField")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdatePagesField([FromBody] TblPagesFieldsDto pagesFieldsDto)
        {
            var result = await _systemTranslationServices.UpdatePagesField(pagesFieldsDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpPost("CreatePagesField")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreatePagesField([FromBody] TblPagesFieldsDto pagesFieldsDto)
        {
            var result = await _systemTranslationServices.CreatePagesField(pagesFieldsDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
    }
}
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.ProductManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;

namespace AlnaseejErp.API.Controllers.ProductManagement
{
    [Route("api/ProductManagement/[controller]")]
    [ApiController]
    [Authorize]

    public class ModelTypeDetailsController : AlnaseejErpController
    {
        private readonly IModelTypeDetailServices _modelTypeDetailServices;

        public ModelTypeDetailsController(IModelTypeDetailServices modelTypeDetailServices)
        {
            _modelTypeDetailServices = modelTypeDetailServices;

        }
        [HttpGet("GetAllModelTypeDetail")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<TblModelTypeDetailDto>>), 200)]
        public async Task<IActionResult> GetAllModelTypeDetail(int Modeltypeid, int pageNum = 1, int pageSize = 10)
        {
            return Success(await _modelTypeDetailServices.GetModelTypeDtl(pageNum, pageSize, Modeltypeid));
        }

        [HttpGet("GetModelTypeDetailById")]
        [ProducesResponseType(typeof(GenericResponse<TblModelTypeDetailDto>), 200)]
        public async Task<IActionResult> GetModelTypeDetailById(int Id)
        {
            return Success(await _modelTypeDetailServices.GetModelTypeDtlById(Id));
        }

        [HttpPost("CreateModelTypeDetail")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateModelTypeDetail([FromBody] TblModelTypeDetailForCreatDto TblModelTypeDetailCreateDto)
        {
            var result = await _modelTypeDetailServices.CreateModelTypeDtl(TblModelTypeDetailCreateDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpPost("UpdateModeltypeDetail")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateModeltypeDetail([FromBody] TblModelTypeDetailForCreatDto TblModelTypeDetailForCreatDto)
        {
            var result = await _modelTypeDetailServices.UpdateModelTypeDtl(TblModelTypeDetailForCreatDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);

            return Success(result);

        }

        [HttpPost("DeleteModeltypeDetail")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteModeltypedetail(int Id)
        {
            var result = await _modelTypeDetailServices.DeleteModelTypeDtl(Id);
            return Success(result);
        }

    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.ProductManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.RequestAndResponse;
using System.Net;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;

namespace AlnaseejErp.API.Controllers.ProductManagement
{
    [Route("api/ProductManagement/[controller]")]
    [ApiController]
    [Authorize]

    public class ModelTypeController : AlnaseejErpController
    {

        private readonly IModelTypeServices _modelTypeServices;
        private readonly IModelTypeDetailServices _modelTypeDetailServices;

        public ModelTypeController(IModelTypeServices modelTypeServices,
            IModelTypeDetailServices modelTypeDetailServices)
        {
            _modelTypeServices = modelTypeServices;
            _modelTypeDetailServices = modelTypeDetailServices;
        }

        [HttpGet("GetAllModelType")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<TblModelTypeDto>>), 200)]
        public async Task<IActionResult> GetAllModelType(int pageNum = 1, int pageSize = 10)
        {
           return Success(await _modelTypeServices.GetModelType(pageNum, pageSize));
        }

        [HttpGet("GetModelTypeById")]
        [ProducesResponseType(typeof(GenericResponse<TblModelTypeDto>), 200)]
        public async Task<IActionResult> GetModelTypeById(int Id)
        {
            return Success(await _modelTypeServices.GetModelTypeById(Id));
        }

        [HttpPost("CreateModelType")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateModelType([FromBody] TblModelTypeDto TblModelTypeDto)
        {
            var result = await _modelTypeServices.CreateModelType(TblModelTypeDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpPost("UpdateModeltype")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateModeltype([FromBody] TblModelTypeDto TblModelTypeDto)
        {
            var result = await _modelTypeServices.UpdateModelType(TblModelTypeDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);

            return Success(result);

        }

        [HttpPost("DeleteModeltype")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteModeltype(int Id)
        {
            var result = await _modelTypeServices.DeleteModelType(Id);
            return Success(result);
        }

        [HttpGet("GetAllModelTypeDetail")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<TblModelTypeDetailDto>>), 200)]
        public async Task<IActionResult> GetAllModelTypeDetail(int Modeltypeid , int pageNum = 1, int pageSize = 10)
        {
            return Success(await _modelTypeDetailServices.GetModelTypeDtl(pageNum, pageSize , Modeltypeid));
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
        [HttpGet("GetList")]
        [ProducesResponseType(typeof(GenericResponse<ModelTypelDto>), 200)]
        public IActionResult GetList()
        {
            var result =  _modelTypeServices.GetList();
            return Success(result);
        }

    }
}

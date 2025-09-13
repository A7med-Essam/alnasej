using AlnaseejErp.Core.Services.ProductManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.ProductManagement;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace AlnaseejErp.API.Controllers.ProductManagement
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductionSettingController : AlnaseejErpController
    {
        private readonly IProductionSettingServices _productionSettingServiceses;

        public ProductionSettingController(IProductionSettingServices productionSettingServices)
        {
            _productionSettingServiceses  = productionSettingServices;
        }

        [HttpGet("GetAll")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<ProductionSettingDto>>), 200)]
        public async Task<IActionResult> GetAll(int pageNum = 1, int pageSize = 10)
        {
            var result = await _productionSettingServiceses.GetAll(pageNum, pageSize);
            return Success(result);
        }
        
        [HttpPost("GetAllFilterd")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<ProductionSettingDto>>), 200)]
        public  IActionResult GetAllFilterd([FromBody] ProductionSettingSearchDto dto  ,int pageNum = 1, int pageSize = 10)
        {
            var result = _productionSettingServiceses.GetAllFilterd(dto,pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetById")]
        [ProducesResponseType(typeof(GenericResponse<ProductionSettingCreateDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _productionSettingServiceses.GetById(id);
            return Success(result);
        }

        [HttpPost("Create")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Create([FromBody] ProductionSettingCreateDto dto)
        {
            var result = await _productionSettingServiceses.Create(dto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpPost("Update")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Update([FromBody] ProductionSettingCreateDto Dto)
        {
            var result = await _productionSettingServiceses.Update(Dto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpGet("Delete")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productionSettingServiceses.Delete(id);
            if (!result)
                return Error((int)ErrorMessages.Error_Deleting_Data, (int)HttpStatusCode.BadRequest);
            return Success();
        }
    }
}

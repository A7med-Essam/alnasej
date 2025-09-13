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
    public class ProductionWorkerCategoryController : AlnaseejErpController
    {
        private readonly IProductionWorkerCategoryServices _productionWorkerCategoryServiceses;

        public ProductionWorkerCategoryController(IProductionWorkerCategoryServices productionWorkerCategoryServices)
        {
            _productionWorkerCategoryServiceses  = productionWorkerCategoryServices;
        }

        [HttpGet("GetAll")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<ProductionWorkerCategoryDto>>), 200)]
        public async Task<IActionResult> GetAll(int pageNum = 1, int pageSize = 10)
        {
            var result = await _productionWorkerCategoryServiceses.GetAll(pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetById")]
        [ProducesResponseType(typeof(GenericResponse<ProductionWorkerCategoryDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _productionWorkerCategoryServiceses.GetById(id);
            return Success(result);
        }

        [HttpPost("Create")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Create([FromBody] ProductionWorkerCategoryDto dto)
        {
            var result = await _productionWorkerCategoryServiceses.Create(dto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpPost("Update")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Update([FromBody] ProductionWorkerCategoryDto Dto)
        {
            var result = await _productionWorkerCategoryServiceses.Update(Dto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpGet("Delete")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productionWorkerCategoryServiceses.Delete(id);
            if (!result)
                return Error((int)ErrorMessages.Error_Deleting_Data, (int)HttpStatusCode.BadRequest);
            return Success();
        }
    }
}

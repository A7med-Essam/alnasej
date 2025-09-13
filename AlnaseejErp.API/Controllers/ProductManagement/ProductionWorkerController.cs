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
    public class ProductionWorkerController : AlnaseejErpController
    {
        private readonly IProductionWorkerServices _productionWorkerServiceses;

        public ProductionWorkerController(IProductionWorkerServices productionWorkerServices)
        {
            _productionWorkerServiceses  = productionWorkerServices;
        }

        [HttpGet("GetAll")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<ProductionWorkerDto>>), 200)]
        public async Task<IActionResult> GetAll(int pageNum = 1, int pageSize = 10)
        {
            var result = await _productionWorkerServiceses.GetAll(pageNum, pageSize);
            return Success(result);
        }
        
        [HttpPost("GetAllFilterd")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<ProductionWorkerDto>>), 200)]
        public  IActionResult GetAllFilterd([FromBody] ProductionWorkerSearchDto dto  ,int pageNum = 1, int pageSize = 10)
        {
            var result = _productionWorkerServiceses.GetAllFilterd(dto,pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetById")]
        [ProducesResponseType(typeof(GenericResponse<ProductionWorkerCreateDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _productionWorkerServiceses.GetById(id);
            return Success(result);
        }

        [HttpPost("Create")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Create([FromBody] ProductionWorkerCreateDto dto)
        {
            var result = await _productionWorkerServiceses.Create(dto);
            if (!string.IsNullOrEmpty(result))
                return Success(result,(int)ErrorMessages.Error_Saving );
            return Success();
        }

        [HttpPost("Update")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Update([FromBody] ProductionWorkerCreateDto Dto)
        {
            var result = await _productionWorkerServiceses.Update(Dto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpGet("Delete")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productionWorkerServiceses.Delete(id);
            if (!result)
                return Error((int)ErrorMessages.Error_Deleting_Data, (int)HttpStatusCode.BadRequest);
            return Success();
        }
    }
}

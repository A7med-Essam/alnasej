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
    public class ProductionOperationWorkerController : AlnaseejErpController
    {
        private readonly IProductionOperationWorkerServices _productionOperationWorkerServiceses;

        public ProductionOperationWorkerController(IProductionOperationWorkerServices productionOperationWorkerServices)
        {
            _productionOperationWorkerServiceses  = productionOperationWorkerServices;
        }

        [HttpGet("GetAll")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<ProductionOperationWorkerDto>>), 200)]
        public async Task<IActionResult> GetAll(int pageNum = 1, int pageSize = 10)
        {
            var result = await _productionOperationWorkerServiceses.GetAll(pageNum, pageSize);
            return Success(result);
        }
        
        [HttpPost("GetAllFilterd")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<ProductionOperationWorkerDto>>), 200)]
        public  IActionResult GetAllFilterd([FromBody] ProductionOperationWorkerSearchDto dto  ,int pageNum = 1, int pageSize = 10)
        {
            var result = _productionOperationWorkerServiceses.GetAllFilterd(dto,pageNum, pageSize);
            return Success(result);
        }

        [HttpGet("GetById")]
        [ProducesResponseType(typeof(GenericResponse<ProductionOperationWorkerCreateDto>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _productionOperationWorkerServiceses.GetById(id);
            return Success(result);
        }

        [HttpPost("Create")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Create([FromBody] ProductionOperationWorkerCreateDto dto)
        {
            var result = await _productionOperationWorkerServiceses.Create(dto);
            if (! String.IsNullOrEmpty(result))
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpPost("Update")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Update([FromBody] ProductionOperationWorkerCreateDto Dto)
        {
            var result = await _productionOperationWorkerServiceses.Update(Dto);
            if (!String.IsNullOrEmpty(result))
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success();
        }

        [HttpPut("UpdateList")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateList(List<ProductionWorkerEditDto> list)
        {
            var result = await _productionOperationWorkerServiceses.Update(list);
            if (!String.IsNullOrEmpty(result))
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success();
        }
        [HttpGet("Delete")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productionOperationWorkerServiceses.Delete(id);
            if (!result)
                return Error((int)ErrorMessages.Error_Deleting_Data, (int)HttpStatusCode.BadRequest);
            return Success();
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.RequestAndResponse;
using System.Net;
using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;

namespace AlnaseejErp.API.Controllers.MainSystem
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class SupplierController : AlnaseejErpController
    {
        private readonly ISupplierServices _supplierServices;

        public SupplierController(ISupplierServices supplierServices)
        {
            _supplierServices = supplierServices;
        }

        [HttpGet("GetAllSuppliers")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_GetTblSuppliersDto>>), 200)]
        public async Task<IActionResult> GetAllSuppliers(int pageNum = 1, int pageSize = 10)
        {
            var result = await _supplierServices.GetAllSuppliers(pageNum, pageSize);
            return Success(result);
        }

        [HttpPost("CreateSupplier")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateSupplier([FromBody] SupplierDto supplierDto)
        {
            var result = await _supplierServices.CreateSupplier(supplierDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpPost("UpdateSupplier")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateSupplier([FromBody] SupplierDto supplierDto)
        {
            var result = await _supplierServices.UpdateSupplier(supplierDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);

        }

        [HttpGet("GetSupplierById")]
        [ProducesResponseType(typeof(GenericResponse<SupplierDto>), 200)]
        public async Task<IActionResult> GetSupplierById(int id)
        {
            var result = await _supplierServices.GetSupplierById(id);
            return Success(result);
        }


        [HttpPost("DeleteSupplier")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            var result = await _supplierServices.DeleteSupplier(id);
            return Success(result);
        }
    }
}

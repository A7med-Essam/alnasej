using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.MultiVendor.Abstraction;
using AlnaseejErp.Domain.DTOs.MultiVendor;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;

namespace AlnaseejErp.API.Controllers.MultiVendor
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VendorController :  AlnaseejErpController
    {
        private readonly IVendorServices _vendorServices;
        public VendorController(IVendorServices vendorServices)
        {
            _vendorServices = vendorServices;
        }
        //[HttpGet("CreateModulesByCustomerId")]
        //[ProducesResponseType(typeof(GenericResponse<List<MultiVendorModuleDto>>), 200)]
        //public async Task<IActionResult> GetAllModulesByCustomerId( int customerId)
        //{
        //    var result = await _vendorServices.GetAllModulesByCustomerId(customerId);
        //    return Success(result);
        //}
        [HttpPost("CreateVendor")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateVendor(VendorDto vendor)
        {
            var result = await _vendorServices.CreateVendor(vendor);
            return Success(result);
        }
        [HttpPost("GetVendorById")]
        [ProducesResponseType(typeof(GenericResponse<VendorDto>), 200)]
        public async Task<IActionResult> GetVendorById(int id)
        {
            var result = await _vendorServices.GetVendorById(id);
            return Success(result);
        }
        [HttpPost("GetAllVendor")]
        [ProducesResponseType(typeof(GenericResponse<VendorDto>), 200)]
        public async Task<IActionResult> GetAllVendor()
        {
            var result = await _vendorServices.GetAllVendor();
            return Success(result);
        }
        [HttpPost("UpdateVendor")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateVendor(VendorDto vendor)
        {
            var result = await _vendorServices.UpdateVendor(vendor);
            return Success(result);
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.MultiVendor.Abstraction;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.MultiVendor;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;

namespace AlnaseejErp.API.Controllers.MultiVendor
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModulesController : AlnaseejErpController
    {
        private readonly IModuleServices _moduleServices;
        public ModulesController(IModuleServices moduleServices )
        {
            _moduleServices = moduleServices;
        }
        [HttpGet("GetAllModules")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<List<ModuleDto>>>), 200)]
        public async Task<IActionResult> GetAllModules()
        {
            var result = await _moduleServices.GetAllModules();
            return Success(result);
        }
        [HttpGet("GetListOfValues")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<List<CommonSimpleDTO>>>), 200)]
        public async Task<IActionResult> GetListOfValues()
        {
            var result = await _moduleServices.GetListOfValues();
            return Success(result);
        }
        
    }
}

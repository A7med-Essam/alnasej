using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.RequestAndResponse;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Core.Services.Administration.Abstraction;
using Microsoft.AspNetCore.Authorization;

namespace AlnaseejErp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GlobalSettingsController : AlnaseejErpController
    {
        private readonly IGLSettingsServices _gLSettingsServices;
        public GlobalSettingsController( IGLSettingsServices gLSettingsServices)
        {
            _gLSettingsServices = gLSettingsServices;
        }

        [HttpGet("GetGlobalSettings")]
        [ProducesResponseType(typeof(GenericResponse<List<GLSettingsDto>>), 200)]
        public async Task<IActionResult> GetGlobalSettings()
        {
            return Success( await _gLSettingsServices.GetGLSettings(1));

        }
    }
}

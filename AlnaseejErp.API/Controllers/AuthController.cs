using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Core.Services.AuthService.Abstraction;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Domain.DTOs.Administration.UserGroups;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.RequestAndResponse;

namespace AlnaseejErp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : AlnaseejErpController
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }


        [HttpPost("Login")]
        [ProducesResponseType(typeof(GenericResponse<string>), 00)]
        public async Task<IActionResult> Login([FromBody]LoginDto loginDto)
        {
            var result = await _authService.Login(loginDto);
            if (!result.Item1)
                return Unauthorized("IncorrectUserNameOrPassword");
            return Success(result.Item2);
        }

    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.Administration.Abstraction;
using AlnaseejErp.Domain.DTOs.Administration;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.RequestAndResponse;
using AlnaseejErp.Domain.DTOs;
using AlnaseejErp.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace AlnaseejErp.API.Controllers.Administration
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class UserStoresController : AlnaseejErpController
    {
        private readonly IUserStoresServices _userStoresServices;

        public UserStoresController(IUserStoresServices userStoresServices)
        {
            _userStoresServices = userStoresServices;
        }
        

        [HttpGet("GetUserStoresByUserId")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<Sp_UserStoresDto>>), 200)]
        public async Task<IActionResult> GetUserStoresByUserId(int userId, int pageNum = 1, int pageSize = 10)
        {
            var result = await _userStoresServices.GetUserStoresByUserId(GetUserId());
            return Success(result);
        }
        [HttpPost("UpdateUserStores")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateUserStores( List<UserStoreDto> userStoreDtos )
        { 
            var result = await _userStoresServices.UpdateUserStores(userStoreDtos);
            return Success(result);
        }
        
    }
}

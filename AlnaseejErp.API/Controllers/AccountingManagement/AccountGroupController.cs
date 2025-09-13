using AlnaseejErp.Core.Services.AccountingManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Threading.Tasks;

namespace AlnaseejErp.API.Controllers.AccountingManagement
{
    [Route("api/AccountingManagement/[controller]")]
    [Authorize]
    public class AccountGroupController : AlnaseejErpController
    {
        private readonly IAccountGroupService _accountGroupServices;
        public AccountGroupController(IAccountGroupService accountGroupServices)
        {
            _accountGroupServices = accountGroupServices;
        }


        [HttpGet("GetAll")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<AccountGroupDto>>), 200)]
        public async Task<IActionResult> GetAllGroup(int pageNum = 1, int pageSize = 10)
        {

            var result = await _accountGroupServices.Getlist(pageNum, pageSize);
            return Success(result);
        }

        [HttpPost("Create")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Create([FromBody] AccountGroupDto accountGroupDto)
        {
            var result = await _accountGroupServices.Insert(accountGroupDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
        [HttpPost("Update")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Update([FromBody] AccountGroupDto accountGroupDto)
        {
            var result = await _accountGroupServices.Update(accountGroupDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
        [HttpPost("Delete")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Delete(int id)
        {
            var result = await _accountGroupServices.Delete(id);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpGet("GetById")]
        [ProducesResponseType(typeof(GenericResponse<CurrencyDto>), 200)]

        public async Task<IActionResult> GetById(int Id)
        {
            var result = await _accountGroupServices.SelectByPK(Id);

            return Success(result);
        }
    }
}

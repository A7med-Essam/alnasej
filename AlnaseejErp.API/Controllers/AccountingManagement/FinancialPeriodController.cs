using AlnaseejErp.Core.Services.AccountingManagement.Abstraction;
using AlnaseejErp.Domain.DTOs.AccountingManagement;
using AlnaseejErp.Shared.BaseController;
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
    public class FinancialPeriodController : AlnaseejErpController
    {
        private readonly IFinancialPeriodService _financialPeriodService;
        public FinancialPeriodController(IFinancialPeriodService financialPeriodService)
        {
            _financialPeriodService = financialPeriodService;
        }

        [HttpPost("Insert")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Insert([FromBody] FinancialPeriodHdrDto obj)
        {
            var result = await _financialPeriodService.Insert(obj);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

    }
}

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
    public class CashReceiptController : AlnaseejErpController
    {
        private readonly ICashReceiptService _cashReceiptService;
        public CashReceiptController(ICashReceiptService cashReceiptService)
        {
            _cashReceiptService = cashReceiptService;
        }


        [HttpPost("Create")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]

        public async Task<IActionResult> Create([FromBody] TblJournalHdrDto obj)
        {
            var result = await _cashReceiptService.InsertCashReceipt(obj);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }
    }
}

using AlnaseejErp.Core.Services.AccountingManagement.ListOfValues.Abstraction;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlnaseejErp.API.Controllers
{
    [Route("api/AccountingManagement/[controller]")]
    public partial class ListOfValuesController : AlnaseejErpController
    {

       
        [HttpGet("GetAccountAnalysisType")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]

        public async Task<IActionResult> GetAccountAnalysisType()
        {


            var result = await _accountingListOfValuesServices.GetAccountAnalysisTypeOfValues(Language);
            return Success(result);
        }
        [HttpGet("GetAccountCloseType")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetAccountCloseType()
        {


            var result = await _accountingListOfValuesServices.GetAccountCloseTypeOfValues(Language);
            return Success(result);
        }


        [HttpGet("GetAccountGroup")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetAccountGroup()
        {


            var result = await _accountingListOfValuesServices.GetAccountGroupOfValues(Language);
            return Success(result);
        }

        [HttpGet("GetAccountType")]
        [ProducesResponseType(typeof(GenericResponse<List<CommonSimpleDTO>>), 200)]
        public async Task<IActionResult> GetAccountType()
        {


            var result = await _accountingListOfValuesServices.GetAccountTypeOfValues(Language);
            return Success(result);
        }
    }
}

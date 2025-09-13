using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using AlnaseejErp.Core.Services.MainSystem.Abstraction;
using AlnaseejErp.Domain.DTOs.MainSystem;
using AlnaseejErp.Domain.DTOs.SP;
using AlnaseejErp.Shared.BaseController;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.RequestAndResponse;
using Microsoft.AspNetCore.Authorization;
using AlnaseejErp.Shared.Enum;

namespace AlnaseejErp.API.Controllers.MainSystem
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class EmployeesController : AlnaseejErpController
    {
        private readonly IEmployeeServices _employeeServices;

        public EmployeesController(IEmployeeServices employeeServices)
        {
            _employeeServices = employeeServices;
        }

        [HttpGet("GetAllEmployees")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_GetTblEmployeesDto>>), 200)]
        public async Task<IActionResult> GetAllEmployees(int pageNum = 1, int pageSize = 10)
        {
            var result = await _employeeServices.GetAllEmployees(pageNum, pageSize);
            return Success(result);
        }

        [HttpPost("CreateEmployee")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateEmployee([FromBody] EmployeeDto employeeDto)
        {
            var result = await _employeeServices.CreateEmployee(employeeDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpPost("UpdateEmployee")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateEmployee([FromBody] EmployeeDto employeeDto)
        {
            var result = await _employeeServices.UpdateEmployee(employeeDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpGet("GetEmployeeById")]
        [ProducesResponseType(typeof(GenericResponse<EmployeeDto>), 200)]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var result = await _employeeServices.GetEmployeeById(id);
            return Success(result);
        }


        [HttpPost("DeleteEmployee")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var result = await _employeeServices.DeleteEmployee(id);
            return Success(result);
        }

    }
}

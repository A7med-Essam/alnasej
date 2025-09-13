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
    public class DepartmentsController : AlnaseejErpController
    {
        private readonly IDepartmentServices _departmentServices;

        public DepartmentsController( IDepartmentServices departmentServices)
        {
            _departmentServices = departmentServices;
        }

        [HttpGet("GetAllDepartments")]
        [ProducesResponseType(typeof(GenericResponse<PaginationObject<SP_HrDepartmentsDto>>), 200)]
        public async Task<IActionResult> GetAllDepartments(int pageNum = 1, int pageSize = 10)
        {
            var result = await _departmentServices.GetAllDepartments(pageNum, pageSize);
            return Success(result);
        }

        [HttpPost("CreateDepartment")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> CreateDepartment([FromBody] DepartmentDto departmentDto)
        {
            var result = await _departmentServices.CreateDepartment(departmentDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Saving, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpPost("UpdateDepartment")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> UpdateDepartment([FromBody] DepartmentDto departmentDto)
        {
            var result = await _departmentServices.UpdateDepartment(departmentDto);
            if (!result)
                return Error((int)ErrorMessages.Error_Updating, (int)HttpStatusCode.BadRequest);
            return Success(result);
        }

        [HttpGet("GetDepartmentById")]
        [ProducesResponseType(typeof(GenericResponse<DepartmentDto>), 200)]
        public async Task<IActionResult> GetDepartmentById(int id)
        {
            var result = await _departmentServices.GetDepartmentById(id);
            return Success(result);
        }


        [HttpPost("DeleteDepartment")]
        [ProducesResponseType(typeof(GenericResponse<bool>), 200)]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var result = await _departmentServices.DeleteDepartment(id);
            return Success(result);
        }
    }
}
